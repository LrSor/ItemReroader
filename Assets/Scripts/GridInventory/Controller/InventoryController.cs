using NUnit.Framework.Interfaces;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/* =====================================================================================
   このスクリプトをつけるのはsecenに1つ    骨組み:https://www.youtube.com/watch?v=2ajD1GDbEzA
 ===================================================================================== */


public class InventoryController : MonoBehaviour
{
    //[Header("現在アクセス中のインベントリ")]
    public ItemGrid mainItemGrid;
    public GameObject SelectItemFile;
    [HideInInspector] private ItemGrid selectedItemGrid;
    public ItemGrid SelectedItemGrid
    {      // プロパティ化
        get => selectedItemGrid;
        set
        {
            selectedItemGrid = value;
            //inventoryHighlight.SetParent(value);
        }
    }

    InventoryItem selectedItem;     // 現在選択中のアイテム
    //InventoryItem selectedItem_tepo;     // 生成予定アイテム
    InventoryItem overlapItem;      // 重なっているアイテム
    RectTransform rectTransform;
    //RectTransform rectTransform_tempo;

    [Header("I_アイテム種類")]
    [SerializeField] List<ItemData> I_items;

    [Header("M_進化先アイテム種類")]
    [SerializeField] List<ItemData> M_items;

    [SerializeField] GameObject itemPrefab;         // アイテム
    [SerializeField] Transform canvasTransform;     // canvasの

    InventoryHighlight inventoryHighlight;

    [Header("Prefab")]
    [SerializeField] GameObject HilightPrefab;
    [SerializeField] GameObject canMovePrefab;
    public GameObject fireEffect;
    public GameObject lockEffect;

    /*[Header("保管庫関連")]
    [SerializeField] float Addtimer;
    float keikatime;
    public ItemGrid TempoStrageInventory;*/
    /*[Header("プレイヤー範囲")]
    [SerializeField] Vector2 pTopLeft;
    [SerializeField] Vector2 pBottomRight;
    [Header("ごみ範囲")]
    [SerializeField] Vector2 gTopLeft, gBottomRight;*/

    [SerializeField] PlayerScript player;
    List<InventoryItem> HPItems = new(); 

    CombiItems combiItems;

    bool checkPlaceItem = false;
    List<GameObject> TestItemList = new();

    // プリセット
    bool checkPreset = true;


    // コマンド
    int commandNumber = 0;
    List<ItemData> commandList = new();

    //追加(カイト)
    [Header("合成エフェクト")]
    [SerializeField] private GameObject EffectPrehub;

    [Header("キャンバス")]
    [SerializeField] private GameObject canvas;

    [Header("ステージごとに追加するHP量")]
    [SerializeField] int hpnum;

    //SE
    [Header("アイテムを取る効果音")]
    [SerializeField] private AudioClip PickUpSound;

    [Header("アイテムを置く効果音")]
    [SerializeField] private AudioClip PutSound;

    [Header("アイテムを合成する効果音")]
    [SerializeField] private AudioClip SynthesisSound;

    [Header("カーソルスクリプト")]
    private CursorScript cursorScript;

    AudioSource audioSource;

    public bool CheckItemData_HP(ItemData A)
    {
        if (A == I_items[0]) return true;
        return false;
    }



    private void Start()
    {
        inventoryHighlight = GetComponent<InventoryHighlight>();
        combiItems = GetComponent<CombiItems>();

        combiItems.Init();
        inventoryHighlight.Init();

        //keikatime = 0;

        //HPItems = new();

        audioSource = GetComponent<AudioSource>();

        cursorScript = GetComponent<CursorScript>();
    }
    
    /*
     * parentにある種類
     */
    private void Search_ItemData(ref List<List<InventoryItem>> dataList)
    {
        List<GameObject> parent = new();
        parent.Add(mainItemGrid.gameObject);
        parent.Add(SelectItemFile);

        // parentの数だけ
        foreach (GameObject parent_ in parent)
        {
            for (int i = 0; i < parent_.transform.childCount; i++)
            {
                // InventoryItemがあるもののみ
                if (!parent_.transform.GetChild(i).GetComponent<InventoryItem>()) continue;
                InventoryItem childItem = parent_.transform.GetChild(i).GetComponent<InventoryItem>();

                // dataListに入れてく
                bool n = false;
                foreach (List<InventoryItem> dataList_ in dataList)
                {
                    // すでに項目があったら
                    if (dataList_[0].itemData == childItem.itemData)
                    {
                        dataList_.Add(childItem);
                        n = true;
                        break;
                    }
                }
                // 項目が無かったら
                if (!n)
                {
                    List<InventoryItem> newdata = new();
                    newdata.Add(childItem);
                    dataList.Add(newdata);
                }
            }
        }
    }
    private void Remove_ItemData(ref List<List<InventoryItem>> dataList, InventoryItem removedata)
    {
        int count = 0, count1 = 0;
        foreach (var item in dataList)
        {
            foreach (var item1 in item)
            {
                if (removedata.gameObject == item1.gameObject)
                {
                    item.RemoveAt(count1);
                }
                count1++;
            }
            count++;
        }
    }

    private int CustomizeNum(int num, int newnum)
    {
        /*int counrt = 1;
        while (true)
        {
            if (num % (MathF.Pow(10, counrt)) == num)
            {
                Debug.Log(num + " " + newnum);
                return (int)MathF.Pow(10, counrt) * num + newnum;
            }
            counrt++;


            if (counrt < 3) return num;
        }*/

        return ((int)MathF.Pow(10, 1) * num + newnum) % 100;
    }

