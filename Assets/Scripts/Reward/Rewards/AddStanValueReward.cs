//=============================================================================
//
//  ノックバックの係数を加算する報酬クラス [AddKnockBackForceReward.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月16日
//														 更新日　6月16日
//=============================================================================
using UnityEngine;


/// <summary>
/// スタン値を加算する報酬
/// </summary>
[CreateAssetMenu(fileName = "AddStanValueReward", menuName = "Scriptable Objects/Rewards/AddStanValueReward")]
public class AddStanValueReward : ItemBuffRewardBase
{
    //スタン値の係数に加算する値
    [SerializeField, Range(0.0f, 0.5f)] private float _value;


    /// <summary>
    /// 効果の内容
    /// </summary>
    /// <param name="itemParameter">効果を与えるアイテムのパラメータ</param>
    public override void Effect(ItemParameter itemParameter)
    {
        itemParameter.AddStanValueCoefficient(_value);
    }


    /// <summary>
    /// 効果のテキスト
    /// </summary>
    public override string EffectExplanation { get => "スタン値加算"; }
}