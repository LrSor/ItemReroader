//=============================================================================
//
//  アイテムの重さを軽くする報酬クラス [ReduceWeightReward.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月19日
//														 更新日　6月19日
//=============================================================================
using UnityEngine;


/// <summary>
/// アイテムの重さを軽くする報酬
/// </summary>
[CreateAssetMenu(fileName = "AddStanValueReward", menuName = "Scriptable Objects/Rewards/ReduceWeightReward")]
public class ReduceWeighReward : ItemBuffRewardBase
{
    /// <summary>
    /// 効果の内容
    /// </summary>
    /// <param name="itemParameter"></param>
    public override void Effect(ItemParameter itemParameter)
    {
        //アイテムの重さを軽くする
        itemParameter.AddReduceWeight();


        //バフを無効化する
        if(itemParameter.Weight <= 0) _enabled = false;
    }


    /// <summary>
    /// 効果の説明テキスト
    /// </summary>
    public override string EffectExplanation { get =>"アイテムの重さを軽くする"; }
}
