//=============================================================================
//
//  アイテムのパラメーターをリセットするコンポーネント [ResetItemParameter.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月27日
//														 更新日　6月27日
//=============================================================================
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// アイテムのパラメーターをリセットする
/// </summary>
public class ResetItemParameter : MonoBehaviour
{
    //リセットするアイテム
    [SerializeField] List<ItemParameter> _itemParameters;


    /// <summary>
    /// /起動時処理
    /// </summary>
    private void Awake()
    {
        //全てのアイテムをリセットする
        foreach (var itemParameter in _itemParameters)
        {
            //パラメーターリセット
            itemParameter.ResetValue();
        }


        //ゲームオブジェクトを破壊する
        Destroy(gameObject);
    }
}
