using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
/*===============================
 * アイテムのデータ作成可能に
 ===============================*/


[CreateAssetMenu(fileName = "newItemData", menuName = "Scriptable Objects/Item/ItemData")]
public class ItemData : ScriptableObject
{
    [Header("大きさ")]
    public int width = 1;
    public int height = 1;

    // OnGrid基準     左上(0 ,0) 右下(1~ ,1~)
    [Header("抜く場所")]
    public List<Vector2Int> RemovePosition = new();

    [Header("画像")]
    public Sprite itemIcon;

    [Header("投げれるか")]
    public bool throwItem;

    [Header("番号")]
    public int number;

    public ItemParameter ItemParameter { get => _itemParameter; }
    [Header("アイテムのパラメーター"), SerializeField] private ItemParameter _itemParameter;
}
