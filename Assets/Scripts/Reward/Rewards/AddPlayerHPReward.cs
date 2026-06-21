//=============================================================================
//
//  プレイヤーの体力を追加する報酬クラス [AddPlayerHPReward.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月19日
//														 更新日　6月19日
//=============================================================================
using UnityEngine;


/// <summary>
/// プレイヤーの体力を追加する報酬
/// </summary>
[CreateAssetMenu(fileName = "AddStanPlayerHPReward", menuName = "Scriptable Objects/Rewards/AddPlayerHPReward")]
public class AddPlayerHPReward : PlayerBuffRewardBase
{
    /// <summary>
    /// 効果の内容
    /// </summary>
    /// <param name="itemParameter">効果を与える対象(Itemの場合)</param>
    public override void Effect(ItemParameter itemParameter)
    {
        PlayerScript.AddHp();
        FindAnyObjectByType<RewardInventoryController>()?.AddHP();
    }


    /// <summary>
    /// 効果の説明
    /// </summary>
    public override string EffectExplanation { get => "プレイヤーの体力を1追加する"; }
}
