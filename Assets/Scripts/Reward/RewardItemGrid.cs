using System.Collections.Generic;
using System.Linq;
using UnityEngine;
/* =======================================
   インベントリに適用
 ======================================= */


public class RewardItemGrid : MonoBehaviour
{
    //[Header("1ブロックの大きさ")]
    public const float tileSizeWidth = 100;
    public const float tileSizeHeight = 100;

    [Header("全体のブロック数")]

    public Vector2 GridRect { get => new Vector2(gridSizeWidth, gridSizeHeight); }
    [SerializeField] int gridSizeWidth = 1;
    [SerializeField] int gridSizeHeight = 1;

    bool[,] canuseGrid;
    [SerializeField] GameObject Tile;
    [SerializeField] GameObject TileFile;

    // このインベントリのスロット
    InventoryItem[,] inventoryItemSlot;
    List<InventoryItem>[,] overlapItemSlot;

    // このインベントリのrect
    RectTransform rectTransform;

    // 埋まっている大きさ
    public int occupySize;

    public List<InventoryItem> InventoryItems { get => inventoryItems; }
    private List<InventoryItem> inventoryItems;


    private void Awake()
    {
        InventoryProtection Protection = FindAnyObjectByType<InventoryProtection>();
        
        if(!Protection)
        {
            enabled = false;
            return;
        }
        
        canuseGrid = Protection.GetcanuseGrid();

        rectTransform = GetComponent<RectTransform>();
        inventoryItemSlot = new InventoryItem[gridSizeWidth, gridSizeHeight];
        overlapItemSlot = new List<InventoryItem>[gridSizeWidth, gridSizeHeight];
        rectTransform.sizeDelta = new(gridSizeWidth * tileSizeWidth, gridSizeHeight * tileSizeHeight);

        inventoryItems = new();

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


        for (int i = 0; i < Protection.GetinventoryItems().Count; i++)
        {
            GameObject newItem = Protection.CreateSlotItem(i);

            InventoryItem inventoryItem = newItem.GetComponent<InventoryItem>();

            PlaceItem(inventoryItem, inventoryItem.onGridPositionX, inventoryItem.onGridPositionY);

            inventoryItems.Add(inventoryItem);
        }
    }

    internal InventoryItem GetItem(int x, int y)
    {
        return inventoryItemSlot[x, y];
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

        //inventoryItems.Add(inventoryItem);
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
                    // 一つ
                    if (overlapItem == null)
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

        return toReturn;
    }

    /*
     * 専有ブロックを解除
     */
    private void CleanGridReference(InventoryItem item)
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

                if (canuseGrid[posX + x, posY + y] == false)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public Vector2Int? FindRandomSpaceForObject(InventoryItem itemToInsert)
    {
        int widh = gridSizeWidth - itemToInsert.WIDTH + 1;
        int height = gridSizeHeight - itemToInsert.HEIGHT + 1;

        int[] Widh = new int[widh];
        int[] Height = new int[height];
        for (int i = 0; i < Widh.Count(); i++)
        {
            Widh[i] = -1;
        }
        for (int i = 0; i < Height.Count(); i++)
        {
            Height[i] = -1;
        }

        int x_, y_;

        for (int y = 0; y < height; y++)
        {
            // 重複無いか
            y_ = CheckRandom(height, Height);
            Height[y] = y_;

            for (int x = 0; x < widh; x++)
            {
                // 重複無いか
                x_ = CheckRandom(widh, Widh);
                Widh[x] = x_;

                if (CheckAvailableSpace(x_, y_, itemToInsert.WIDTH, itemToInsert.HEIGHT) == true)
                {
                    if (CheckCanuseGrid(x_, y_, itemToInsert.WIDTH, itemToInsert.HEIGHT, itemToInsert.REMOVEPOSI) == true)
                    {
                        return new Vector2Int(x_, y_);
                    }
                }
            }
        }

        return null;
    }

    private static int CheckRandom(int height, int[] Height)
    {
        int y_;
        while (true)
        {
            y_ = UnityEngine.Random.Range(0, height);

            bool checkY = false;
            foreach (var H in Height)
            {
                if (H == y_)
                {
                    checkY = true;
                    break;
                }
            }
            if (!checkY)
            {
                return y_;
            }
        }
    }
}
