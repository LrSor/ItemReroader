//=============================================================================
//
//  キノコの敵攻撃処理コンポーネント [MashroomAttack.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　7月3日
//														 更新日　7月10日
//=============================================================================
using System;
using UnityEngine;


/// <summary>
/// キノコの敵攻撃処理コンポーネント
/// </summary>
public class MashroomAttack : MonoBehaviour
{
    /// <summary>
    /// キノコの敵攻撃状態
    /// </summary>
    enum MashroomAttackState
    {
        Idle,
        Rise,
        Stay,
        Fall
    }


    /// <summary>
    /// 攻撃時の移動の情報
    /// </summary>
    [Serializable]
    private class MoveInfo
    {
        public int Frame = 0;
        [Range(0.0f, 1.0f)] public float MoveHorizontalPer = 0.0f;
    }


    //攻撃判定オブジェクト
    [Header("攻撃判定"), SerializeField] private GameObject _attackCollision;


    //攻撃対象オブジェクト
    [Header("攻撃対象"),SerializeField] private GameObject _target;


    //どのくらい跳ぶかの変数
    [Header("どのくらい跳ぶか"),SerializeField] private float _heightOffset = 0.0f;


    //攻撃のアニメーションクリップ
    [Header("対象のアニメーションクリップ"),SerializeField] private AnimationClip _targetClip;


    //上昇の移動情報
    [Header("各行動の情報"),SerializeField] private MoveInfo _riseInfo;
    
    
    //滞空時の移動情報
    [SerializeField] private MoveInfo _stayInfo;
    
    
    //落下時の移動情報
    [SerializeField] private MoveInfo _fallInfo;


    [SerializeField] private float _positionOffsetX = 0.0f;

    //総移動量
    private float _moveAmount = 1.0f;


    //アニメーションの1フレーム当たりの時間
    private float _oneFrameTime = 0.0f;


    //経過時間計測用変数
    private float _time = 0.0f;


    //アニメーションの情報を取得済みかどうか
    private bool _isObtained = false;


    //キノコの敵攻撃コンポーネントの状態管理用ステートマシン
    private StateMachine<MashroomAttack, MashroomAttackState> _stateMachine;


    /// <summary>
    /// 攻撃中かどうか
    /// </summary>
    public bool IsAttacking { get => !_stateMachine.CompareState<Idle>(); }


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //ステートマシンを初期化する
        _stateMachine = new(this);


        //ステートマシンに状態遷移を追加する
        _stateMachine.AddTransition<Idle, Rise>(MashroomAttackState.Rise);
        _stateMachine.AddTransition<Rise, Stay>(MashroomAttackState.Stay);
        _stateMachine.AddTransition<Rise, Idle>(MashroomAttackState.Idle);
        _stateMachine.AddTransition<Stay, Fall>(MashroomAttackState.Fall);
        _stateMachine.AddTransition<Stay, Idle>(MashroomAttackState.Idle);
        _stateMachine.AddTransition<Fall, Idle>(MashroomAttackState.Idle);


        //ステートマシンの初期状態を設定する
        _stateMachine.SetStartState<Idle>();
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        //ステートマシンを更新する
        _stateMachine.Update();


