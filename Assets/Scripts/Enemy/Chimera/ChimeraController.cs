using UnityEngine;

public class ChimeraController : MonoBehaviour
{
    /// <summary>
    /// 敵の状態
    /// </summary>
    private enum ChimeraState
    {
        IDLE,
        RUN,
        RETURN,
        ATTACK,
        HIT,
        HITFROMATTACK,
        DOWN,
        STAN,
        GAMECLEAR
    }


    //敵の状態管理用ステートマシン
    private StateMachine<ChimeraController, ChimeraState> _stateMachine;


    //ひとつ前のRUN状態
    private ChimeraState _runState;


    /// <summary>
    /// 起動時処理
    /// </summary>
    void Awake()
    {
        //ステートマシン初期化
        _stateMachine = new StateMachine<ChimeraController, ChimeraState>(this);


        //ステートマシンに状態遷移追加
        _stateMachine.AddTransition<RUN, HIT>(ChimeraState.HIT);
        _stateMachine.AddTransition<RUN, ATTACK>(ChimeraState.ATTACK);
        _stateMachine.AddTransition<RUN, GAMECLEAR>(ChimeraState.GAMECLEAR);


        _stateMachine.AddTransition<RETURN, RUN>(ChimeraState.RUN);
        _stateMachine.AddTransition<RETURN, HIT>(ChimeraState.HIT);
        

        _stateMachine.AddTransition<ATTACK, DOWN>(ChimeraState.DOWN);
        _stateMachine.AddTransition<ATTACK, HIT>(ChimeraState.HIT);
        _stateMachine.AddTransition<ATTACK, HITFROMATTACK>(ChimeraState.HITFROMATTACK);

        
        _stateMachine.AddTransition<HITFROMATTACK, RUN>(ChimeraState.RUN);
        

        _stateMachine.AddTransition<HIT, RUN>(ChimeraState.RUN);
        _stateMachine.AddTransition<HIT, HIT>(ChimeraState.HIT);
        _stateMachine.AddTransition<HIT, STAN>(ChimeraState.STAN);
        _stateMachine.AddTransition<HIT, RETURN>(ChimeraState.RETURN);
        

        _stateMachine.AddTransition<STAN, RUN>(ChimeraState.RUN);
        _stateMachine.AddTransition<STAN, RETURN>(ChimeraState.RETURN);


        _stateMachine.AddTransition<DOWN, RETURN>(ChimeraState.RETURN);
        _stateMachine.AddTransition<DOWN, STAN>(ChimeraState.STAN);


        //ステートマシン初期状態設定
        _stateMachine.SetStartState<RUN>();


        //攻撃を受けた時のリアクションを設定する
        GetComponent<EnemyBeAttacked>()?.SetReaction(BeAttacked);


        //攻撃開始・終了時コールバック設定
        EnemyAttackCallBack enemyAttackCallBack = GetComponent<EnemyAttackCallBack>();
        enemyAttackCallBack?.SetOnAttackEnd(() => _stateMachine.SendEvent(ChimeraState.DOWN));
        enemyAttackCallBack?.SetOnAttack(() => FindAnyObjectByType<ItemGrid>()?.SetTrueRandomLock());


        //ゲームクリア時コールバック設定
        GetComponent<EnemyGameClear>()?.SetOnGameClear(() => { _stateMachine.SendEvent(ChimeraState.GAMECLEAR); });
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        //ステートマシンを更新させる
        _stateMachine.Update();
    }


    /// <summary>
    /// 衝突処理(Enter)
    /// </summary>
    /// <param name="other">衝突対象</param>
    private void OnTriggerEnter(Collider other)
    {
        //対象がプレイヤーだった場合攻撃状態に遷移する
        if (other.CompareTag("Player"))
            _stateMachine.SendEvent(ChimeraState.ATTACK);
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


        //敵攻撃コンポーネントを取得する
        var attack = GetComponent<MashroomAttack>();


        //攻撃中だったらダウンの状態に遷移する
        if (attack && attack.IsAttacking)
        {
            _stateMachine.SendEvent(ChimeraState.HITFROMATTACK);
        }
        else
        {
            //ノックバック処理
            GetComponent<EnemyHit>().KnockBack(parameter.KnockBackForce);


            //攻撃前だったら通常の被弾状態に移行する
            _stateMachine.SendEvent(ChimeraState.HIT);
        }
    }


    /// <summary>
    /// 敵移動状態
    /// </summary>
    private class RUN : StateMachine<ChimeraController, ChimeraState>.BaseState
    {
        override protected internal void Enter()
        {
            //移動アニメーションを開始
            Context.GetComponent<Animator>()?.Play("Run");


            //敵移動コンポーネントを有効化
            Context.GetComponent<EnemyRun>().enabled = true;


            //RUNの状態を保存する
            Context._runState = ChimeraState.RUN;
        }


        protected internal override void Exit()
        {
            //敵移動コンポーネントを無効化
            Context.GetComponent<EnemyRun>().enabled = false;
        }
    }


    /// <summary>
    /// キメラ戻り処理
    /// </summary>
    private class RETURN : StateMachine<ChimeraController, ChimeraState>.BaseState
    {
        //敵位置補正コンポーネント
        EnemyCorrectPosition _correctPosition;
        
        
        //アニメーターコンポーネント
        AnimationEndChecker _endChecker;


