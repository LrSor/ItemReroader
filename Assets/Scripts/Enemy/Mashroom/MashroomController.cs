//=============================================================================
//
//  キノコの敵制御用コンポーネント [MashroomController.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　7月3日
//														 更新日　7月3日
//=============================================================================
using UnityEngine;


/// <summary>
/// キノコの敵制御用コンポーネント
/// </summary>
public class MashroomController : MonoBehaviour
{
    /// <summary>
    /// キノコの敵の状態
    /// </summary>
    private enum MashroomState
    {
        IDLE,
        RUN,
        RETURN,
        ATTACK,
        HITFROMATTACK,
        HIT,
        STAN,
        DOWN,
        GAMECLEAR
    }


    //キノコの敵状態制御用ステートマシン
    private StateMachine<MashroomController, MashroomState> _stateMachine;


    //ひとつ前のRUN状態
    private MashroomState _runState;


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //ステートマシン初期化
        _stateMachine = new(this);


        //ステートマシンに状態遷移追加
        _stateMachine.AddTransition<RUN, HIT>(MashroomState.HIT);
        _stateMachine.AddTransition<RUN, ATTACK>(MashroomState.ATTACK);
        _stateMachine.AddTransition<RUN, GAMECLEAR>(MashroomState.GAMECLEAR);


        _stateMachine.AddTransition<RETURN, RUN>(MashroomState.RUN);
        _stateMachine.AddTransition<RETURN, HIT>(MashroomState.HIT);


        _stateMachine.AddTransition<ATTACK, DOWN>(MashroomState.DOWN);
        _stateMachine.AddTransition<ATTACK, HIT>(MashroomState.HIT);
        _stateMachine.AddTransition<ATTACK, HITFROMATTACK>(MashroomState.HITFROMATTACK);
        _stateMachine.AddTransition<ATTACK, RUN>(MashroomState.RUN);


        _stateMachine.AddTransition<HITFROMATTACK, RUN>(MashroomState.RUN);


        _stateMachine.AddTransition<HIT, RUN>(MashroomState.RUN);
        _stateMachine.AddTransition<HIT, RETURN>(MashroomState.RETURN);
        _stateMachine.AddTransition<HIT, HIT>(MashroomState.HIT);
        _stateMachine.AddTransition<HIT, STAN>(MashroomState.STAN);


        _stateMachine.AddTransition<STAN, RUN>(MashroomState.RUN);
        _stateMachine.AddTransition<STAN, RETURN>(MashroomState.RETURN);


        _stateMachine.AddTransition<DOWN, RETURN>(MashroomState.RETURN);


        //ステートマシン初期状態設定
        _stateMachine.SetStartState<RUN>();


        //攻撃を受けた時のリアクションを設定する
        GetComponent<EnemyBeAttacked>()?.SetReaction(BeAttacked);


        //攻撃終了時の処理を設定する
        GetComponent<EnemyAttackCallBack>()?.SetOnAttackEnd(() =>
        {
            _stateMachine.SendEvent(MashroomState.DOWN);
            GetComponent<MashroomAttack>().ForcedTermination();
        });


