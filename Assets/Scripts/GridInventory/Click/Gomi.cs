using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;



public class Gomi : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] InventoryController inventoryController;
    [SerializeField] PlayerScript PlayerScript;
    [SerializeField] ItemGrid itemGrid;

    [Header("スライダー")]
    public Slider slider;


    [Header("生成に必要なアイテムの数")]
    [SerializeField] private int MaxCount = 10;

    //現在の捨てたアイテムの数
    private int CurrentCount;

    //生成フラグ
    private bool Generate;

    [Header("煙エフェクト")]
    [SerializeField] private GameObject EffectPrehub;


    //SE
    [Header("捨てる効果音")]
    [SerializeField] private AudioClip ThrowOutSound;


    AudioSource audioSource;

    private void Start()
    {
        slider.maxValue = MaxCount; // スライダーの最大値を設定
        slider.value = CurrentCount; // 現在の値を反映

        audioSource = GetComponent<AudioSource>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != /*PointerEventData.InputButton.Left*/0)return;
        if (inventoryController.GetSelectedItem() == null) return;
        ItemData itemData = inventoryController.GetSelectedItem().itemData;

        if (inventoryController.CheckItemData_HP(itemData))
        {
            PlayerScript.instance.PlayerDamage_Inventory();
            //PlayerScript.PlayerDamage();
            inventoryController.AddHP(-1);
            //Debug.Log("M");
        }
        Destroy(inventoryController.GetSelectedItem().gameObject);
        inventoryController.SetSelectedItem(null);
        inventoryController.DestroyLandmark();

        audioSource.PlayOneShot(ThrowOutSound);

       

        if (!Generate)
        {
            CurrentCount++;

            //生成に必要なアイテムの数になったら
            if (CurrentCount >= MaxCount)
            {
                //インベントリが空いているなら
                if(!itemGrid.CheckAllUseSlot())
                {
                    //ハート生成
                    inventoryController.AddHP(1);
                    PlayerScript.instance.PlusCurrentHp();

                    CurrentCount = MaxCount;
                    Generate = true;
                }
                else
                {
                    CurrentCount = MaxCount;
                }
            

                
            }
        }


        //スライダーに現在の値を反映
        slider.value = CurrentCount;

        if(TutorialDisplay.instance != null)
        {
            //チュートリアル表示
            TutorialDisplay.instance.SetDisPlayFlag(7, true);
        }

        //エフェクト生成
        GameObject prefab = (GameObject)Instantiate(EffectPrehub);
        prefab.transform.SetParent(gameObject.transform, false);
        prefab.transform.position = new Vector3(prefab.transform.position.x, prefab.transform.position.y + 100.0f, prefab.transform.position.z);

    }
}
