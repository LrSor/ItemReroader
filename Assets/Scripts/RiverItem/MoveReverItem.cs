using UnityEngine;
using UnityEngine.EventSystems;

public class MoveReverItem : MonoBehaviour, IPointerClickHandler
{
    RespawnRiverItem respawnRiverItem;

    public int speed;
    RectTransform rectTransform;
    UnityEngine.UI.Image image;
    ItemData item;
    InventoryController inventoryController;

    float timer;

    private void Init()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<UnityEngine.UI.Image>();
        inventoryController = GameObject.FindWithTag("MainCamera").GetComponent<InventoryController>();

        timer = 0;
    }

    void Update()
    {
        rectTransform.localPosition += new Vector3Int(-speed, 0, 0);

        if (1 < timer / 10) Destroy(gameObject);
        timer += Time.deltaTime;
    }

    public void OnPointerClick(PointerEventData pointerData)
    {
        if (inventoryController.GetSelectedItem()) return;
        inventoryController.SetSelectedItem(item);
        respawnRiverItem.SoundPickUp();
        Destroy(gameObject);
    }

    public void SetImage(ItemData itemData)
    {
        item = itemData;
        Init();
        image.sprite = itemData.itemIcon;
        Vector2 size = new();
        size.x = (itemData.width * ItemGrid.tileSizeWidth) * 0.3f;
        size.y = (itemData.height * ItemGrid.tileSizeHeight) * 0.3f;
        rectTransform.sizeDelta = size;
    }
    public void SetRespawnRiverItem(RespawnRiverItem oya)
    {
        respawnRiverItem = oya;
    }
}
