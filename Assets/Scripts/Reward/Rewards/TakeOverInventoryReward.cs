//=============================================================================
//
//  インベントリーの中身を引き継ぐ報酬クラス [TakeOverInventoryReward.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月23日
//														 更新日　6月23日
//=============================================================================
using UnityEngine;


/// <summary>
/// インベントリーの中身を引き継ぐ報酬
/// </summary>
[CreateAssetMenu(fileName = "TakeOverInventoryReward", menuName = "Scriptable Objects/Rewards/TakeOverInventoryReward")]
public class TakeOverInventoryReward : FieldBuffRewardBase
{
    /// <summary>
    /// 効果の内容
    /// </summary>
    /// <param name="itemParameter"></param>
    public override void Effect(ItemParameter itemParameter)
    {
        //インベントリーの中身を引き継ぐ
        FindAnyObjectByType<RewardManager>()?.TakeOverInventory();
    }


    /// <summary>
    /// 効果の説明
    /// </summary>
    public override string EffectExplanation { get => "インベントリーの中身を引き継ぐ"; }
}
