//=============================================================================
//
//  アイテムデータの一覧 [ItemDataList.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月13日
//														 更新日　6月13日
//=============================================================================
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// アイテムデータの一覧
/// </summary>
[CreateAssetMenu(fileName = "ItemDataList", menuName = "Scriptable Objects/ItemDataList")]
public class ItemDataList : ScriptableObject
{
    /// <summary>
    /// アイテムデータの一覧
    /// </summary>
    public List<ItemData> ItemData { get => _itemDataList; }
    [SerializeField] private List<ItemData> _itemDataList;
}