using Unity.VisualScripting;
using UnityEngine;
/* =====================================================================================
   このスクリプトをつけるのはsecenに1つ    骨組み:https://www.youtube.com/watch?v=2ajD1GDbEzA
 ===================================================================================== */


public class RewardInventoryController : MonoBehaviour
{
    //[Header("現在アクセス中のインベントリ")]
    public RewardItemGrid mainItemGrid;
    public GameObject SelectItemFile;

    [SerializeField] private GameObject _itemPrefab;
    [SerializeField] private ItemData _hpItemData;

    InventoryItem selectedItem;     // 現在選択中のアイテム

    RewardInventoryHighlight inventoryHighlight;
    RewardInventoryHighlight selectHighlight;

    private void Start()
    {
        var rewardInventoryHighlight = GetComponents<RewardInventoryHighlight>();
        inventoryHighlight = rewardInventoryHighlight[0];
        selectHighlight = rewardInventoryHighlight[1];


        inventoryHighlight.Init();
        selectHighlight.Init();
    }

    void Update()
    {
        // 持ってる間ハイライトさせる
        HandleHighlight();

        // 左クリック
        if (Input.GetMouseButtonDown(0))
        {
            LeftMouseButtonClick();
        }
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

        if (positionOnGrid.x >= mainItemGrid.GridRect.x || positionOnGrid.y >= mainItemGrid.GridRect.y) return;
        if (positionOnGrid.x < 0 || positionOnGrid.y < 0) return;

        // 持っていないとき
        itemToHighlight = mainItemGrid.GetItem(positionOnGrid.x, positionOnGrid.y);

        if (itemToHighlight != null && itemToHighlight != selectedItem)
        {
            inventoryHighlight.Show(true, itemToHighlight.COMPOSITION);
            //inventoryHighlight.SetSize(itemToHighlight);
            inventoryHighlight.SetPosition(mainItemGrid, itemToHighlight, itemToHighlight.onGridPositionX, itemToHighlight.onGridPositionY);
        }
        else
        {
            inventoryHighlight.Show(false);
        }
        // 持っているとき

        if (selectedItem)
        {
            selectHighlight.Show(mainItemGrid.BoundryCheck_ver16(
                selectedItem.onGridPositionX, selectedItem.onGridPositionY,
                selectedItem.WIDTH, selectedItem.HEIGHT,
                selectedItem),
                selectedItem.COMPOSITION
                );

            selectHighlight.SetPosition(mainItemGrid, selectedItem, selectedItem.onGridPositionX, selectedItem.onGridPositionY);
        }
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

        inventoryItem.onGridPositionX = posOnGrid.Value.x;
        inventoryItem.onGridPositionY = posOnGrid.Value.y;
        
        InventoryProtection Protection = FindAnyObjectByType<InventoryProtection>();
        Protection.AddInventoryItem(inventoryItem);
        return true;
    }

    /*
     * 左クリック
     */
    private void LeftMouseButtonClick()
    {
        Vector2Int tileGridPosition = GetTileGridPosition();

        bool canUseGrid = mainItemGrid.GetCanuseGrid(tileGridPosition.x, tileGridPosition.y);
        if (!canUseGrid) return;

        // アイテムを取り出す
        PickUpItem(tileGridPosition);
    }

    /*
     * 位置調整
     */
    private Vector2Int GetTileGridPosition()
    {
        Vector2 mousePosition = Input.mousePosition;

        return mainItemGrid.GetTileGridPosition(mousePosition);
    }

    /*
     * アイテムを取り出す
     */
    private void PickUpItem(Vector2Int tileGridPosition)
    {
        var newItem = mainItemGrid.PickUpItem(tileGridPosition.x, tileGridPosition.y);

        if (!newItem) return;

        selectHighlight.Show(false);
        inventoryHighlight.Show(false);

        selectedItem = newItem;

        selectHighlight.Show(mainItemGrid.BoundryCheck_ver16
            (
                selectedItem.onGridPositionX, selectedItem.onGridPositionY,
                selectedItem.WIDTH, selectedItem.HEIGHT,
                selectedItem),
                selectedItem.COMPOSITION
            );

        selectHighlight.SetPosition(mainItemGrid, selectedItem, selectedItem.onGridPositionX, selectedItem.onGridPositionY);
    }

    /*
     * HP変動
     */
    public void AddHP()
    {
        // ハート生成
        GameObject gameObject = Instantiate(_itemPrefab);
        gameObject.SetActive(false);

        InventoryItem HPItem = gameObject.GetComponent<InventoryItem>();

        HPItem.Set(_hpItemData);
        HPItem.SetDiff(new Vector2Int(0, 0));

        ScatterInsertItem(HPItem);
    }

    public InventoryItem GetSelectedItem()
    {
        return selectedItem;
    }
}
