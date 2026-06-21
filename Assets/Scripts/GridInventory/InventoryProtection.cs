using System.Collections.Generic;
using UnityEngine;


public class InventoryProtection : MonoBehaviour
{
    /* ==============
           Prefab
      ============== */
    [SerializeField] GameObject prItem;

    /* ===========================
           InventoryController
      =========================== */
    [SerializeField] List<ItemData> RandomItemList_Ipreset;
    List<ItemData> RandomItemList_I;

    /* ================
           ItemGrid
      ================= */
    private bool[,] canuseGrid;
    private List<InventoryItem> inventoryItems;
    private ItemData selectedItemData;
    /*private InventoryItem[,] inventoryItemSlot;
    private List<InventoryItem>[,] overlapItemSlot;
    private int occupySize;*/
    private List<int> rotatesize;

    // バフ
    bool Itemidou;

    // 一応
    private bool awake = false;

    void Awake()
    {
        if (!awake)
        {
            ResetInventory();
            awake = true;

            Itemidou = false;
        }
    }

    // 初期化
    public void ResetInventory()
    {
        //Debug.Log("リセット");
        int width = 5, height = 5;

        // ランダムに出すアイテム 順次追加する(今は未使用)
        RandomItemList_I = new List<ItemData>(RandomItemList_Ipreset);
        // ItemGrid(mainInventory)初期化
        canuseGrid = new bool[width, height];
        inventoryItems = new();
       /* inventoryItemSlot = new InventoryItem[width, height];
        overlapItemSlot = new List<InventoryItem>[width, height];
        occupySize = 0;*/
        rotatesize = new List<int>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                canuseGrid[x, y] = true;
            }
        }
        canuseGrid[0, 0] =
        canuseGrid[width - 1, 0] =
        canuseGrid[0, height - 1] =
        canuseGrid[width - 1, height - 1] = false;
    }
    public void Resetrotatesize()
    {
        rotatesize = new List<int>();
    }


    /* ==================================================
           inventoryItemSlotにあるアイテムを作成する
      ================================================== */
    public GameObject CreateSlotItem(int num)
    {
        GameObject prCreateItem = Instantiate(prItem);
        InventoryItem prInventoryItem = prCreateItem.GetComponent<InventoryItem>();
        InventoryItem Item = inventoryItems[num];
        //inventoryItems.RemoveAt(num);

        prInventoryItem.itemData = Item.itemData;
        prInventoryItem.onGridPositionX = Item.onGridPositionX;
        prInventoryItem.onGridPositionY = Item.onGridPositionY;
        prInventoryItem.SetCanUse(Item.GetCanUse());
        prInventoryItem.Set(prInventoryItem.itemData);
        switch (rotatesize[num])
        {
            case 0:
                break;
            case 3:
                prInventoryItem.Rotate();
                break;
            case 2:
                prInventoryItem.Rotate();
                prInventoryItem.Rotate();
                break;
            case 1:
                prInventoryItem.Rotate();
                prInventoryItem.Rotate();
                prInventoryItem.Rotate();
                break;
            default:
                break;
        }
        //rotatesize.RemoveAt(num);
        foreach (var RePosi in prInventoryItem.REMOVEPOSI)
        {
            if (rotatesize[num] == 0) continue;
        }

        return prCreateItem;
    }

    /* ==================
           ゲッター
      ================== */
    public List<ItemData> GetRandomItemList_I()
    {
        return RandomItemList_I;
    }
    public bool[,] GetcanuseGrid()
    {
        return canuseGrid;
    }
    public List<InventoryItem> GetinventoryItems()
    {
        return inventoryItems;
    }
    public ItemData GetselectedItemData()
    {
        return selectedItemData;
    }
    /*public InventoryItem[,] GetinventoryItemSlot()
    {
        return inventoryItemSlot;
    }
    public List<InventoryItem>[,] GetoverlapItemSlot()
    {
        return overlapItemSlot;
    }
    public int GetoccupySize()
    {
        return occupySize;
    }*/
    public List<int> Getrotatesize()
    {
        return rotatesize;
    }

    /* ==================
           セッター
      ================== */
    public void SetRandomItemList_I(ItemData Idata)
    {
        RandomItemList_I.Add(Idata);
    }
    public void SetcanuseGrid(bool[,] set)
    {
        canuseGrid = set;
    }
    public void SetinventoryItems(List<InventoryItem> set)
    {
        //変更　上杉 07/04
        inventoryItems = new (set);
    }
    public void SetselectedItemData(ItemData set)
    {
        selectedItemData = set;
    }
    /*public void SetinventoryItemSlot(InventoryItem[,] set)
    {
        inventoryItemSlot = set;
    }
    public void SetoverlapItemSlot(List<InventoryItem>[,] set)
    {
        overlapItemSlot = set;
    }
    public void SetoccupySize(int set)
    {
        //Debug.Log("Set");
        occupySize = set;
        //Debug.Log(occupySize);
    }*/
    public void Setrotatesize(List<int> set)
    {
        rotatesize = set;
    }
    public void Setrotatesize(int set)
    {
        rotatesize.Add(set);
    }

    public void ClearInventoryItem()
    {
        //変更　上杉 07/04
        inventoryItems.RemoveAll((x)=> x.itemData.number != 0);
    }

    public void AddInventoryItem(InventoryItem inventoryItem)
    {
        inventoryItems.Add(inventoryItem);
        rotatesize.Add((int)inventoryItem.transform.eulerAngles.z / 90);
    }
}