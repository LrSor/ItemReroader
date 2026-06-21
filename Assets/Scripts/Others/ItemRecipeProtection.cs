using UnityEngine;

public class ItemRecipeProtection : MonoBehaviour
{
    //アイテム追加フラグ
    private static bool AddItemFlagL = false;
    private static bool AddItemFlagZ = false;

    [SerializeField] private ItemData _lItemData;
    [SerializeField] private ItemData _zItemData;

    public static ItemRecipeProtection instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
       
    }

    public void AddItem(ItemData item)
    {
        if (item == _lItemData)
        {
            AddItemFlagL |= true;
        }
        else if (item == _zItemData)
        {
            AddItemFlagZ |= true;
        }
    }


    public void SetAddItemFlagL()
    {
        AddItemFlagL |= true;
    }

    public void SetAddItemFlagZ()
    {
        AddItemFlagZ |= true;
    }

    public bool GetAddItemFlagL()
    {
        return AddItemFlagL;
    }
    public bool GetAddItemFlagZ()
    {
        return AddItemFlagZ; 
    }
}
