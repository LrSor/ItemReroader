using System.Collections.Generic;
using UnityEngine;

/* =======================================
   インベントリに適用
 ======================================= */


public class OrderController : MonoBehaviour
{
    // 基準の大きさ
    public const int tileSizeWidth = 100;
    public const int tileSizeHeight = 100;

    // 配置位置
    [SerializeField] Vector2Int order_Fastvec = new();
    List<Vector2> order_vec = new();
    List<Vector2> order_vecdis = new();
    // アイテムprefab
    [SerializeField] List<GameObject> order_obj = new();
    [SerializeField] UnityEngine.UI.Image[] darken_obj = new UnityEngine.UI.Image[3];
    // アイテム生成一覧
    [SerializeField] InventoryController inventoryController;
    InventoryProtection Protection;

    [Header("選択したアイテム保管所")]
    [SerializeField] RectTransform SelectItemFile;

    // このインベントリのスロット
    List<ItemData> ItemDataSlot = new();

    // このインベントリのrect
    RectTransform rectTransform;

    // 貯める絶対値
    int orderCount = 3;

    private ItemData _oldItemData = null;
    private float _weight = 1.0f;

    // 選択可能
    bool checkTake = false;
    bool checkMove = false;         // ここで動かした場合
    float checkEasing = 0.0f;

    ItemData creating;

    [Header("チュートリアルならtrueにする")]
    [SerializeField] private bool TutorialFlag  = false;

    //SE
    [Header("アイテムを取る効果音")]
    [SerializeField] private AudioClip PickUpSound;

    AudioSource audioSource;

    private Animator anim;//プレイヤーのアニメーション

    private void Start()
    {
        Protection = GameObject.Find("DontDestroyProtection").GetComponent<InventoryProtection>();

        audioSource = GetComponent<AudioSource>();

        for (int i = 0; i < orderCount; i++)
        {
            // Blockの初期化
            rectTransform = order_obj[i].GetComponent<RectTransform>();
            SetSize(tileSizeWidth, tileSizeHeight);

            // Itemの初期化(ランダム)
            creating = CreateItemData();

            if(TutorialFlag)
            {
                //チュートリアルのみ最初のアイテムを指定
                if (i == 0)
                {
                    creating = CreateItemData(0);
                }

                if (i == 1)
                {
                    creating = CreateItemData(1);
                }

                if (i == 2)
                {
                    creating = CreateItemData(0);
                }
            }

            Debug.Log(creating);

     
            AssignItemDataSlot(creating);

            Transform son = order_obj[i].transform.GetChild(0);

            rectTransform = son.GetComponent<RectTransform>();
            SetSize((tileSizeWidth / 3) * creating.width,( tileSizeHeight / 3) * creating.height);
            UnityEngine.UI.Image image = son.GetComponent<UnityEngine.UI.Image>();

            image.sprite = creating.itemIcon;


            // システム初期化
            Vector2 vector2Int = new Vector2(order_obj[i].GetComponent<RectTransform>().position.x, order_obj[i].GetComponent<RectTransform>().position.y);
            order_vec.Add(vector2Int);
        }
        order_vec.Add(order_Fastvec);

        for (int i = 0; i < orderCount; i++)
        {
            order_vecdis.Add(order_vec[i] - order_vec[i + 1]);
        }

        GameObject player = GameObject.Find("Player");
        anim = player.GetComponent<Animator>();



        darken_obj[0].color = new Color(0.0f, 0.0f, 0.0f, 0.8f);
        darken_obj[1].color = new Color(0.0f, 0.0f, 0.0f, 0.5f);
        darken_obj[2].color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
    }



