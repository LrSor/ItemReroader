//=============================================================================
//
//  敵攻撃処理コンポーネント [EnemyAttackCallBack.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　7月7日
//														 更新日　7月17日
//=============================================================================
using System;
using UnityEngine;


/// <summary>
/// 敵攻撃処理コンポーネント
/// </summary>
public class EnemyAttackCallBack : MonoBehaviour
{
    //攻撃時の処理
    private Action _onAttack = null;
    

    //攻撃終了時の処理
    private Action _onAttackEnd = null;


    /// <summary>
    /// 敵攻撃終了時処理
    /// </summary>
    public void OnAtttack()
    {
        if( _onAttack != null) _onAttack();
    }   
    

    /// <summary>
    /// 敵攻撃終了時処理
    /// </summary>
    public void OnAtttackEnd()
    {
        if( _onAttackEnd != null) _onAttackEnd();
    }


    /// <summary>
    /// 敵攻撃終了時処理の設定
    /// </summary>
    /// <param name="onAttackEnd">敵攻撃終了時処理</param>
    public void SetOnAttackEnd(Action onAttackEnd)
    {
        _onAttackEnd = onAttackEnd;
    }
    
    
    /// <summary>
    /// 敵攻撃時処理の設定
    /// </summary>
    /// <param name="onAttack">敵攻撃時処理</param>
    public void SetOnAttack(Action onAttack)
    {
        _onAttack = onAttack;
    }
}