        //時間を経過時間分加算する
        _time += Time.deltaTime;
    }


    /// <summary>
    /// アニメーションの情報を取得
    /// </summary>
    private void GetAnimationParameter()
    {
        //Animatorコンポーネントを取得する
        Animator animator = GetComponent<Animator>();


        //アニメーションクリップの情報を取得する
        var clipInfo = animator.GetCurrentAnimatorClipInfo(0)[0].clip;


        //取得したアニメーションクリップが
        //対象のアニメーションクリップではなかったら終了
        if (clipInfo != _targetClip)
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
        _oneFrameTime = correctAnimLength / frameAmount;


        //パラメーター取得フラグを立てる
        _isObtained = true;
    }


    /// <summary>
    /// 攻撃開始
    /// </summary>
    public void PlayAttack()
    {
        //コンポーネントを有効化する
        enabled = true;


        //総移動量を求める
        _moveAmount = _target.transform.position.x - _positionOffsetX - transform.position.x;
        
        
        //状態を上昇状態に遷移させる
        _stateMachine.SendEvent(MashroomAttackState.Rise);


        //EnemyRetreatコンポーネントを取得する
        EnemyRetreat enemyRetreat = GetComponent<EnemyRetreat>();
        

        //取得出来たら無効化しておく
        if(enemyRetreat)
            enemyRetreat.enabled = false;


        //経過時間をリセットする
        _time = 0.0f;


        //アニメーションの情報を取得していなかったら取得する
        if (!_isObtained)
            GetAnimationParameter();
    }


    /// <summary>
    /// 攻撃の強制終了
    /// </summary>
    public void ForcedTermination()
    {
        //ステートマシンの状態をアイドル状態にする
        _stateMachine.SendEvent(MashroomAttackState.Idle);


        //ステートマシンを更新して状態遷移を完了させる
        _stateMachine.Update();


        //攻撃判定オブジェクトを無効化する
        _attackCollision.SetActive(false);
    }


    /// <summary>
    /// アイドル状態
    /// </summary>
    private class Idle : StateMachine<MashroomAttack, MashroomAttackState>.BaseState { }


    /// <summary>
    /// 上昇状態
    /// </summary>
    private class Rise : StateMachine<MashroomAttack, MashroomAttackState>.BaseState
    {
        //移動時間
        float _moveTime = 0.0f;


        //1フレーム前の線形補間の結果
        Vector2 _oldLerp = Vector2.zero;


        //総移動量
        Vector2 _moveAmount = Vector2.zero;


        protected internal override void Enter()
        {
            //移動時間を求める
            _moveTime = Context._oneFrameTime * Context._riseInfo.Frame;


            //総移動量を求める
            _moveAmount = new Vector2(Context._moveAmount * Context._riseInfo.MoveHorizontalPer, Context._heightOffset);
        }


        protected internal override void Update()
        {
            //現在の進捗を求める
            float progress = Context._time / _moveTime;


            //移動が完了していたら滞空状態へ遷移する
            if (progress >= 1.0f)
            {
                //進捗を補正
                progress = 1.0f;


                //滞空状態へ遷移
                StateMachine.SendEvent(MashroomAttackState.Stay);
            }


            //線形補間を利用して現在の目標値を求める
            Vector2 lerp = Vector2.Lerp(Vector2.zero, _moveAmount, progress);


            //1フレーム前の線形補間の結果で減算して今回の移動量を求める
            Vector2 offset = lerp - _oldLerp;


            //線形補間の結果を格納する
            _oldLerp = lerp;


            //ポジションを移動させる
            Vector3 newPosition = Context.transform.position;
            newPosition += new Vector3(offset.x, offset.y, 0.0f);
            Context.transform.position = newPosition;
        }


        protected internal override void Exit()
        {
            //経過時間計測用変数から上昇の移動時間を減算する
            Context._time -= _moveTime;
        }
    } 
    

    /// <summary>
    /// 滞空状態
    /// </summary>
    private class Stay : StateMachine<MashroomAttack, MashroomAttackState>.BaseState
    {
        //移動時間
        float _moveTime = 0.0f;


        //1フレーム前の線形補間の結果
        float _oldLerp = 0.0f;


        //総移動量
        float _moveAmount = 0.0f;


        protected internal override void Enter()
        {
            //移動時間を求める
            _moveTime = Context._oneFrameTime * Context._stayInfo.Frame;


            //総移動量を求める
            _moveAmount = Context._moveAmount * Context._stayInfo.MoveHorizontalPer;
        }


        protected internal override void Update()
        {
            //現在の進捗を求める
            float progress = Context._time / _moveTime;


            //移動が完了していたら落下状態へ遷移する
            if (progress >= 1.0f)
            {
                //進捗を補正
                progress = 1.0f;


                //落下状態へ遷移
                StateMachine.SendEvent(MashroomAttackState.Fall);
            }


            //線形補間を利用して現在の目標値を求める
            float lerp = Mathf.Lerp(0.0f, _moveAmount, progress);


            //1フレーム前の線形補間の結果で減算して今回の移動量を求める
            float offset = lerp - _oldLerp;


            //線形補間の結果を格納する
            _oldLerp = lerp;


            //ポジションを移動させる
            Vector3 newPosition = Context.transform.position;
            newPosition.x += offset;
            Context.transform.position = newPosition;
        }


        protected internal override void Exit()
        {
            //経過時間計測用変数から滞空の移動時間を減算する
            Context._time -= _moveTime;
        }
    }
    

    /// <summary>
    /// 落下状態
    /// </summary>
    private class Fall : StateMachine<MashroomAttack, MashroomAttackState>.BaseState
    {
        //移動時間
        float _moveTime = 0.0f;


        //1フレーム前の線形補間の結果
        Vector2 _oldLerp = Vector2.zero;


        //総移動量
        Vector2 _moveAmount = Vector2.zero;


        protected internal override void Enter()
        {
            //移動時間を求める
            _moveTime = Context._oneFrameTime * Context._fallInfo.Frame;


            //総移動量を求める
            _moveAmount = new Vector2(Context._moveAmount * Context._fallInfo.MoveHorizontalPer, -Context._heightOffset);


            //攻撃判定オブジェクトを有効化する
            Context._attackCollision?.SetActive(true);
        }


        protected internal override void Update()
        {
            //現在の進捗を求める
            float progress = Context._time / _moveTime;


            //移動が完了していたらアイドル状態へ遷移する
            if (progress >= 1.0f)
            {
                //進捗を補正
                progress = 1.0f;


                //アイドル状態へ遷移
                StateMachine.SendEvent(MashroomAttackState.Idle);


                //コンポーネントを無効化する
                Context.enabled = false;
            }


            //線形補間を利用して現在の目標値を求める
            Vector2 lerp = Vector2.Lerp(Vector2.zero, _moveAmount, progress);


            //1フレーム前の線形補間の結果で減算して今回の移動量を求める
            Vector2 offset = lerp - _oldLerp;


            //線形補間の結果を格納する
            _oldLerp = lerp;


            //ポジションを移動させる
            Vector3 newPosition = Context.transform.position;
            newPosition += new Vector3(offset.x, offset.y, 0.0f);
            Context.transform.position = newPosition;
        }
    }
}
