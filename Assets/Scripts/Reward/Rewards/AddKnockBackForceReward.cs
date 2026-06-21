//=============================================================================
//
//  ノックバックの係数を加算する報酬クラス [AddKnockBackForceReward.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月16日
//														 更新日　6月16日
//=============================================================================
using System;
using UnityEngine;


/// <summary>
/// ノックバックの係数を加算する報酬
/// </summary>
[CreateAssetMenu(fileName = "AddKnockBackForceReward", menuName = "Scriptable Objects/Rewards/AddKnockBackForceReward")]
public class AddKnockBackForceReward : ItemBuffRewardBase
{
    //係数に加算する値
    [SerializeField, Range(0.0f, 0.5f)] private float _value;


    /// <summary>
    /// ノックバックの係数を加算する
    /// </summary>
    /// <param name="itemParameter">対象のItemParameter</param>
    public override void Effect(ItemParameter itemParameter)
    {
        itemParameter.AddKnockBackCoefficient(_value);
    }


    /// <summary>
    /// 効果のテキスト
    /// </summary>
    public override string EffectExplanation { get => "ノックバック加算"; }
}