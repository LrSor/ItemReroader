//=============================================================================
//
//  鞄の重さを無視する効果 [IgnoreBagWeightEffect.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月25日
//														 更新日　6月09日
//=============================================================================
using UnityEngine;


/// <summary>
/// 鞄の重さを無視する効果
/// </summary>
public class IgnoreBagWeightEffect : ItemEffect
{
    //無視する時間
    [Header("無視する時間"), SerializeField] private float _ignoreTime = 1.0f;


    //無視する時間のオフセット
    private float _timeOffset = 0.0f;


    /// <summary>
    /// アイテムの効果
    /// </summary>
    /// <param name="target"></param>
    public override void AffectTarget(GameObject target)
    {
        //プレイヤーからIgnoreBagWeightを取得する
        IgnoreBagWeight ignoreBagWeight = GameObject.Find("Player")?.GetComponent<IgnoreBagWeight>();


        //鞄の重さを無視する時間を設定する
        ignoreBagWeight?.SetIgnoreTime(_ignoreTime + _timeOffset);
    }


    /// <summary>
    /// 無視する時間のオフセットのリセット
    /// </summary>
    public override void Reset()
    {
        _timeOffset = 0.0f;
    }


    /// <summary>
    /// 無視する時間のオフセットを追加
    /// </summary>
    /// <param name="addTime"></param>
    public void AddTimeOffset(float addTime)
    {
        _timeOffset += addTime;
    }
}