    private void Update()
    {
        if (!checkTake) return;

        // 動かせたら
        if (inventoryController.CheckSelectedItem() && !checkMove)
        {
            if (order_obj[0].transform.GetChild(0).GetComponent<ClickOrder>().GetCheck())
            {
                //order_obj[0].transform.GetChild(0).GetComponent<ClickOrder>().SetCheck(false);
                audioSource.PlayOneShot(PickUpSound);

                if (TutorialDisplay.instance != null)
                {
                    //チュートリアル表示
                    TutorialDisplay.instance.SetDisPlayFlag(1, true);//追加(カイト)
                }

                //アニメーション再生
                anim.SetTrigger("tGet");

                inventoryController.SetSelectedItem(ItemDataSlot[0]);
                checkMove = true;

                // 色暗く
                darken_obj[2].color = new Color(0.0f, 0.0f, 0.0f, 0.2f);
            }
        }

        if (checkMove && inventoryController.CheckSelectedItem())
        {
            checkTake = checkMove = false;
        }

        // 取って置いたら
        if (!checkTake && !checkMove)
        {
            if (order_obj[0].transform.GetChild(0).GetComponent<ClickOrder>().GetUndo())
            {
                order_obj[0].transform.GetChild(0).GetComponent<ClickOrder>().SetCheck(false);
                // 色戻す
                darken_obj[2].color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
                checkTake = true;
                return;
            }

            if (TutorialDisplay.instance != null)
            {
                //チュートリアル表示
                TutorialDisplay.instance.SetDisPlayFlag(2, true);//追加(カイト)
            }

            // Itemの初期化
            ItemDataSlot.RemoveAt(0);
            ItemData creating = CreateItemData();
            AssignItemDataSlot(creating);
            for (int i = 0; i < order_obj.Count; i++)
            {
                Transform son = order_obj[i].transform.GetChild(0);

                rectTransform = son.GetComponent<RectTransform>();
                SetSize((tileSizeWidth / 3) * ItemDataSlot[i].width, (tileSizeHeight / 3) * ItemDataSlot[i].height);
                UnityEngine.UI.Image image = son.GetComponent<UnityEngine.UI.Image>();

                image.sprite = ItemDataSlot[i].itemIcon;

                rectTransform = order_obj[i].GetComponent<RectTransform>();
                rectTransform.position = new Vector3(order_vec[i + 1].x, order_vec[i + 1].y, 0);
            }

            order_obj[0].transform.GetChild(0).GetComponent<ClickOrder>().SetCheck(false);
            // 色戻す
            darken_obj[2].color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
        }
    }

    private void FixedUpdate()
    {
        if (checkTake) return;

        // イージングで動かす
        float speed = 0.02f;
        checkEasing += speed;
        float easing = MyEasing.EaseOutCubic(checkEasing);

        for (int i = 0; i < order_vec.Count - 1; i++)
        {
            rectTransform = order_obj[i].GetComponent<RectTransform>();
            rectTransform.position =
                new Vector3(
                    (order_vecdis[i].x * easing) + order_vec[i + 1].x,
                    (order_vecdis[i].y * easing) + order_vec[i + 1].y,
                    0);
        }

        if (easing < 1) checkTake = false;
        else
        {
            checkTake = true;
            checkEasing = 0;
        }
    }

    private void AssignItemDataSlot(ItemData itemData)
    {
        ItemDataSlot.Add(itemData);
    }
    private void AssignItemDataSlot(int num, ItemData itemData)
    {
        ItemDataSlot.Add(itemData);
    }

    /*
     * 初期化
     */
    private void SetSize(int width, int height)
    {
        // スロットの大きさ決定
        Vector2 size = new(width, height);
        rectTransform.sizeDelta = size;
    }

    private ItemData? GetItem(int num)
    {
        return ItemDataSlot[num];
    }
    private void SetItem(int num, ItemData itemData)
    {
        ItemDataSlot[num] = itemData;
    }

    // アイテム生成
    private ItemData CreateItemData()
    {
        //全体の重み
        float totalWeight = 0.0f;


        //重みを足していって全体の重みを求める
        //Debug.Log(Protection.GetRandomItemList_I());
        foreach (var item in Protection.GetRandomItemList_I())
        {
            if (_oldItemData == item)
                totalWeight += _weight;
            else
                totalWeight += 1.0f;
        }


        //アイテムを作成できるまで続ける
        while (true)
        {
            //抽選
            float rd = UnityEngine.Random.Range(0.0f, totalWeight);


            //重みを引いて行って0以下になったらそのアイテムを作る
            foreach (var item in Protection.GetRandomItemList_I())
            {
                //重みを引いていく
                if (_oldItemData == item)
                    rd -= _weight;
                else
                    rd -= 1.0f;


                //０以下でアイテム作成
                if (rd <= 0.0f)
                {
                    //連続でかぶってたらさらに重みを下げる
                    if (_oldItemData == item)
                    {
                        //3連続の場合はアイテムを作らない
                        if (_weight < 0.8f)
                        {
                            break;
                        }

                        _weight *= 0.8f;
                    }
                    else
                    {
                        _weight = 0.8f;
                    }


                    //_oldItemDataに作成するアイテムを入れる
                    _oldItemData = item;


                    //作成するアイテムを返す
                    return item;
                }
            }
        }
    }
    private ItemData CreateItemData(int num)
    {
        return Protection.GetRandomItemList_I()[num];
    }
}
