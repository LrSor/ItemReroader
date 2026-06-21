using UnityEngine;
using UnityEngine.EventSystems;

public class ClickOrder : MonoBehaviour, IPointerClickHandler
{
    private bool check = false;
    [HideInInspector] public bool undo = false;

    [SerializeField] InventoryController inventoryController;

    public void OnPointerClick(PointerEventData pointerData)
    {
        if (check)
        {
            Destroy(inventoryController.GetSelectedItem().gameObject);
            inventoryController.SetSelectedItem(null);
            check = false;
            undo = true;
        }
        else
        {
            check = true;
            undo = false;
        }
    }

    public bool GetCheck()
    {
        return check;
    }

    public bool GetUndo()
    {
        return undo;
    }

    public void SetCheck(bool n)
    {
        check = n;
    }

}
