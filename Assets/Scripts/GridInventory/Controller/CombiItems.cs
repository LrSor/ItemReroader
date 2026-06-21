using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CombiItems : MonoBehaviour
{
    private List<ItemData[]> itemData_M_List = new();
    private List<Vector2Int[] > vector2Int_M_List = new();

    /*
     * itemData_IのあるM一覧を返す
     */
    public void SetItoM(ItemData itemData_I)
    {
        itemData_M_List.Clear();
        vector2Int_M_List.Clear();

        int count = 0;
        foreach (ItemData[] M_dataList in M_DataList)
        {
            for (int i = 1; i < M_dataList.Length; i++)
            {
                if (M_dataList[i] == itemData_I)
                {
                    bool flag = true;
                    foreach (ItemData[] item in itemData_M_List)
                    {
                        if (item == M_dataList)
                        {
                            flag = false;
                            break;
                        }
                    }
                    if (flag)
                    {
                        itemData_M_List.Add(M_dataList);
                        vector2Int_M_List.Add(Ito_DataList[count]);
                        break;
                    }
                }
            }
            count++;
        }
    }
    public List<ItemData[]> GetitemData_M_List()
    {
        return itemData_M_List;
    }
    public List<Vector2Int[] > Getvector2Int_M_List()
    {
        return vector2Int_M_List;
    }


    [HideInInspector] public List<ItemData[]> M_DataList = new();  // 進化先の配列の配列
    [HideInInspector] public List<Vector2Int[]> Ito_DataList = new();  // 進化先の配列の配列

    [Header("ItemELements")]
    [SerializeField] List<ItemElement> itemElements;

    public void Init()
    {
        foreach (var element in itemElements)
        {
            M_DataList.Add(element.GetObject());
            Ito_DataList.Add(element.GetPosition());
        }
    }
    public List<ItemData[]> GetM_DataList()
    {
        return M_DataList;
    }
    public List<Vector2Int[] > GetIto_DataList()
    {
        return Ito_DataList;
    }

    /*
     * itemData_M_Listの何番にMitemDataが入っているのか
     */
    internal int GetMnumber(ItemData MitemData)
    {
        for (int i = 0; i < itemData_M_List.Count; i++)
        {
            if (itemData_M_List[i][0] == MitemData)
            {
                return i;
            }
        }
        return -1;
    }

    /*
     * 
     */

}
