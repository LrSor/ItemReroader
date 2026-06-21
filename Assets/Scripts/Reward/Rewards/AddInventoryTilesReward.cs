//=============================================================================
//
//  インベントリーのタイルを増やす報酬クラス [AddInventoryReward.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月26日
//														 更新日　6月26日
//=============================================================================
using UnityEngine;


/// <summary>
/// インベントリーのタイルを増やす報酬
/// </summary>
[CreateAssetMenu(fileName = "AddInventoryTilesReward", menuName = "Scriptable Objects/Rewards/AddInventoryTilesReward")]
public class AddInventoryTilesReward : PlayerBuffRewardBase
{
    /// <summary>
    /// 効果の内容
    /// </summary>
    /// <param name="itemParameter">効果を与えるアイテム</param>
    public override void Effect(ItemParameter itemParameter)
    {
        //TODO:インベントリーのタイルを増やす
    }


    /// <summary>
    /// 効果の説明
    /// </summary>
    public override string EffectExplanation { get => "インベントリーのタイルを増やす"; }
}
