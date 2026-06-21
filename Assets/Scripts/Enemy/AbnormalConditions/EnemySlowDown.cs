//=============================================================================
//
//  敵スローダウンコンポーネント [EnemySlowDown.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月23日
//														 更新日　5月23日
//=============================================================================
using UnityEngine;


/// <summary>
/// 敵スローダウンコンポーネント
/// </summary>
public class EnemySlowDown : MonoBehaviour
{
    /// <summary>
    /// スピードにかける倍率
    /// 範囲は0.0f～1.0f
    /// </summary>
    public float SlowDownMagnification { get => _slowDownMagnification; }
    private float _slowDownMagnification = 1.0f;


    /// <summary>
    /// スローダウンの残り時間
    /// </summary>
    public float SlowDownTime { get => _remainingTime; }
    private float _remainingTime = 0.0f;


    /// <summary>
    /// スローダウンの状態かどうか
    /// </summary>
    public bool IsSlowingDown { get => _remainingTime <= 0.0f; }


    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        //スローダウンの残り時間を経過時間分減算していく
        _remainingTime -= Time.deltaTime;


        //残り時間がなくなったら終了
        if(_remainingTime <= 0.0f )
        {
            //残り時間を0.0fに補正する
            _remainingTime = 0.0f;


            //スローダウンの倍率を等倍に補正する
            _slowDownMagnification = 1.0f;


            //アニメーションの速度を等倍に戻す
            GetComponent<Animator>().SetFloat("SpeedMultiplier", 1.0f);


            //コンポーネントを無効化する 
            enabled = false;
        }

        //アイテムの効果のテキストをログに送る
        //ItemEffectLogsがnullだったら何もせず終了
        ItemEffectLogs.Instance?.AddEffefctText("スローダウン 残り<color=red>" + _remainingTime.ToString("F1") + "</color>秒\n");
    }


    /// <summary>
    /// スローダウンの設定(後に来たのが優先される)
    /// 引数：倍率, 時間
    /// </summary>
    /// <param name="magnification"></param>
    /// <param name="time"></param>
    public void SetSlowDown(float magnification, float time)
    {
        //それぞれの値をセットする
        _slowDownMagnification = Mathf.Clamp01(magnification);  //倍率は0.0f～1.0fの間
        _remainingTime = time;


        //アニメーションの速度を調整する
        GetComponent<Animator>().SetFloat("SpeedMultiplier", _slowDownMagnification);


        //コンポーネントを有効化する
        enabled = true;
    }
}
