//=============================================================================
//
//  鞄の重さを無視するかどうかのコンポーネント [EnemyIgnoreBagWeight.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月23日
//														 更新日　5月23日
//=============================================================================
using UnityEngine;


/// <summary>
/// 鞄の重さを無視するかどうかのコンポーネント
/// </summary>
public class IgnoreBagWeight : MonoBehaviour
{
    /// <summary>
    /// 鞄の重さを無視する残り時間
    /// </summary>
    public float RemainingTime { get => _remainingTime; }
    private float _remainingTime = 0.0f;


    /// <summary>
    /// 鞄の重さを無視しているかどうか
    /// </summary>
    public bool IsIgnoring { get => _remainingTime > 0.0f; }


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //コンポーネントを無効化しておく
        enabled = false;
    }

    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        //残り時間を経過時間分減算する
        _remainingTime -= Time.deltaTime;


        //残り時間がなくなったら
        if(_remainingTime <= 0.0f)
        {
            _remainingTime = 0.0f;
            enabled = false;
        }


        //アイテムの効果のテキストをログに送る
        //ItemEffectLogsがnullだったら何もせず終了
        ItemEffectLogs.Instance?.AddEffefctText("鞄の重さ無視 残り<color=red>" + _remainingTime.ToString("F1") + "</color>秒\n");
    }


    /// <summary>
    /// 鞄の重さを無視する時間を設定して開始する
    /// </summary>
    /// <param name="time"></param>
    public void SetIgnoreTime(float time)
    {
        //残り時間を設定する
        _remainingTime = time;


        //コンポーネントを有効化する
        enabled = true;
    }
}
