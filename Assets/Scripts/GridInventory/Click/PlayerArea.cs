using UnityEngine;
using UnityEngine.EventSystems;
using static MuzzleScript;
using UnityEngine.SceneManagement;


public class PlayerArea : MonoBehaviour, IPointerClickHandler, IPointerUpHandler
{
    [SerializeField] InventoryController inventoryController;

    [Header("カーソルスクリプト")]
    [SerializeField] private CursorScript cursorScript;

    //SE
    [Header("投げる効果音")]
    [SerializeField] private AudioClip ThrowSound;


    AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if (PlayerScript.instance.IsRumble) return;

        InventoryItem selectedItem = inventoryController.GetSelectedItem();
        if (selectedItem != null && selectedItem.GetComponent<InventoryItem>().itemData.throwItem)
        {
            //カーソル変更
            cursorScript.SetGrab(false);

            //アイテム発射
            if (SceneManager.GetActiveScene().name != "GridInventory")
            {
                audioSource.PlayOneShot(ThrowSound);

                //槍
                if (selectedItem.itemData.name == "M01")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.SPEAR);
                }

                //ダガー
                if (selectedItem.itemData.name == "M02")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.DAGGER);
                }

                //手裏剣
                if (selectedItem.itemData.name == "M04")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.SYURIKEN);
                }

                //斧
                if (selectedItem.itemData.name == "M05")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.AXE);
                }

                //バット
                if (selectedItem.itemData.name == "M07")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.BAT);
                }

                //鞭
                if (selectedItem.itemData.name == "M08")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.WHIP);
                }

                //人形
                if (selectedItem.itemData.name == "M09")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.EFFIGY);
                }

                //弓
                if (selectedItem.itemData.name == "M10")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.BOW);
                }

                //葉切包丁
                if (selectedItem.itemData.name == "M03")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.KNIFE);
                }

                //エクスカリバー
                if (selectedItem.itemData.name == "M06")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.EXCULLIBUR);
                }

                //笛
                if (selectedItem.itemData.name == "M11")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.PIPE);
                }

                //王冠
                if (selectedItem.itemData.name == "M12")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.CROWN);
                }
            }

            if (TutorialDisplay.instance != null)
            {
                //チュートリアル表示
                TutorialDisplay.instance.SetDisPlayFlag(3, false);

                TutorialDisplay.instance.SetTutorialStopEnd();
            }




            Destroy(selectedItem.gameObject);
            inventoryController.SetSelectedItem(null);
            inventoryController.DestroyLandmark();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (PlayerScript.instance.IsRumble) return;

        InventoryItem selectedItem = inventoryController.GetSelectedItem();
        if (selectedItem != null && selectedItem.GetComponent<InventoryItem>().itemData.throwItem)
        {
            //アイテム発射
            if (SceneManager.GetActiveScene().name != "GridInventory")
            {
                //カーソル変更
                cursorScript.SetGrab(false);

                audioSource.PlayOneShot(ThrowSound);

                //槍
                if (selectedItem.itemData.name == "M01")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.SPEAR);
                }

                //ダガー
                if (selectedItem.itemData.name == "M02")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.DAGGER);
                }

                //手裏剣
                if (selectedItem.itemData.name == "M04")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.SYURIKEN);
                }

                //斧
                if (selectedItem.itemData.name == "M05")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.AXE);
                }

                //バット
                if (selectedItem.itemData.name == "M07")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.BAT);
                }

                //鞭
                if (selectedItem.itemData.name == "M08")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.WHIP);
                }

                //人形
                if (selectedItem.itemData.name == "M09")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.EFFIGY);
                }

                //弓
                if (selectedItem.itemData.name == "M10")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.BOW);
                }

                //葉切包丁
                if (selectedItem.itemData.name == "M03")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.KNIFE);
                }

                //エクスカリバー
                if (selectedItem.itemData.name == "M06")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.EXCULLIBUR);
                }

                //笛
                if (selectedItem.itemData.name == "M11")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.PIPE);
                }

                //王冠
                if (selectedItem.itemData.name == "M12")
                {
                    //アイテム発射
                    MuzzleScript.instance.ThrowingShootItem(ITEM_TYPE.CROWN);
                }
            }

            if (TutorialDisplay.instance != null)
            {
                //チュートリアル表示
                TutorialDisplay.instance.SetDisPlayFlag(3, false);

                TutorialDisplay.instance.SetTutorialStopEnd();
            }






            Destroy(selectedItem.gameObject);
            inventoryController.SetSelectedItem(null);
            inventoryController.DestroyLandmark();
        }
    }
}