        protected internal override void Enter()
        {
            //アニメーターコンポーネントを取得して
            //"Return"アニメーションを再生する
            Context.GetComponent<Animator>().Play("Return");


            //敵移動コンポーネントを取得して
            //移動速度を2倍にしてコンポーネントを有効化させる
            EnemyRun enemyRun = Context.GetComponent<EnemyRun>();
            enemyRun.SetSpeedMultiplier(2.0f);
            enemyRun.enabled = true;


            //敵位置補正コンポーネントを取得する
            _correctPosition = Context.GetComponent<EnemyCorrectPosition>();


            _endChecker = Context.GetComponent<AnimationEndChecker>();


            //RUNの状態を保存する
            Context._runState = ChimeraState.RETURN;
        }


        protected internal override void Update()
        {
            //初期位置に戻ったら処理をする
            if (_correctPosition.IsStartPosition)
            {
                //アニメーションが終了していたらRUN状態に遷移する
                if(!_endChecker.IsPlaying)
                {
                    StateMachine.SendEvent(ChimeraState.RUN);
                }
            }
        }


        protected internal override void Exit()
        {
            //移動速度を等倍にする
            EnemyRun enemyRun = Context.GetComponent<EnemyRun>();

            enemyRun.ResetSpeedMultiplier();
            enemyRun.enabled = false;
        }
    }


    /// <summary>
    /// 敵被弾状態
    /// </summary>
    private class HIT : StateMachine<ChimeraController, ChimeraState>.BaseState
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
                    StateMachine.SendEvent(ChimeraState.STAN);


                else if (Context.GetComponent<EnemyCorrectPosition>().IsLimitedPosition)
                    StateMachine.SendEvent(ChimeraState.RETURN);


                //スタン値がたまっていなかったら移動状態に遷移させる
                else
                    StateMachine.SendEvent(Context._runState);
            }
        }
    }


    /// <summary>
    /// キメラの敵被弾状態(攻撃からの派生)
    /// </summary>
    private class HITFROMATTACK : StateMachine<ChimeraController, ChimeraState>.BaseState
    {
        //敵ダウンコンポーネント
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
            //ダウン処理が終了したらRUN状態に遷移する
            if (_enemyDown.IsStillness)
                StateMachine.SendEvent(ChimeraState.RUN);
        }
    }


    /// <summary>
    /// 敵スタン状態
    /// </summary>
    private class STAN : StateMachine<ChimeraController, ChimeraState>.BaseState
    {
        //敵スタンコンポーネント
        EnemyStan _stan;


        protected internal override void Enter()
        {
            //敵スタンアニメーションを再生する
            Context.GetComponent<Animator>().Play("Stan");


            //敵スタンコンポーネントを格納する
            _stan = Context.GetComponent<EnemyStan>();
            _stan.Play();
        }


        protected internal override void Update()
        {
            //スタンが終わったら移動状態に遷移する
            if (!_stan.IsStan)
            {
                if (Context.GetComponent<EnemyCorrectPosition>().IsLimitedPosition)
                    StateMachine.SendEvent(ChimeraState.RETURN);
                else
                    StateMachine.SendEvent(Context._runState);
            }
        }
    }


    /// <summary>
    /// 敵攻撃状態
    /// </summary>
    private class ATTACK : StateMachine<ChimeraController, ChimeraState>.BaseState
    {
        override protected internal void Enter()
        {
            //敵攻撃アニメーション再生
            Context.GetComponent<Animator>().Play("Attack");
        }


        protected internal override void Exit()
        {
            //敵攻撃コンポーネントを無効化する
            Context.GetComponent<MashroomAttack>()?.ForcedTermination();
        }
    }


    /// <summary>
    /// キメラダウン処理
    /// </summary>
    private class DOWN : StateMachine<ChimeraController, ChimeraState>.BaseState
    {
        //敵位置補正コンポーネント
        EnemyCorrectPosition _correctPosition;


        protected internal override void Enter()
        {
            //Downアニメーションを再生する
            Context.GetComponent<Animator>().Play("Down");
            
            
            //ダウン処理を開始する
            Context.GetComponent<EnemyDown>()?.Down();


            //敵後退処理を有効化する
            Context.GetComponent<EnemyRetreat>().enabled = true;


            //敵位置補正コンポーネントを取得する
            _correctPosition = Context.GetComponent<EnemyCorrectPosition>();


            //スタンゲージを無効化する
            Context.GetComponent<EnemyStanGaugeSwitch>().Disable();
        }


        protected internal override void Update()
        {
            //後退限界ポジションに自身がついたらキメラ戻り状態に遷移する
            if (_correctPosition.IsLimitedPosition)
            {
                if (Context.GetComponent<EnemyStan>().IsStan)
                    StateMachine.SendEvent(ChimeraState.STAN);
                else
                    StateMachine.SendEvent(ChimeraState.RETURN);
            }
        }


        protected internal override void Exit()
        {
            //スタンゲージを有効化する
            Context.GetComponent<EnemyStanGaugeSwitch>().Enable();
        }
    }


    /// <summary>
    /// キメラゲームクリア状態処理
    /// </summary>
    private class GAMECLEAR : StateMachine<ChimeraController, ChimeraState>.BaseState
    {
        override protected internal void Enter()
        {
            //敵移動コンポーネントを有効化
            Context.GetComponent<EnemyRun>().enabled = true;
        }
    }
}
