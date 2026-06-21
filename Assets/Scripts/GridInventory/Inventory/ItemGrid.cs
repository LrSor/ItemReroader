using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

/* =======================================
   インベントリに適用
 ======================================= */


public class ItemGrid : MonoBehaviour
{
    //[Header("1ブロックの大きさ")]
    public const float tileSizeWidth = 100;
    public const float tileSizeHeight = 100;

    [SerializeField] InventoryController inventoryController;

    [Header("全体のブロック数")]
    [SerializeField] int gridSizeWidth = 1;
    [SerializeField] int gridSizeHeight = 1;
    bool[,] canuseGrid;
    [SerializeField] GameObject Tile;
    [SerializeField] GameObject TileFile;

    [Header("選択したアイテム保管所")]
    [SerializeField] RectTransform SelectItemFile;

    // このインベントリのスロット
    InventoryItem[,] inventoryItemSlot;
    List<InventoryItem>[,] overlapItemSlot;

    // このインベントリのrect
    RectTransform rectTransform;

    // 埋まっている大きさ
    public int occupySize;

    public int GridSize { get => gridSizeWidth * gridSizeHeight; }

    private List<InventoryItem> inventoryItems;


    InventoryProtection Protection;

    [Header("ロック効果音")]
    [SerializeField] private AudioClip LockSE;

    [Header("燃える効果音")]
    [SerializeField] private AudioClip FireSE;

    AudioSource audioSource;