    void Update()
    {
        // 移動
        ItemIconDrag();
        HilightCombiItems();

        //Test
        if (Input.GetKeyDown(KeyCode.Semicolon))
        {
            AddHP(1);
        }
        else if (Input.GetKeyDown(KeyCode.Minus))
        {
            AddHP(-1);
        }

        // inventoryItemSlot
        if (Input.GetKeyDown(KeyCode.A) && selectedItemGrid)
        {
            //Debug.Log(mainItemGrid.GetItem(GetTileGridPosition().x, GetTileGridPosition().y));
        }
        

        // コマンド
        {
            if (Input.GetKeyDown(KeyCode.I)) commandList = new(I_items);
            else if (Input.GetKeyDown(KeyCode.M)) commandList = new(M_items);

            if (Input.GetKeyDown(KeyCode.Alpha1)) commandNumber = CustomizeNum(commandNumber, 1);
            else if (Input.GetKeyDown(KeyCode.Alpha2)) commandNumber = CustomizeNum(commandNumber, 2);
            else if (Input.GetKeyDown(KeyCode.Alpha3)) commandNumber = CustomizeNum(commandNumber, 3);
            else if (Input.GetKeyDown(KeyCode.Alpha4)) commandNumber = CustomizeNum(commandNumber, 4);
            else if (Input.GetKeyDown(KeyCode.Alpha5)) commandNumber = CustomizeNum(commandNumber, 5);
            else if (Input.GetKeyDown(KeyCode.Alpha6)) commandNumber = CustomizeNum(commandNumber, 6);
            else if (Input.GetKeyDown(KeyCode.Alpha7)) commandNumber = CustomizeNum(commandNumber, 7);
            else if (Input.GetKeyDown(KeyCode.Alpha8)) commandNumber = CustomizeNum(commandNumber, 8);
            else if (Input.GetKeyDown(KeyCode.Alpha9)) commandNumber = CustomizeNum(commandNumber, 9);
            else if (Input.GetKeyDown(KeyCode.Alpha0)) commandNumber = CustomizeNum(commandNumber, 0);

            if (Input.GetKeyUp(KeyCode.Return))
            {
                //Debug.Log(commandNumber);
                if (selectedItem == null) CreateItem(commandList, commandNumber, ref selectedItem, ref rectTransform);

                //mainItemGrid.RandomDelete_canuseGrid();

                commandNumber = 0;
            }
        }


        // Qクリック ランダム生成
        if (Input.GetKeyDown(KeyCode.Q))
        {
            //if (selectedItem == null)
            //{
            //    CreateItem(I_items, UnityEngine.Random.Range(0, I_items.Count), ref selectedItem, ref rectTransform);
            //}
            selectedItemGrid.SetTrueRandomFire();
            //selectedItemGrid.SetTrueRandomLock();
        }
        // Wクリック ランダムインサート
        if (Input.GetKeyDown(KeyCode.W))
        {
            InsertRandomItem(selectedItemGrid);
        }
        // マウス右クリック 回転
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.E))
        {
            RotateItem();
        }


        // カーソルがインベントリ外だったら
        if (selectedItemGrid == null)
        {
            inventoryHighlight.Show(false);

            if (oldPosition == new Vector2Int(-1, -1)) { return; }

            oldPosition = new(-1, -1);

            return;
        }

        // 持ってる間ハイライトさせる
        HandleHighlight();

        // 左クリック  回転してないとき
        if (Input.GetMouseButtonDown(0) &&
            mainItemGrid.transform.parent.rotation.x == 0.0f &&
            mainItemGrid.transform.parent.rotation.y == 0.0f &&
            mainItemGrid.transform.parent.rotation.z == 0.0f)
        {
            LeftMouseButtonClick();
        }

        //アイテムを持っているとき
        if (selectedItem != null)
        {
            // カーソルを掴んでいる状態にする
            cursorScript.SetGrab(true);
        }
        else// アイテムを持っていないとき
        {
            // カーソルを掴んでいない状態にする
            cursorScript.SetGrab(false);
        }
    }

    private void FixedUpdate()
    {
        if (checkPreset)
        {
            // ハート生成
            AddHP(hpnum);

            checkPreset = false;
        }
    }

    // 指定した先にいくつ残っているか
    private void CheckItemGridReference(ItemGrid itemGrid)
    {
        Debug.Log(itemGrid.GetInventoryItemSlot());
    }

    Vector2Int oldPosition;             // 古いposi
    InventoryItem itemToHighlight;
    /*
     * 持ってる間ハイライトさせる
     */
    private void HandleHighlight()
    {
        Vector2Int positionOnGrid = GetTileGridPosition();

        // 二回目以降同じ場合は通さない   軽量化
        if (oldPosition == positionOnGrid) { return; }
        oldPosition = positionOnGrid;

        // 持っていないとき
        if (selectedItem == null)
        {
           

            itemToHighlight = selectedItemGrid.GetItem(positionOnGrid.x, positionOnGrid.y);

            if (itemToHighlight != null)
            {
                inventoryHighlight.Show(true, itemToHighlight.COMPOSITION);
                //inventoryHighlight.SetSize(itemToHighlight);
                inventoryHighlight.SetPosition(selectedItemGrid, itemToHighlight, itemToHighlight.onGridPositionX, itemToHighlight.onGridPositionY);
            }
            else
            {
                inventoryHighlight.Show(false);
            }
        }
        // 持っているとき
        else
        {
           

            //inventoryHighlight.Show(selectedItemGrid.BoundryCheck(
            //    positionOnGrid.x, positionOnGrid.y,
            //    selectedItem.WIDTH, selectedItem.HEIGHT,
            //    selectedItem.itemData),
            //    selectedItem.COMPOSITION
            //    );
            inventoryHighlight.Show(selectedItemGrid.BoundryCheck_ver16(
                positionOnGrid.x, positionOnGrid.y,
                selectedItem.WIDTH, selectedItem.HEIGHT,
                selectedItem),
                selectedItem.COMPOSITION
                );
            //inventoryHighlight.SetSize(selectedItem);
            inventoryHighlight.SetPosition(selectedItemGrid, selectedItem, positionOnGrid.x, positionOnGrid.y);
        }
    }
    private void ReHandleHighlight()
    {
        if (selectedItemGrid == null) return;

        Vector2Int positionOnGrid = GetTileGridPosition();

        // 持っていないとき
        if (selectedItem == null)
        {
            

            itemToHighlight = selectedItemGrid.GetItem(positionOnGrid.x, positionOnGrid.y);

            if (itemToHighlight != null)
            {
                inventoryHighlight.Show(true, itemToHighlight.COMPOSITION);
                //inventoryHighlight.SetSize(itemToHighlight);
                inventoryHighlight.SetPosition(selectedItemGrid, itemToHighlight, itemToHighlight.onGridPositionX, itemToHighlight.onGridPositionY);
            }
            else
            {
                inventoryHighlight.Show(false);
            }
        }
        // 持っているとき
        else
        {
            //inventoryHighlight.Show(selectedItemGrid.BoundryCheck(
            //    positionOnGrid.x, positionOnGrid.y,
            //    selectedItem.WIDTH, selectedItem.HEIGHT,
            //    selectedItem.itemData),
            //    selectedItem.COMPOSITION
            //    );
            inventoryHighlight.Show(selectedItemGrid.BoundryCheck_ver16(
                positionOnGrid.x, positionOnGrid.y,
                selectedItem.WIDTH, selectedItem.HEIGHT,
                selectedItem),
                selectedItem.COMPOSITION
                );
            //inventoryHighlight.SetSize(selectedItem);
            inventoryHighlight.SetPosition(selectedItemGrid, selectedItem, positionOnGrid.x, positionOnGrid.y);
        }
    }

    /*
     * アイテムを選択状態で追加 selectedItemに入る
     */
    private GameObject CreateItem(List<ItemData> items, int num, ref InventoryItem refInventory, ref RectTransform rect)
    {
        //if (!(num < items.Count))
        if (num < 0 || items.Count <= num)
        {
            Debug.Log("null Itemnum");
            return null;
        }

        // prefab生成
        GameObject CreatePrefabItem = Instantiate(itemPrefab);
        InventoryItem inventoryItem = CreatePrefabItem.GetComponent<InventoryItem>();
        refInventory = inventoryItem;

        // canvasの子供に設定
        rect = inventoryItem.GetComponent<RectTransform>(); // 変更ver4

        rect.SetParent(canvasTransform); // 変更ver4

        // 位置入れ替え
        rect.SetAsLastSibling(); // 変更ver4

        // ランダムでItemDataを設定
        inventoryItem.Set(items[num]);

        // 変更_ver3
        inventoryItem.SetDiff(new Vector2Int(0, 0));

        return CreatePrefabItem;
    }
    private GameObject CreateItem(ItemData itemData, ref InventoryItem refInventory, ref RectTransform rect)
    {
        // prefab生成
        GameObject CreatePrefabItem = Instantiate(itemPrefab);
        InventoryItem inventoryItem = CreatePrefabItem.GetComponent<InventoryItem>();
        refInventory = inventoryItem;

        // canvasの子供に設定
        rect = inventoryItem.GetComponent<RectTransform>(); // 変更ver4

        rect.SetParent(canvasTransform); // 変更ver4

        // 位置入れ替え
        rect.SetAsLastSibling(); // 変更ver4

        // ランダムでItemDataを設定
        inventoryItem.Set(itemData);

        // 変更_ver3
        inventoryItem.SetDiff(new Vector2Int(0, 0));

        return CreatePrefabItem;
    }
    public GameObject CreateItem_ItemGridcs(ItemData itemData)
    {
        // prefab生成
        GameObject CreatePrefabItem = Instantiate(itemPrefab);
        InventoryItem inventoryItem = CreatePrefabItem.GetComponent<InventoryItem>();

        // canvasの子供に設定
        RectTransform rect = inventoryItem.GetComponent<RectTransform>(); // 変更ver4

        rect.SetParent(canvasTransform); // 変更ver4

        // 位置入れ替え
        rect.SetAsLastSibling(); // 変更ver4

        // ランダムでItemDataを設定
        inventoryItem.Set(itemData);

        // 変更_ver3
        inventoryItem.SetDiff(new Vector2Int(0, 0));

        return CreatePrefabItem;
    }

    // ランダムなアイテムを入る位置に配置する
    private void InsertRandomItem(ItemGrid itemGrid)
    {
        // 入るインベントリがない場合
        if (itemGrid == null)
        {
            Debug.Log("NoInventory");
            return;
        }

        //CreateRandomItem();
        CreateItem(I_items, UnityEngine.Random.Range(0, I_items.Count), ref selectedItem, ref rectTransform);
        InventoryItem itemToInsert = selectedItem;
        selectedItem = null;
        InsertItem(itemToInsert, itemGrid);
    }
    public void InsertRandomItem_StrageInventory(ItemGrid itemGrid)
    {
        // 入るインベントリがない場合
        /*if (TempoStrageInventory == null)
        {
            Debug.Log("NoInventory");
            return;
        }

        GameObject tempoGameObject = CreateItem(I_items, UnityEngine.Random.Range(0, I_items.Count), ref selectedItem_tepo, ref rectTransform_tempo);
        InventoryItem itemToInsert = selectedItem_tepo;
        selectedItem_tepo = null;
        bool re = InsertItem(itemToInsert, itemGrid);
        Debug.Log("BB");
        if (!re)
        {
            Destroy(tempoGameObject);
        }*/
    }

    /*
     * itemToInsertを入る位置に配置する
     */
    private bool InsertItem(InventoryItem itemToInsert, ItemGrid itemGrid)
    {
        Vector2Int? posOnGrid = itemGrid.FindSpaceForObject(itemToInsert);

        // 空きにある場合
        if (posOnGrid == null)
        {
            Debug.Log("NoInventory");
            return false;
        }

        itemGrid.PlaceItem(itemToInsert, posOnGrid.Value.x, posOnGrid.Value.y);
        return true;
    }
    private bool ScatterInsertItem(InventoryItem inventoryItem)
    {
        Vector2Int? posOnGrid = mainItemGrid.FindRandomSpaceForObject(inventoryItem);

        // 空きにある場合
        if (posOnGrid == null)
        {
            Debug.Log("NoInventory");
            return false;
        }

        mainItemGrid.PlaceItem(inventoryItem, posOnGrid.Value.x, posOnGrid.Value.y);
        return true;
    }

    /*
     * 回転
     */
    private void RotateItem()
    {
        if (selectedItem == null) { return; }

        selectedItem.Rotate();
        ReHandleHighlight();
    }

    /*
     * 左クリック
     */
    private void LeftMouseButtonClick()
    {
        Vector2Int tileGridPosition = GetTileGridPosition();

        if (selectedItem == null)
        {
            bool canUseGrid = selectedItemGrid.GetCanuseGrid(tileGridPosition.x, tileGridPosition.y);
            if (!canUseGrid) return;

            // アイテムを取り出す
            PickUpItem(tileGridPosition);
        }
        else
        {
            bool canUseGrid =
                selectedItemGrid.CheckCanuseGrid(tileGridPosition.x, tileGridPosition.y, selectedItem.WIDTH, selectedItem.HEIGHT, selectedItem.REMOVEPOSI);
            if (!canUseGrid) return;

            InventoryItem selectedItem_ = selectedItem;

            // 取り出したアイテムを追加
            PlaceItem(tileGridPosition);

            if (selectedItemGrid == mainItemGrid)
            {
                selectedItem_.SetCanUse(true);

                SetMultiItem(selectedItem_);
            }
            else
            {
                selectedItem_.SetCanUse(false);
            }



            DestroyLandmark();

            selectedItem_ = null;
        }
    }


    /*
     * 位置調整
     */
    private Vector2Int GetTileGridPosition()
    {
        Vector2 mousePosition = Input.mousePosition;
        mousePosition += new Vector2(40, -40);

        if (selectedItem != null)
        {
            mousePosition.x -= (selectedItem.WIDTH - 1) * ItemGrid.tileSizeWidth / 2;
            mousePosition.y += (selectedItem.HEIGHT - 1) * ItemGrid.tileSizeHeight / 2;
        }
        return selectedItemGrid.GetTileGridPosition(mousePosition);
    }

    /*
     * アイテムを取り出す
     */
    private void PickUpItem(Vector2Int tileGridPosition)
    {
        audioSource.PlayOneShot(PickUpSound);

        selectedItem = mainItemGrid.PickUpItem(tileGridPosition.x, tileGridPosition.y);
        if (selectedItem != null)
        {
            rectTransform = selectedItem.GetComponent<RectTransform>();
            selectedItem.SetNowGrid(null);
        }
    }

    /*
     * 取り出したアイテムを追加
     */
    private void PlaceItem(Vector2Int tileGridPosition)
    {
      

        bool re = selectedItemGrid.PlaceItem(selectedItem, tileGridPosition.x, tileGridPosition.y, ref overlapItem);
        // おけた場合
        if (re)
        {
            audioSource.PlayOneShot(PutSound);

            selectedItem.SetNowGrid(mainItemGrid);

            selectedItem = null;
            // 重なっている場合入れ替える
            if (overlapItem != null)
            {
                selectedItem = overlapItem;
                overlapItem = null;
                rectTransform = selectedItem.GetComponent<RectTransform>();
                // 位置入れ替え
                rectTransform.SetAsLastSibling();
            }
        }
    }

    InventoryItem changeOverlapItem = null;
    /*
     * MultiItem生成 変更_ver5
     */
    private void SetMultiItem(InventoryItem sourceItemData)
    {
        // ver9
        // sourceItemDataの進化先一覧配列
        combiItems.SetItoM(sourceItemData.itemData);
        List<ItemData[]> ItoMdataList = combiItems.GetitemData_M_List();

        // mainInventoryにある種類ごとに入れる配列
        List<List<InventoryItem>> mainDataList = new();
        Search_ItemData(ref mainDataList);

        // 消すアイテム配列
        List<InventoryItem> DestroyItem;

        // 進化先の数だけ繰り返す
        foreach (ItemData[] ItoMdata in ItoMdataList)
        {
            bool checkIn = false;

            // itemData_M_Listに入っている位置
            int sinnkanum = combiItems.GetMnumber(ItoMdata[0]);
            // ItoMdata[0]のIto_DataList呼び出し
            Vector2Int[] ItoDataList = combiItems./*GetIto_DataList*/Getvector2Int_M_List()[sinnkanum];

            // 進化に必要なアイテムだけ繰り返す
            for (int i = 1; i < ItoMdata.Length; i++)
            {
                // sourceItemData.itemDataが含まれていたら
                if (sourceItemData.itemData == ItoMdata[i])
                {
                    checkIn = true;         /// A
                    break;
                }
            }

            // 変更_ver11                      /// A
            if (checkIn)
            {
                // mainInventoryにある種類の数繰り返す
                foreach (var mainData in mainDataList)
                {
                    DestroyItem = new();
                    int tyousei = -1;
                    // ペアの数だけ繰り返す
                    for (int i = 0; i < 2; i++)
                    {
                        // ペアだった場合 && sourceItemDataと同じじゃなかった場合
                        if (mainData[0].itemData == ItoMdata[i + 1] && mainData[0].itemData != sourceItemData.itemData)
                        {
                            // そのペアが指定の位置にあるかどうか
                            for (int j = 0; j < mainData.Count; j++)
                            {
                                /////////////////// 変更_ver13
                                // sourceItemDataから見たwayItemの位置ではなく、mainDataから見たwayItemへ
                                // 方向にあるInventoryItem
                                int checkX = mainData[j].onGridPositionX - sourceItemData.onGridPositionX;
                                int checkY = mainData[j].onGridPositionY - sourceItemData.onGridPositionY;

                                // 変更_ver13
                                bool checkOver = false;
                                InventoryItem wayItem = null;
                                foreach (var overitem in mainItemGrid.GetOverlapItemSlot(checkX + sourceItemData.onGridPositionX, checkY + sourceItemData.onGridPositionY))
                                {
                                    if (overitem == mainData[j])
                                    {
                                        checkOver = true;
                                        wayItem = overitem;
                                        break;
                                    }
                                }
                                if (!checkOver || wayItem == null) continue;

                                // wayItemのOnGridがmainDataと同じ場合
                                if (!(wayItem.onGridPositionX == mainData[j].onGridPositionX &&
                                    wayItem.onGridPositionY == mainData[j].onGridPositionY))
                                    continue;


                                int num;
                                switch ((int)sourceItemData.GetComponent<RectTransform>().eulerAngles.z)
                                {
                                    case 0:
                                        num = 0;
                                        break;
                                    case 270:
                                        num = 1;
                                        break;
                                    case 180:
                                        num = 2;
                                        break;
                                    case 90:
                                        num = 3;
                                        break;
                                    default:
                                        return;
                                }
                                Vector2Int ItoDataList_ = ItoDataList[num];
                                ItoDataList_.x *= tyousei;
                                ItoDataList_.y *= tyousei;
                                if (new Vector2Int(sourceItemData.onGridPositionX + ItoDataList_.x, sourceItemData.onGridPositionY + ItoDataList_.y) !=
                                    new Vector2Int(mainData[j].onGridPositionX, mainData[j].onGridPositionY))
                                    continue;


                                // 同じ向きか
                                if (sourceItemData.gameObject.transform.rotation.z != wayItem.gameObject.transform.rotation.z) continue;

                                // overlapを保管
                                changeOverlapItem = selectedItem;

                                DestroyItem.Add(sourceItemData);
                                DestroyItem.Add(wayItem);

                                mainItemGrid.CleanGridReference_Sikayou(sourceItemData);
                                mainItemGrid.CleanGridReference_Sikayou(wayItem);

                                // 生成
                                ChengeItem(
                                    DestroyItem,
                                    M_items,
                                    GetMnumber(ItoMdata[0], M_items),
                                    (int)sourceItemData.gameObject.GetComponent<RectTransform>().eulerAngles.z / 90);

                                // overlapを戻す
                                selectedItem = changeOverlapItem;

                                ReHandleHighlight();
                                return;
                            }
                        }
                        tyousei *= -1;
                    }
                }
            }
        }
    }

    private int GetMnumber(ItemData checkItemDara, List<ItemData> itemPool)
    {
        int count = 0;
        foreach (var itemData in itemPool)
        {
            count++;
            if (itemData == checkItemDara)
            {
                break;
            }
        }
        return count - 1;
    }

    /*
     * DestroyItem:消すアイテム群
     * ItemList:アイテム所間先
     * num:アイテム所間先の番号
     * z:配置するときの回転
     */
    private void ChengeItem(List<InventoryItem> DestroyItem, List<ItemData> ItemList, int num, int z)
    {
        List<Vector2Int> compareOnGrid = new();

        //ver_7
        // アイテム削除
        foreach (InventoryItem inventoryItem in DestroyItem)
        {
            if (inventoryItem == null) continue;

            Destroy(inventoryItem.gameObject);

            compareOnGrid.Add(new Vector2Int(inventoryItem.onGridPositionX, inventoryItem.onGridPositionY));
        }

        Vector2Int TopLeft = CompareOnGrid(compareOnGrid);
        RectTransform A = null;
        if (changeOverlapItem == null)
            CreateItem(ItemList, num, ref selectedItem, ref rectTransform);
        else
            CreateItem(ItemList, num, ref selectedItem, ref A);

        InventoryItem itemToInsert = selectedItem;
        selectedItem = null;
        switch (z)
        {
            case 0:
                break;
            case 3:
                itemToInsert.Rotate();
                break;
            case 2:
                itemToInsert.Rotate();
                itemToInsert.Rotate();
                break;
            case 1:
                itemToInsert.Rotate();
                itemToInsert.Rotate();
                itemToInsert.Rotate();
                break;
            default:
                break;
        }

        ////////////////////////////////////////追加(カイト)↓
        //合成に成功したらレシピ表示

        if (TutorialDisplay.instance != null)
        {
            //チュートリアル表示
            TutorialDisplay.instance.SetDisPlayFlag(3, true);
        }
           

        //剣
        if (itemToInsert.itemData.name == "M01")
        {
            ItemRecipe.instance.SetSynthesisFlag(0);
        }

        //L字
        if (itemToInsert.itemData.name == "M02")
        {
            ItemRecipe.instance.SetSynthesisFlag(1);
        }

        //手裏剣
        if (itemToInsert.itemData.name == "M04")
        {
            ItemRecipe.instance.SetSynthesisFlag(2);
        }

        //斧
        if (itemToInsert.itemData.name == "M05")
        {
            ItemRecipe.instance.SetSynthesisFlag(3);
        }

        //スラアク
        if (itemToInsert.itemData.name == "M03")
        {
            ItemRecipe.instance.SetSynthesisFlag(4);
        }

        //銃
        if (itemToInsert.itemData.name == "M06")
        {
            ItemRecipe.instance.SetSynthesisFlag(5);
        }

        //6 棍棒
        if (itemToInsert.itemData.name == "M07")
        {
            ItemRecipe.instance.SetSynthesisFlag(6);
        }

        //7 鞭
        if (itemToInsert.itemData.name == "M08")
        {
            ItemRecipe.instance.SetSynthesisFlag(7);
        }

        //8 人形
        if (itemToInsert.itemData.name == "M09")
        {
            ItemRecipe.instance.SetSynthesisFlag(8);
        }

        //9 弓
        if (itemToInsert.itemData.name == "M10")
        {
            ItemRecipe.instance.SetSynthesisFlag(9);
        }

        //10 笛
        if (itemToInsert.itemData.name == "M11")
        {
            ItemRecipe.instance.SetSynthesisFlag(10);
        }

        //11 王冠
        if (itemToInsert.itemData.name == "M12")
        {
            ItemRecipe.instance.SetSynthesisFlag(11);
        }

        //エフェクト生成
        GameObject prefab = (GameObject)Instantiate(EffectPrehub);
        prefab.transform.SetParent(itemToInsert.transform, false);
        prefab.transform.position = new Vector3(itemToInsert.transform.position.x, itemToInsert.transform.position.y, 0.0f);

        //効果音再生
        audioSource.PlayOneShot(SynthesisSound);

        ////////////////////////////////////////追加(カイト)↑


        mainItemGrid.PlaceItem(itemToInsert, TopLeft.x, TopLeft.y);
    }

    /*
     * DestroyItemのOnGridを比べ、どちらが左上にいるか
     */
    private Vector2Int CompareOnGrid(List<Vector2Int> compareOnGrid)
    {
        Vector2Int TopLeft = compareOnGrid[0];

        for (int i = 1; i < compareOnGrid.Count; i++)
        {
            if (compareOnGrid[i].x < TopLeft.x)
            {
                TopLeft.x = compareOnGrid[i].x;
            }
            if (compareOnGrid[i].y < TopLeft.y)
            {
                TopLeft.y = compareOnGrid[i].y;
            }
        }

        return TopLeft;
    }

    /*
     * 移動
     */
    private void ItemIconDrag()
    {
        if (selectedItem != null && rectTransform != null)
        {
            rectTransform.position = Input.mousePosition;
            rectTransform.position += new Vector3(40, -40, 0);
        }
    }
    private void HilightCombiItems()
    {
        if (selectedItem != null && rectTransform != null && !checkPlaceItem)
        {
            checkPlaceItem = true;
            // 丸配置****************************:::::
            // mainInventoryにあるアイテムの進化先にある場合

            // selectedItemの進化先一覧配列
            combiItems.SetItoM(selectedItem.itemData);
            List<ItemData[]> ItoMdataList = combiItems.GetitemData_M_List();

            // mainInventoryにある種類ごとに入れる配列
            List<List<InventoryItem>> mainDataList = new();
            Search_ItemData(ref mainDataList);

            // 進化もとにあるものを検索
            foreach (var ItoMdata in ItoMdataList)
            {
                // itemData_M_Listに入っている位置
                int sinnkaNum = combiItems.GetMnumber(ItoMdata[0]);
                // ItoMdata[0]のIto_DataList呼び出し
                Vector2Int[] ItoDataList = combiItems./*GetIto_DataList*/Getvector2Int_M_List()[sinnkaNum];


                for (int i = 1; i < ItoMdata.Length; i++)
                {
                    // mainにあるitemDataから検索
                    foreach (var mainData in mainDataList)
                    {
                        // 同じitemDataだったら && 自らのitemDataと違ったら
                        if (ItoMdata[i] == mainData[0].itemData && ItoMdata[i] != selectedItem.itemData)
                        {
                            int tyousei = 1;
                            // 対象が進化先アイテムの場合
                            if (mainData[0].itemData == ItoMdata[0])
                            {
                                continue;
                            }
                            if (selectedItem.itemData == ItoMdata[0])
                            {
                                continue;
                            }
                            if (mainData[0].itemData == ItoMdata[2])
                            {
                                tyousei = -1;
                            }

                            // 丸ごと計算
                            /*foreach (var mainData_ in mainData)
                            {
                                // もしselectedItemがmainData_の角度だった場合のWIDTH HEIGHT
                                int MToS_WIDTH, MToS_HEIGHT;
                                if (mainData_.rotated == false)
                                {
                                    MToS_WIDTH = selectedItem.itemData.width;
                                    MToS_HEIGHT = selectedItem.itemData.height;
                                }
                                else
                                {
                                    MToS_WIDTH = selectedItem.itemData.height;
                                    MToS_HEIGHT = selectedItem.itemData.width;
                                }

                                for (int x = 0; x < MToS_WIDTH; x++)
                                {
                                    for (int y = 0; y < MToS_HEIGHT; y++)
                                    {
                                        GameObject CreateTestPrefabItem = Instantiate(canMovePrefab);
                                        TestItemList.Add(CreateTestPrefabItem);
                                        CreateTestPrefabItem.transform.SetParent(mainItemGrid.transform);


                                        Vector2 position = new();

                                        int num;
                                        switch ((int)mainData_.GetComponent<RectTransform>().eulerAngles.z)
                                        {
                                            case 0:
                                                num = 0;
                                                break;
                                            case 270:
                                                num = 1;
                                                break;
                                            case 180:
                                                num = 2;
                                                break;
                                            case 90:
                                                num = 3;
                                                break;
                                            default:
                                                continue;
                                        }
                                        Vector2Int ItoDataList_ = ItoDataList[num] * tyousei;

                                        // OnGridが左上の角に来るように
                                        RectTransform mainrect = mainData_.GetComponent<RectTransform>();
                                        float z = mainrect.localEulerAngles.z;
                                        if (z == 0
                                            ||
                                            z == 270)
                                        {
                                            position.x = ItoDataList_.x * -100 - 100 * x + 100 * 1 / 2;
                                            position.y = ItoDataList_.y * 100 - 100 * y + 100 * 1 / 2;
                                        }
                                        else
                                        {
                                            position.x = ItoDataList_.x * -100 + 100 * x + 100 * 1 / 2;
                                            position.y = ItoDataList_.y * 100 + 100 * y + 100 * 1 / 2;
                                        }
                                        position.x = ItoDataList_.x * -100 + 100 * x + 50;
                                        position.y = ItoDataList_.y * 100 - 100 * y - 50;

                                        // 対象へ移動
                                        position.x += mainData_.onGridPositionX * 100;
                                        position.y -= mainData_.onGridPositionY * 100;

                                        CreateTestPrefabItem.GetComponent<RectTransform>().localPosition = position;


                                        // 色替え
                                        RectTransform recttra = mainItemGrid.GetComponent<RectTransform>();
                                        Vector2 posi = CreateTestPrefabItem.transform.position;
                                        Vector2 positionOnTheGrid = new();
                                        positionOnTheGrid.x = posi.x - recttra.position.x;
                                        positionOnTheGrid.y = recttra.position.y - posi.y;

                                        Vector2Int tileGridPosition = new();
                                        tileGridPosition.x = (int)((positionOnTheGrid.x / 100) - 0.5f);
                                        tileGridPosition.y = (int)((positionOnTheGrid.y / 100) - 0.5f);

                                        // 範囲外の場合
                                        if (!mainItemGrid.BoundryCheck(tileGridPosition.x, tileGridPosition.y, 1, 1))
                                        {
                                            CreateTestPrefabItem.GetComponent<UnityEngine.UI.Image>().color = new Color32(255, 0, 0, 100);
                                        }
                                        // すでにおかれていた場合
                                        else if (!mainItemGrid.CheckAvailableSpace(tileGridPosition.x, tileGridPosition.y, 1, 1))
                                        {
                                            CreateTestPrefabItem.GetComponent<UnityEngine.UI.Image>().color = new Color32(255, 255, 0, 100);
                                        }
                                    }
                                }
                            }*/

                            // 変更_ver15
                            // 半透明なアイテムを配置
                            foreach (var mainData_ in mainData)
                            {
                                // OnGridを基準に回転させた場所に配置

                                GameObject CreatePrefabItem = Instantiate(selectedItem.gameObject);
                                TestItemList.Add(CreatePrefabItem);
                                RectTransform preRect = CreatePrefabItem.GetComponent<RectTransform>();
                                UnityEngine.UI.Image preImage = CreatePrefabItem.GetComponent<UnityEngine.UI.Image>();

                                Vector3 mainRect = mainData_.GetComponent<RectTransform>().localPosition;

                                preRect.SetParent(mainItemGrid.transform);

                                int num;
                                switch ((int)mainData_.GetComponent<RectTransform>().eulerAngles.z)
                                {
                                    case 0:
                                        num = 0;
                                        break;
                                    case 270:
                                        num = 1;
                                        break;
                                    case 180:
                                        num = 2;
                                        break;
                                    case 90:
                                        num = 3;
                                        break;
                                    default:
                                        continue;
                                }
                                // もしselectedItemがmainData_の角度だった場合のWIDTH HEIGHT
                                int MToS_WIDTH, MToS_HEIGHT;
                                if (mainData_.rotated == false)
                                {
                                    MToS_WIDTH = selectedItem.itemData.width;
                                    MToS_HEIGHT = selectedItem.itemData.height;
                                }
                                else
                                {
                                    MToS_WIDTH = selectedItem.itemData.height;
                                    MToS_HEIGHT = selectedItem.itemData.width;
                                }

                                preRect.localPosition = new(
                                    ((float)MToS_WIDTH / 2 + ItoDataList[num].x * tyousei + mainData_.onGridPositionX) * 100,
                                    -((float)MToS_HEIGHT / 2 + ItoDataList[num].y * tyousei + mainData_.onGridPositionY) * 100,
                                    mainRect.z);

                                preRect.eulerAngles = mainData_.GetComponent<RectTransform>().eulerAngles;

                                RectTransform recttra = mainItemGrid.GetComponent<RectTransform>();
                                Vector2 posi = CreatePrefabItem.transform.position;
                                Vector2 positionOnTheGrid = new();
                                positionOnTheGrid.x = posi.x - recttra.position.x;
                                positionOnTheGrid.y = recttra.position.y - posi.y;
                                Vector2Int tileGridPosition = new((int)((positionOnTheGrid.x / 100) - 0.5f), (int)((positionOnTheGrid.y / 100) - 0.5f));
                                if (!mainItemGrid.BoundryCheck(tileGridPosition.x, tileGridPosition.y, 1, 1))
                                {
                                    preImage.color = new Color32(255, 50, 50, 150);
                                }
                                else if (!mainItemGrid.CheckAvailableSpace(tileGridPosition.x, tileGridPosition.y, 1, 1))
                                {
                                    preImage.color = new Color32(255, 255, 160, 150);
                                }
                                else preImage.color = new Color32(255, 255, 255, 150);
                                //return;
                            }
                        }
                    }
                }
            }
        }
    }

    /*
     * HP変動
     */
    public void AddHP(int num)
    {
        // マイナス
        if (num < 0)
        {
            if (HPItems.Count == 0)
            {
                Debug.Log("NoHP");
                return;
            }
            // ハート削除
            for (int i = (num * -1) - 1; -1 < i; i--)
            {
                int hpnumber = 0;
                if (selectedItem == null)
                {
                    hpnumber = HPItems[i].GetComponent<HPItem>().GetNum();
                    mainItemGrid.PickUpItem(HPItems[i].onGridPositionX, HPItems[i].onGridPositionY);
                    Destroy(HPItems[i].GameObject());
                    HPItems.RemoveAt(i);
                }
                else if (selectedItem.itemData == I_items[0])
                {
                    Debug.Log("kaisi");
                    hpnumber = selectedItem.GetComponent<HPItem>().GetNum();
                    HPItems.RemoveAt(hpnumber);
                    Destroy(selectedItem.GameObject());
                    Debug.Log("syuuryou");
                }
                else
                {
                    hpnumber = HPItems[i].GetComponent<HPItem>().GetNum();
                    mainItemGrid.PickUpItem(HPItems[i].onGridPositionX, HPItems[i].onGridPositionY);
                    Destroy(HPItems[i].GameObject());
                    HPItems.RemoveAt(i);
                }

                int CCC = 0;
                Debug.Log(hpnumber);
                foreach (var hpItem in HPItems)
                {
                    HPItem HPItem_ = hpItem.GetComponent<HPItem>();
                    if (hpnumber < HPItem_.GetNum())
                    {
                        Debug.Log("前  " + HPItem_.GetNum());
                        HPItem_.SetNum(HPItem_.GetNum() - 1);
                        Debug.Log("後  " + HPItem_.GetNum());
                        CCC++;
                    }
                }
                Debug.Log(CCC);
            }
        }
        // プラス
        else
        {
            // ハート生成
            for (int i = 0; i < num; i++)
            {
                InventoryItem HPItem = null;
                CreateItem(I_items, 0, ref HPItem, ref rectTransform).GetComponent<RectTransform>().SetParent(mainItemGrid.transform);
                if (ScatterInsertItem(HPItem))
                {
                    // 回復
                    HPItem.AddComponent<HPItem>();
                    HPItem.GetComponent<HPItem>().SetNum(HPItems.Count);
                    HPItems.Add(HPItem);
                    //Debug.Log(HPItems.Count);
                }
                else
                {
                    Destroy(HPItem.GameObject());
                    break;
                }
            }
        }
    }
    public void SetHPItms(InventoryItem hpitem)
    {
        hpitem.AddComponent<HPItem>();
        hpitem.GetComponent<HPItem>().SetNum(HPItems.Count);
        HPItems.Add(hpitem);
        Debug.Log(hpitem);
    }
    public List<InventoryItem> GetHPItms()
    {
        return HPItems;
    }

    public bool CheckSelectedItem()
    {
        if (selectedItem != null) return false;
        return true;
    }

    public InventoryItem GetSelectedItem()
    {
        return selectedItem;
    }
    public void SetSelectedItem(ItemData itemData)
    {
        if (itemData == null)
        {
            Debug.Log("CC");
            selectedItem = null;
            return;
        }
        CreateItem(itemData, ref selectedItem, ref rectTransform);
    }

    public void DestroyLandmark()
    {
        foreach (var testItem in TestItemList)
        {
            Destroy(testItem);
        }
        TestItemList.Clear();
        checkPlaceItem = false;
    }
}