        GetComponent<EnemyGameClear>()?.SetOnGameClear(() =>
        {
            _stateMachine.SendEvent(MashroomState.GAMECLEAR);
        });
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        _stateMachine.Update();
    }


    /// <summary>
    /// 衝突判定(Enter)
    /// </summary>
    /// <param name="other">衝突対象</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            _stateMachine.SendEvent(MashroomState.ATTACK);
    }


    /// <summary>
    /// 被攻撃時処理
    /// </summary>
    /// <param name="parameter"> アイテムのパラーメーター</param>
    public void BeAttacked(ItemParameter parameter)
    {
        //スタン値処理
        GetComponent<EnemyStan>().AddStanValue(parameter.StanValue);


        //アイテムの効果を与える
        foreach (var effect in parameter.ItemEffects)
        {
            effect.AffectTarget(gameObject);
        }


        //MashroomAttackコンポーネントを取得する
        var attack = GetComponent<MashroomAttack>();


        //コンポーネントが取得できて攻撃中だったら
        //被弾状態(攻撃からの派生)に遷移する
        if (attack && attack.IsAttacking)
        {
            _stateMachine.SendEvent(MashroomState.HITFROMATTACK);
        }
        else
        {
            //ノックバック処理
            GetComponent<EnemyHit>().KnockBack(parameter.KnockBackForce);

            //被攻撃状態に遷移
            _stateMachine.SendEvent(MashroomState.HIT);
        }
    }


    /// <summary>
    /// キノコの敵移動状態
    /// </summary>
    private class RUN : StateMachine<MashroomController, MashroomState>.BaseState
    {
        protected internal override void Enter()
        {
            //移動アニメーションを開始
            Context.GetComponent<Animator>().Play("Run");


            //現在の移動の状態を格納する
            Context._runState = MashroomState.RUN;
        }
    }


    /// <summary>
    /// キノコの敵戻り状態
    /// </summary>
    private class RETURN : StateMachine<MashroomController, MashroomState>.BaseState
    {
        //敵位置補正コンポーネント
        EnemyCorrectPosition _enemyCorrectPosition;


        //アニメーターコンポーネント
        AnimationEndChecker _animationEndChecker;


        protected internal override void Enter()
        {
            //アニメーターコンポーネントを取得してReturnアニメーションを再生する
            Context.GetComponent<Animator>().Play("Return");


            //移動の情報を変更する
            Context.GetComponent<MashroomRun>().SetRunInfo(1);


            //敵位置補正コンポーネントを取得する
            _enemyCorrectPosition = Context.GetComponent<EnemyCorrectPosition>();


            _animationEndChecker = Context.GetComponent<AnimationEndChecker>();


            //現在の移動の状態を格納する
            Context._runState = MashroomState.RETURN;
        }


        protected internal override void Update()
        {
            //初期位置に戻ったら通常の移動状態に遷移する
            if (_enemyCorrectPosition.IsStartPosition)
            {
                if (!_animationEndChecker.IsPlaying)
                    StateMachine.SendEvent(MashroomState.RUN);
            }
        }


        protected internal override void Exit()
        {
            //移動の情報を元に戻す
            Context.GetComponent<MashroomRun>().SetRunInfo(0);
        }
    }


    /// <summary>
    /// キノコの敵被弾状態
    /// </summary>
    private class HIT : StateMachine<MashroomController, MashroomState>.BaseState
    {
        //敵攻撃
        EnemyHit _hit;


        protected internal override void Enter()
        {
            //敵被弾アニメーションを再生する
            Context.GetComponent<Animator>().Play("Hit", 0, 0);


            //敵被弾時コンポーネントを格納する
            _hit = Context.GetComponent<EnemyHit>();
        }


        protected internal override void Update()
        {
            //敵の硬直が終わったら状態を遷移させる
            if (!_hit.IsSitffness)
            {
                //スタン値がたまっていたらスタン状態に遷移させる
                if (Context.GetComponent<EnemyStan>().IsStan)
                    StateMachine.SendEvent(MashroomState.STAN);


                else if (Context.GetComponent<EnemyCorrectPosition>().IsLimitedPosition)
                    StateMachine.SendEvent(MashroomState.RETURN);


                //スタン値がたまっていなかったら移動状態に遷移させる
                else
                    StateMachine.SendEvent(Context._runState);
            }
        }
    }


    /// <summary>
    /// キノコの敵被弾状態(攻撃からの派生)
    /// </summary>
    private class HITFROMATTACK : StateMachine<MashroomController, MashroomState>.BaseState
    {
        EnemyDown _enemyDown;

        override protected internal void Enter()
        {
            //敵攻撃アニメーション再生
            Context.GetComponent<Animator>().Play("Down");


            //キノコの敵の攻撃を強制終了する
            Context.GetComponent<MashroomAttack>()?.ForcedTermination();



            //敵ダウンコンポーネントを格納し有効化する
            _enemyDown = Context.GetComponent<EnemyDown>();
            _enemyDown.Down();
        }


        protected internal override void Update()
        {
            if (_enemyDown.IsStillness)
                StateMachine.SendEvent(MashroomState.RUN);
        }
    }


    /// <summary>
    /// キノコの敵スタン状態
    /// </summary>
    private class STAN : StateMachine<MashroomController, MashroomState>.BaseState
    {
        //敵スタンコンポーネント
        EnemyStan _stan;


        protected internal override void Enter()
        {
            //敵スタンアニメーションを再生する
            Context.GetComponent<Animator>().Play("Stan");


            //敵スタンコンポーネントを格納する
            _stan = Context.GetComponent<EnemyStan>();


            //スタンの処理を開始する
            _stan.Play();
        }


        protected internal override void Update()
        {
            //スタンが終わったら移動状態に遷移する
            if (!_stan.IsStan)
            {
                if (Context.GetComponent<EnemyCorrectPosition>().IsLimitedPosition)
                    StateMachine.SendEvent(MashroomState.RETURN);
                else
                    StateMachine.SendEvent(Context._runState);
            }
        }
    }


    /// <summary>
    /// キノコの敵攻撃状態
    /// </summary>
    private class ATTACK : StateMachine<MashroomController, MashroomState>.BaseState
    {
        //敵攻撃コンポーネント
        private AnimationEndChecker _endChecker;
        private bool _isRunning = false;

        override protected internal void Enter()
        {
            //敵攻撃アニメーション再生
            _endChecker = Context.GetComponent<AnimationEndChecker>();


            //敵攻撃コンポーネントを格納し有効化する
            Context.GetComponent<MashroomAttack>().enabled = true;
        }


        protected internal override void Update()
        {
            //敵の攻撃が終了したら移動状態に遷移する
            if (!_endChecker.IsPlaying)
            {
                if (!_isRunning)
                {
                    Context.GetComponent<Animator>().Play("Attack");
                    _isRunning = true;
                }
                else
                {
                    StateMachine.SendEvent(MashroomState.RUN);
                }
            }
        }


        protected internal override void Exit()
        {
            //敵攻撃コンポーネントを無効化する
            Context.GetComponent<MashroomAttack>().enabled = false;
            Context.GetComponent<EnemyRetreat>().enabled = true;
        }
    }


    /// <summary>
    /// ダウン状態
    /// </summary>
    private class DOWN : StateMachine<MashroomController, MashroomState>.BaseState
    {
        //位置補正コンポーネント
        EnemyCorrectPosition _enemyCorrectPosition;


        override protected internal void Enter()
        {
            //敵攻撃アニメーション再生
            Context.GetComponent<Animator>().Play("Down");


            //敵ダウンコンポーネントを有効化する
            Context.GetComponent<EnemyDown>().Down();


            //敵位置補正コンポーネントを取得する
            _enemyCorrectPosition = Context.GetComponent<EnemyCorrectPosition>();


            //スタンゲージを無効化する
            Context.GetComponent<EnemyStanGaugeSwitch>().Disable();
        }


        protected internal override void Update()
        {
            if (_enemyCorrectPosition.IsLimitedPosition)
                StateMachine.SendEvent(MashroomState.RETURN);
        }


        protected internal override void Exit()
        {
            //スタンゲージを有効化する
            Context.GetComponent<EnemyStanGaugeSwitch>().Enable();
        }
    }


    /// <summary>
    /// ゲームクリアの状態
    /// </summary>
    private class GAMECLEAR : StateMachine<MashroomController, MashroomState>.BaseState { }
}