    private void Awake()
    {
        Protection = GameObject.Find("DontDestroyProtection").GetComponent<InventoryProtection>();

        rectTransform = GetComponent<RectTransform>();


        rectTransform.sizeDelta = new(gridSizeWidth * tileSizeWidth, gridSizeHeight * tileSizeHeight);


        // 新しい初期化処理
        LoadProtection();

        for (int y = 0; y < gridSizeHeight; y++)
        {
            for (int x = 0; x < gridSizeWidth; x++)
            {
                if (canuseGrid[x, y])
                {
                    GameObject CreatePrefabItem = Instantiate(Tile);
                    RectTransform rect = CreatePrefabItem.GetComponent<RectTransform>();
                    rect.SetParent(TileFile.transform);

                    rect.localPosition = new(x * tileSizeWidth, -y * tileSizeHeight);
                }
            }
        }
    }
    private void Start()
    {
        if (Protection.GetselectedItemData() != null)
        {
            inventoryController.SetSelectedItem(Protection.GetselectedItemData());
        }

        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            RandomDelete_canuseGrid();
        }
    }

    /*
     * 読み込み 書き出し
     */
    public void LoadProtection()
    {
        Debug.Log("Load");
        // 新しい初期化処理
        canuseGrid = Protection.GetcanuseGrid();
        inventoryItems = /*Protection.GetinventoryItems()*/new List<InventoryItem>();
        inventoryItemSlot = /*Protection.GetinventoryItemSlot()*/new InventoryItem[gridSizeWidth, gridSizeHeight];
        overlapItemSlot = /*Protection.GetoverlapItemSlot()*/new List<InventoryItem>[gridSizeWidth, gridSizeHeight];
        occupySize = /*Protection.GetoccupySize()*/0;
        int ItemsCount = Protection.GetinventoryItems().Count;
        for (int i = 0; i < ItemsCount; i++)
        {
            GameObject pritem = Protection.CreateSlotItem(i);
            InventoryItem inventoryItem = pritem.GetComponent<InventoryItem>();
            PlaceItem(inventoryItem, inventoryItem.onGridPositionX, inventoryItem.onGridPositionY);
            if (inventoryItem.itemData.number == 0)
            {
                inventoryController.SetHPItms(inventoryItem);
            }
        }
    }

    public void SaveProtection()
    {
        Protection.SetcanuseGrid(canuseGrid);
        Protection.SetinventoryItems(inventoryItems);
        if (inventoryController.GetSelectedItem() != null)
        {
            Protection.SetselectedItemData(inventoryController.GetSelectedItem().itemData);
        }

        Protection.Resetrotatesize();
        foreach (var item in inventoryItems)
        {
            int z = (int)item.GetComponent<RectTransform>().eulerAngles.z / 90;
            Protection.Setrotatesize(z);
        }
    }




    internal InventoryItem GetItem(int x, int y)
    {
        return inventoryItemSlot[x, y];
    }

    internal int GetOccupySize()
    {
        return occupySize;
    }
    internal List<InventoryItem> GetOverlapItemSlot(int x, int y)
    {
        return overlapItemSlot[x, y];
    }
    internal bool GetCanuseGrid(int x, int y)
    {
        if (canuseGrid.GetLength(0) - 1 < x || x < 0 || canuseGrid.GetLength(1) - 1 < y || y < 0) return false;
        return canuseGrid[x, y];
    }

    Vector2 positionOnTheGrid = new();
    Vector2Int tileGridPosition = new();
    /*
     * インベントリ内の立ち位置正規化
     * mousePosition : 画面座標
     */
    public Vector2Int GetTileGridPosition(Vector2 mousePosition)
    {
        positionOnTheGrid.x = mousePosition.x - rectTransform.position.x;
        positionOnTheGrid.y = rectTransform.position.y - mousePosition.y;

        tileGridPosition.x = (int)(positionOnTheGrid.x / tileSizeWidth);
        tileGridPosition.y = (int)(positionOnTheGrid.y / tileSizeHeight);

        return tileGridPosition;
    }

    /*
     * スロットにアイテムを追加する
     * inventoryItem : アイテム
     * posX, posY : インベントリ内の位置(整数)
     */
    public void PlaceItem(InventoryItem inventoryItem, int posX, int posY)
    {
        // rectTransform_をインベントリの子に
        RectTransform rectTransform_ = inventoryItem.GetComponent<RectTransform>();
        rectTransform_.SetParent(rectTransform);
        rectTransform_.SetAsFirstSibling();

        // スロットに設定
        for (int x = 0; x < inventoryItem.WIDTH; x++)
        {
            for (int y = 0; y < inventoryItem.HEIGHT; y++)
            {
                if (overlapItemSlot[posX + x, posY + y] == null) overlapItemSlot[posX + x, posY + y] = new();
                overlapItemSlot[posX + x, posY + y].Add(inventoryItem);

                bool checkRemove = false;
                foreach (var itemposi in inventoryItem.REMOVEPOSI)
                {
                    if (itemposi == new Vector2Int(x, y))
                    {
                        //inventoryItemSlot[posX + x, posY + y] = null;
                        checkRemove = true;
                        break;
                    }
                }
                if (!checkRemove)
                {
                    overlapItemSlot[posX + x, posY + y].Remove(inventoryItemSlot[posX + x, posY + y]);
                    inventoryItemSlot[posX + x, posY + y] = inventoryItem;
                    occupySize++;
                }
            }
        }

        // 起点設定
        inventoryItem.onGridPositionX = posX;
        inventoryItem.onGridPositionY = posY;

        // 位置調整
        Vector2 position = CalculatePositionOnGrid(inventoryItem, posX, posY);

        rectTransform_.localPosition = position;

        inventoryItems.Add(inventoryItem);
    }
    public bool PlaceItem(InventoryItem inventoryItem, int posX, int posY, ref InventoryItem overlapItem)
    {
        //Debug.Log(inventoryItem + "\n" + posX + "  " + posY + "\n" + overlapItem);
        // おける場所かチェック
        //if (BoundryCheck(posX, posY, inventoryItem.WIDTH, inventoryItem.HEIGHT, inventoryItem.itemData) == false)
        if (BoundryCheck_ver16(posX, posY, inventoryItem.WIDTH, inventoryItem.HEIGHT, inventoryItem) == false)
        {
            return false;
        }

        // 下に何かあったら
        if (OrverlapCheck(posX, posY, inventoryItem.WIDTH, inventoryItem.HEIGHT, inventoryItem.REMOVEPOSI, ref overlapItem) == false)
        {
            overlapItem = null;
            return false;
        }

        // overlapItemが移動した後の専有削除
        if (overlapItem != null)
        {
            CleanGridReference(overlapItem);
            CleanGridReference_overlapItem(overlapItem);
            CleaReference_NectSceneItems(overlapItem);
        }

        // inventoryItemを設置
        PlaceItem(inventoryItem, posX, posY);

        // おける
        return true;
    }
    public void CleanGridReference_Sikayou(InventoryItem I_Item)
    {
        // overlapItemが移動した後の専有削除
        CleanGridReference(I_Item);
        CleanGridReference_overlapItem(I_Item);
        CleaReference_NectSceneItems(I_Item);
    }

    /*
     * インベントリごとの位置調整
     */
    public Vector2 CalculatePositionOnGrid(InventoryItem inventoryItem, int posX, int posY)
    {
        Vector2 position = new();
        position.x = posX * tileSizeWidth + tileSizeWidth * inventoryItem.WIDTH / 2;
        position.y = -(posY * tileSizeHeight + tileSizeHeight * inventoryItem.HEIGHT / 2);
        return position;
    }

    /*
     * 下に何個あるか調べる
     * 一つの場合overlapItemに入れる
     */
    private bool OrverlapCheck(int posX, int posY, int width, int height, List<Vector2Int> list, ref InventoryItem overlapItem)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                bool listCheck = true; 
                foreach (var item in list)
                {
                    listCheck = true;
                    // 何かあった場合
                    if (item == new Vector2Int(x, y))
                    {
                        listCheck = false;
                        break;
                    }
                }
                // 何かあった場合
                if (inventoryItemSlot[posX + x, posY + y] != null && listCheck)
                {
                    // 一つ  ロック状態か
                    if (overlapItem == null && !inventoryItemSlot[posX + x, posY + y].GetSlotLock())
                    {
                        overlapItem = inventoryItemSlot[posX + x, posY + y];
                    }
                    // 二つ以降
                    else
                    {
                        if (overlapItem != inventoryItemSlot[posX + x, posY + y])
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }

    /*
     * 選択したアイテムをスロットから外して返す
     */
    public InventoryItem PickUpItem(int posX, int posY)
    {
        // 何が入っているのか
        InventoryItem toReturn = inventoryItemSlot[posX, posY];

        // 何もない場合
        if (toReturn == null) { return null; }

        // ロック状態
        if (toReturn.GetSlotLock()) { return null; }

        // 専有ブロックを解除
        CleanGridReference(toReturn);
        CleanGridReference_overlapItem(toReturn);
        CleaReference_NectSceneItems(toReturn);
        if (SelectItemFile != null)
        {
            toReturn.GetComponent<RectTransform>().SetParent(SelectItemFile);
        }

        return toReturn;
    }

    /*
     * 専有ブロックを解除
     */
    internal void CleanGridReference(InventoryItem item)
    {
        for (int x = 0; x < item.WIDTH; x++)
        {
            for (int y = 0; y < item.HEIGHT; y++)
            {
                bool listCheck = true;
                foreach (var item1 in item.REMOVEPOSI)
                {
                    listCheck = true;
                    if (item1 == new Vector2Int(x, y))
                    {
                        listCheck = false;
                        break;
                    }
                }
                if (listCheck)
                {
                    occupySize--;
                    inventoryItemSlot[item.onGridPositionX + x, item.onGridPositionY + y] = null;
                }
            }
        }
    }
    private void CleanGridReference_overlapItem(InventoryItem item)
    {
        for (int x = 0; x < item.WIDTH; x++)
        {
            for (int y = 0; y < item.HEIGHT; y++)
            {
                overlapItemSlot[item.onGridPositionX + x, item.onGridPositionY + y].Remove(item);
            }
        }
    }
    private void CleaReference_NectSceneItems(InventoryItem inventoryItem)
    {
        for (int i = 0; i < inventoryItems.Count; i++)
        {
            if (inventoryItems[i] == inventoryItem)
            {
                inventoryItems.RemoveAt(i);
            }
        }
    }

    /*
     * posがgridSizeの範囲外かどうか
     */
    bool PositionCheck(int posX, int posY)
    {
        if (posX < 0 || posY < 0)
        {
            return false;
        }
        else if (posX >= gridSizeWidth || posY >= gridSizeHeight)
        {
            return false;
        }

        return true;
    }

    /*
     * posiにおけるかどうか
     */
    public bool BoundryCheck(int posX, int posY, int width, int height)
    {
        // 最初のブロック
        if (PositionCheck(posX, posY) == false) { return false; }
        
        posX += width - 1;
        posY += height - 1;

        // 最後のブロック
        if (PositionCheck(posX, posY) == false ) { return false; }

        return true;
    }
    public bool BoundryCheck(int posX, int posY, int width, int height, ItemData itemData)
    {
        // 最初のブロック
        if (PositionCheck(posX, posY) == false) { return false; }
        
        int posX_ = width - 1;
        int posY_ = height - 1;

        // 最後のブロック
        if (PositionCheck(posX_, posY_) == false ) { return false; }

        // 実体の場所がtrue　変更_ver14
        foreach (var reposi in itemData.RemovePosition)
        {
            //Debug.Log(reposi);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (reposi.x == x && reposi.y == y)
                    {
                        //Debug.Log("B1 : \n" + posX + " " + x + " , " + posY + " " + y);
                        continue;
                    }
                    if (!GetCanuseGrid(posX + x, posY + y))
                    {
                        //Debug.Log("失敗:\n" + posX + " " + x + " , " + posY + " " + y);
                        return false;
                    }
                }
            }
        }

        return true;
    }
    public bool BoundryCheck_ver16(int posX, int posY, int width, int height, InventoryItem inventoriItem)
    {
        // 最初のブロック
        if (PositionCheck(posX, posY) == false) { return false; }
        
        int posX_ = width - 1;
        int posY_ = height - 1;

        // 最後のブロック
        if (PositionCheck(posX_, posY_) == false ) { return false; }

        // 変更_ver16 一つ一つ確認
        if (BlockPositionCheck(posX, posY, inventoriItem) == false) { return false; }

        // 実体の場所がtrue　変更_ver14
        /*foreach (var reposi in inventoriItem.itemData.RemovePosition)
        {
            //Debug.Log(reposi);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (reposi.x == x && reposi.y == y)
                    {
                        //Debug.Log("B1 : \n" + posX + " " + x + " , " + posY + " " + y);
                        continue;
                    }
                    if (!GetCanuseGrid(posX + x, posY + y))
                    {
                        //Debug.Log("失敗:\n" + posX + " " + x + " , " + posY + " " + y);
                        Debug.Log("A_04");
                        Debug.Log("式\nposX + x:" + posX + " + " + x + "\ny:" + posY + " + " + y);
                        return false;
                    }
                }
            }
        }*/

        return true;
    }

    private bool BlockPositionCheck(int posX, int posY, InventoryItem item)
    {
        List<Vector2Int> reMove = new(item.REMOVEPOSI);
        for (int x = 0; x < item.WIDTH; x++)
        {
            for (int y = 0; y < item.HEIGHT; y++)
            {
                // REMOVEPOSIだったら
                bool check = true;
                foreach (var Moveposi in reMove)
                {
                    if (Moveposi == new Vector2Int(x, y))
                    {
                        check = false;
                        break;
                    }
                }
                if (!check) continue;


                // 使用不可の場合
                if (!GetCanuseGrid(posX + x, posY + y))
                {
                    return false;
                }
            }
        }

        return true;
    }

    // 場所が開いているか
    public bool CheckAvailableSpace(int posX, int posY, int width, int height)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (inventoryItemSlot[posX + x, posY + y] != null)
                {
                    return false;
                }
            }
        }

        return true;
    }
    // REMOVEPOSI以外がcanUseGrid上か 
    public bool CheckCanuseGrid(int posX, int posY, int width, int height, List<Vector2Int> REMOVEPOSI)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                bool checkReposi = false;
                foreach (var reposi in REMOVEPOSI)
                {
                    if (reposi.x == x && reposi.y == y) { checkReposi = true; break; }
                }
                if (checkReposi) continue;

                // 範囲外 範囲内false
                if (!GetCanuseGrid(posX + x, posY + y))
                {
                    return false;
                }
            }
        }

        return true;
    }

    public Vector2Int? FindSpaceForObject(InventoryItem itemToInsert)
    {
        int widh = gridSizeWidth - itemToInsert.WIDTH + 1;
        int height = gridSizeHeight - itemToInsert.HEIGHT + 1;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < widh; x++)
            {
                if (CheckAvailableSpace(x, y, itemToInsert.WIDTH, itemToInsert.HEIGHT) == true)
                {
                    if (CheckCanuseGrid(x, y, itemToInsert.WIDTH, itemToInsert.HEIGHT, itemToInsert.REMOVEPOSI) == true)
                    {
                        return new Vector2Int(x, y);
                    }
                }
            }
        }

        return null;
    }
    public Vector2Int? FindRandomSpaceForObject(InventoryItem itemToInsert)
    {
        int widh = gridSizeWidth - itemToInsert.WIDTH + 1;
        int height = gridSizeHeight - itemToInsert.HEIGHT + 1;

        int omomi1 = widh * height;
        bool[,] omomi2 = new bool[widh, height];
        while (0 < omomi1)
        {
            int x = UnityEngine.Random.Range(0, widh);
            int y = UnityEngine.Random.Range(0, height);
            x += y * height;
            while (omomi2[x % widh, (x / widh) % height]) x++;
            y = (x / widh) % height;
            x = x % widh;
            if (CheckAvailableSpace(x, y, itemToInsert.WIDTH, itemToInsert.HEIGHT) == true)
                if (CheckCanuseGrid(x, y, itemToInsert.WIDTH, itemToInsert.HEIGHT, itemToInsert.REMOVEPOSI) == true)
                    return new Vector2Int(x, y);
            omomi2[x, y] = true;
            omomi1--;
        }

        return null;
    }


    // ランダムで消す
    public bool RandomDelete_canuseGrid()
    {
        if (gridSizeWidth * gridSizeHeight - occupySize <= 0) return false;

        int omomi1 = gridSizeWidth * gridSizeHeight;
        bool[,] omomi2 = new bool[gridSizeWidth, gridSizeHeight];
        while (0 < omomi1)
        {
            int x = UnityEngine.Random.Range(0, gridSizeWidth);
            int y = UnityEngine.Random.Range(0, gridSizeHeight);
            x += y * gridSizeHeight;
            while (omomi2[x % gridSizeWidth, (x / gridSizeWidth) % gridSizeHeight]) x++;
            y = (x / gridSizeWidth) % gridSizeHeight;
            x = x % gridSizeWidth;
            if (canuseGrid[x, y])
            {
                if (!inventoryItemSlot[x, y])
                {
                    // アイテムがあったらどうするのか
                }

                canuseGrid[x, y] = false;
                Debug.Log("true");
                return true;
            }
            omomi2[x, y] = true;
            omomi1--;
        }
        Debug.Log("false");
        return false;
    }

    // Set true or false
    public void SetcanuseGrid(int x, int y, bool n)
    {
        canuseGrid[x, y] = n;
    }

    private InventoryItem RandomInventoryItem()
    {
        if (inventoryItems.Count == 0 ||
            inventoryItems.Count == inventoryController.GetHPItms().Count)
            return null;

        InventoryItem inventoryItem;
        while (true)
        {
            inventoryItem = inventoryItems[UnityEngine.Random.Range(0, inventoryItems.Count)];
            if (inventoryItem.itemData.number != 0) break;
        }
        return inventoryItem;
    }
    // 着火
    public void SetTrueRandomFire()
    {
        //効果音再生
        audioSource.PlayOneShot(FireSE);

        InventoryItem inventoryItem = RandomInventoryItem();
        if (!inventoryItem) return;
        if (inventoryItem.GetFire() || inventoryItem.GetSlotLock()) return;

        // 判定
        inventoryItem.SetFire(true);

        // エフェクト作成
        GameObject CreatePrefabEffect = Instantiate(inventoryController.fireEffect);
        // 親子ずけ
        RectTransform itemRec = CreatePrefabEffect.GetComponent<RectTransform>();
        itemRec.SetParent(inventoryItem.transform);
        // 位置修正
        itemRec.position = inventoryItem.GetComponent<RectTransform>().position;
    }
    public void SetTrueRandomLock()
    {
        //効果音再生
        audioSource.PlayOneShot(LockSE);

        Debug.Log("ロック");

        InventoryItem inventoryItem = RandomInventoryItem();
        if (!inventoryItem) return;

        // 判定
        inventoryItem.SetSlotLock(true);

        // エフェクト作成
        GameObject CreatePrefabEffect = Instantiate(inventoryController.lockEffect);
        // 親子ずけ
        RectTransform itemRec = CreatePrefabEffect.GetComponent<RectTransform>();
        itemRec.SetParent(inventoryItem.transform);
        // 位置修正
        itemRec.position = inventoryItem.GetComponent<RectTransform>().position;

       
    }

    //Test
    public int GetInventoryItemSlot()
    {
        int count = 0;

        for (int y = 0; y < gridSizeHeight; y++)
        {
            for (int x = 0; x < gridSizeWidth; x++)
            {
                if (inventoryItemSlot[x, y] != null)
                {
                    count++;
                }
            }
        }

        return count;
    }
    public InventoryItem GetinventoryItemSlot(int x, int y)
    {
        if (gridSizeWidth <= x || x < 0 || gridSizeHeight <= y || y < 0) return null;
        return inventoryItemSlot[x, y];
    }
    public int GetInventoryCanUseGrid()
    {
        int countT = 0, countF = 0;
        for (int x = 0; x < gridSizeWidth; x++)
        {
            for (int y = 0; y < gridSizeHeight; y++)
            {
                if (canuseGrid[x, y] == true) countT++;
                else countF++;
            }
        }
        Debug.Log("true:" + countT + "  false:" + countF);
        return countT;
    }
    // すべて埋まってるか
    public bool CheckAllUseSlot()
    {
        if (GetInventoryCanUseGrid() == occupySize) return true;
        return false;
    }
    public bool GetInventoryCanUseGrid(int x, int y)
    {
        return canuseGrid[x, y];
    }
}
