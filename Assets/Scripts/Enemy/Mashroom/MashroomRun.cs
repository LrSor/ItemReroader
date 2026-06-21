//=============================================================================
//
//  キノコの敵移動コンポーネント [MashroomRun.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　7月1日
//														 更新日　7月1日
//=============================================================================
using System;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// キノコの敵移動コンポーネント
/// </summary>
public class MashroomRun : MonoBehaviour
{
    /// <summary>
    /// 移動の情報クラス
    /// </summary>
    [Serializable]
    private class RunInfo
    {
        /// <summary>
        /// 対象のアニメーションクリップ
        /// </summary>
        public AnimationClip TargetClip { get => _targetClip; }
        [SerializeField] private AnimationClip _targetClip;


        /// <summary>
        /// 移動するフレーム数
        /// </summary>
        public int MoveFrame { get => _moveFrame; }
        [SerializeField] private int _moveFrame = 0;


        /// <summary>
        /// 移動速度の乗算値
        /// </summary>
        public float SpeedMultiplier { get => _speedMultiplier; }
        [SerializeField] private float _speedMultiplier = 1.0f;


        //総移動量
        [HideInInspector] public float MoveAmount = 1.0f;


        //移動時間
        [HideInInspector] public float MoveTime = 0.0f;


        //値を取得したかどうか
        [HideInInspector] public bool IsObtained = false;
    }


    //移動の情報のリスト
    [SerializeField] private List<RunInfo> _runInfos = new();


    //現在の移動の情報
    private RunInfo _currentRunInfo = null;


    //次の移動の情報
    private RunInfo _nextRunInfo = null;


    //経過時間計測用変数
    private float _time = 0.0f;


    //前回の線形補間の数値
    private float _oldLerp = 0.0f;


    //敵ステータスコンポーネント
    private EnemyStatus _enemyStatus;


    //アニメーターコンポーネント
    private Animator _animator;


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        if (_runInfos.Count > 0)
            _currentRunInfo = _runInfos[0];


        _animator = GetComponent<Animator>();


