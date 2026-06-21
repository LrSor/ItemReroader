//=============================================================================
//
// スローダウンの効果 [SlowDownEffect.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月25日
//														 更新日　6月09日
//=============================================================================
using UnityEngine;


/// <summary>
/// スローダウンの効果
/// </summary>
public class SlowDownEffect : ItemEffect
{
    //スローダウンの倍率
    [Header("スローダウンの倍率"), SerializeField, Range(0.0f, 1.0f)] private float _slowDownMagnification = 1.0f;

    
    //スローダウンの時間
    [Header("スローダウンの時間"), SerializeField, Min(0.0f)] private float _slowDownTime = 1.0f;


    //スローダウンの倍率のオフセット
    private float _magnificationOffset = 0.0f;


    //スローダウンの時間のオフセット
    private float _timeOffset = 0.0f;


    /// <summary>
    /// スローダウンの効果をtargetに与える
    /// </summary>
    /// <param name="target"></param>
    public override void AffectTarget(GameObject target)
    {
        //targetからEnemySlowDownコンポーネントを取得する
        EnemySlowDown slowDown = target.GetComponent<EnemySlowDown>();


        //取得できなかったら終了
        if (!slowDown) return;


        //スローダウンの効果を与える
        slowDown.SetSlowDown(_slowDownMagnification - _magnificationOffset, _slowDownTime + _timeOffset);
    }


    /// <summary>
    /// 効果のオフセットのリセット 
    /// </summary>
    public override void Reset()
    {
        _magnificationOffset = 0.0f;
        _timeOffset = 0.0f;
    }


    /// <summary>
    /// スローダウンの倍率を増やす
    /// </summary>
    /// <param name="addMagnification"></param>
    public void AddMagnificationOffset(float addMagnification)
    {
        _magnificationOffset += addMagnification;
    }


    /// <summary>
    /// スローダウンの時間を増やす
    /// </summary>
    /// <param name="addTime"></param>
    public void  AddTimeOffset(float addTime)
    {
        _timeOffset += addTime;
    }
}
