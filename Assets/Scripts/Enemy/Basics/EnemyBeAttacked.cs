//=============================================================================
//
//  敵が攻撃を受けた時の処理コンポーネント [EnemyBeAttacked.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月21日
//														 更新日　6月21日
//=============================================================================
using System;
using UnityEngine;


/// <summary>
/// 敵が攻撃を受けた時の処理コンポーネント
/// </summary>
public class EnemyBeAttacked : MonoBehaviour
{
    //攻撃を受けた時のリアクション
    private Action<ItemParameter> _reaction = null;


    /// <summary>
    /// ItemParameterを配達可能か
    /// </summary>
    public bool IsHit { get => _isHit; }
    private bool _isHit = false;


    /// <summary>
    /// 攻撃を受けた時の処理
    /// </summary>
    /// <param name="itemParameter">アイテムのパラメーター</param>
    public void BeAttacked(ItemParameter itemParameter)
    {
        //攻撃を受けた時のリアクションがあればリアクションをする
        if (_reaction != null) 
        {
            //リアクションを開始
            _reaction(itemParameter);
        }
    }


    /// <summary>
    /// リアクションをセットする
    /// </summary>
    /// <param name="reaction">リアクション</param>
    public void SetReaction(Action<ItemParameter> reaction)
    {
        if (_reaction == null)
            _reaction = reaction;
        else
            _reaction += reaction;
    }


    /// <summary>
    /// リアクションを削除する
    /// </summary>
    /// <param name="reaction">削除するリアクション</param>
    public void RemoveReaction(Action<ItemParameter> reaction)
    {
        _reaction -= reaction;
    }
}