        //コンポーネントを無効化しておく
        enabled = false;
;    }


    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        if (TutorialDisplay.instance != null)
        {
            //チュートリアル中は動かない     カウントダウン中は動かない
            if (TutorialDisplay.instance.GetTutoorialStop() || !CountDownText.instance.GetGameStart())
            {
                //アニメーション停止
                _animator.SetFloat("SpeedMultiplier", 0.0f);

            }
            else
            {
                //アニメーション再開
                _animator.SetFloat("SpeedMultiplier", 1.0f);

                //移動の進捗を求める
                float progress = _time / _currentRunInfo.MoveTime;


                //移動が完了していたら終了
                if (progress >= 1.0f)
                {
                    //値を1.0fに補正する
                    progress = 1.0f;


                    //コンポーネントを無効化しておく
                    enabled = false;
                }


                //線形補間で現在の移動量を求める
                float lerp = Mathf.Lerp(0.0f, _currentRunInfo.MoveAmount, progress);


                //現在の移動量から前回の移動量を減算して
                //実際の移動量を求める
                float offset = lerp - _oldLerp;


                //現在の移動量を格納する
                _oldLerp = lerp;


                //新しいポジションを作成して設定する
                Vector3 newPosition = transform.position;
                newPosition.x += offset;
                transform.position = newPosition;


                //経過時間分加算する(敵がスローダウンの時はその倍率を乗算する)
                _time += Time.deltaTime * (_enemyStatus ? _enemyStatus.SlowDownMagnification : 1.0f);
            }
        }
        else
        {
            //カウントダウンが終わったら動く
            if (!CountDownText.instance.GetGameStart())
            {
                //アニメーション停止
                _animator.SetFloat("SpeedMultiplier", 0.0f);
            }
            else
            {
                //アニメーション再開
                _animator.SetFloat("SpeedMultiplier", 1.0f);


                //移動の進捗を求める
                float progress = _time / _currentRunInfo.MoveTime;


                //移動が完了していたら終了
                if (progress >= 1.0f)
                {
                    //値を1.0fに補正する
                    progress = 1.0f;


                    //コンポーネントを無効化しておく
                    enabled = false;
                }


                //線形補間で現在の移動量を求める
                float lerp = Mathf.Lerp(0.0f, _currentRunInfo.MoveAmount, progress);


                //現在の移動量から前回の移動量を減算して
                //実際の移動量を求める
                float offset = lerp - _oldLerp;


                //現在の移動量を格納する
                _oldLerp = lerp;


                //新しいポジションを作成して設定する
                Vector3 newPosition = transform.position;
                newPosition.x += offset;
                transform.position = newPosition;


                //経過時間分加算する(敵がスローダウンの時はその倍率を乗算する)
                _time += Time.deltaTime * (_enemyStatus ? _enemyStatus.SlowDownMagnification : 1.0f);
            }
        }
    }


    /// <summary>
    /// 移動開始
    /// </summary>
    public void PlayMove()
    {
        if (_currentRunInfo == null) return;

        //コンポーネントを有効化する
        enabled = true;


        //次の移動の情報があったら設定する
        if (_nextRunInfo != null)
        {
            _currentRunInfo = _nextRunInfo;
            _nextRunInfo = null;
        }


        //各数値をリセットする
        _time = 0.0f;
        _oldLerp = 0.0f;


        //パラメーターを取得していなかったら取得する
        if (!_currentRunInfo.IsObtained)
            GetAnimationParameter();
    }


    /// <summary>
    /// 移動終了時の補正
    /// </summary>
    public void CorrectTime()
    {
        //経過時間を移動時間に補正する
        _time = _currentRunInfo.MoveTime;
    }


    /// <summary>
    /// アニメーションのパラメーターを取得する
    /// </summary>
    private void GetAnimationParameter()
    {
        //Animatorコンポーネントを取得する
        Animator animator = GetComponent<Animator>();


        //アニメーションクリップの情報を取得する
        var clipInfo = animator.GetCurrentAnimatorClipInfo(0)[0].clip;


        //取得したアニメーションクリップが
        //対象のアニメーションクリップではなかったら終了
        if (clipInfo != _currentRunInfo.TargetClip)
        {
            enabled = false;
            return;
        }


        //アニメーションステートの情報を取得する
        var stateInfo = animator.GetCurrentAnimatorStateInfo(0);


        //総フレーム数を求める
        int frameAmount = (int)(clipInfo.frameRate * clipInfo.length);


        //アニメーションの総再生時間を係数のない状態に補正する
        float correctAnimLength = stateInfo.length * stateInfo.speedMultiplier;


        //1フレーム当たりの時間を求めて移動するフレーム数分の
        //合計移動時間を求める
        _currentRunInfo.MoveTime = correctAnimLength / frameAmount * _currentRunInfo.MoveFrame;


        //EnemyStatusコンポーネントを取得する
        _enemyStatus = GetComponent<EnemyStatus>();


        //EnemyStatusコンポーネントから移動速度を取得する
        _currentRunInfo.MoveAmount = _enemyStatus ? _enemyStatus.MoveSpeed : 1.0f;


        //移動速度に乗算値を乗算する
        _currentRunInfo.MoveAmount *= _currentRunInfo.SpeedMultiplier;


        //アニメーションの1再生当たりの移動量を求める
        _currentRunInfo.MoveAmount *= correctAnimLength;


        //パラメーター取得フラグを立てる
        _currentRunInfo.IsObtained = true;
    }


    /// <summary>
    /// 移動の情報をセットする
    /// </summary>
    /// <param name="index">移動の情報のインデックス</param>
    public void SetRunInfo(int index)
    {
        //インデックスの値がコンテナの範囲外だったら終了
        if (index >= _runInfos.Count) return;


        //移動の情報を次の移動の情報にセットする
        _nextRunInfo = _runInfos[index];
    }
}
