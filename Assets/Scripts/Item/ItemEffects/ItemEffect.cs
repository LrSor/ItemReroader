//=============================================================================
//
//  アイテムの効果基底クラス [ItemEffect.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月25日
//														 更新日　6月13日
//=============================================================================
using System;
using UnityEngine;


/// <summary>
/// アイテムの効果基底クラス
/// </summary>
[Serializable]
public abstract class ItemEffect
{
    /// <summary>
    /// アイテムの効果内容
    /// 引数は効果を与える対象(基本は敵)
    /// </summary>
    /// <param name="target"> 対象 </param>
    virtual public void AffectTarget(GameObject target) { }


    /// <summary>
    /// アイテムの効果のリセット
    /// </summary>
    virtual public void Reset() { }
}