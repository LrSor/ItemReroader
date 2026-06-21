using UnityEngine;
/*===============================
 * 進化情報
 ===============================*/


[CreateAssetMenu(fileName = "newItemElement", menuName = "Scriptable Objects/Item/ItemElement")]
public class ItemElement : ScriptableObject
{
    [Header("進化先  素材01 素材02")]
    [SerializeField] ItemData[] ElementObject = new ItemData[3];
    [Header("素材01から見た素材02のOnGridPosi(右下+ 左上-)")]
    [SerializeField] Vector2Int[] ElementPosition = new Vector2Int[4];

    internal ItemData[] GetObject()
    {
        return ElementObject;
    }

    internal Vector2Int[] GetPosition()
    {
        return ElementPosition;
    }
}
