using UnityEngine;

public class DragonController : MonoBehaviour
{
    /// <summary>
    /// 敵の状態
    /// </summary>
    private enum DragonState
    {
        IDLE,
        RUN,
        SHOT,
        ATTACK,
        HIT,
        DOWN,
        RETURN,
        STAN,
        GAMECLEAR
    }


    //敵の状態管理用ステートマシン
    private StateMachine<DragonController, DragonState> _stateMachine;


    //ひとつ前のRUN状態
    private DragonState _runState;


    /// <summary>
    /// 起動時処理
    /// </summary>
    void Awake()
    {
        //ステートマシン初期化
        _stateMachine = new StateMachine<DragonController, DragonState>(this);


        //ステートマシンに状態遷移追加
        _stateMachine.AddTransition<RUN, HIT>(DragonState.HIT);
        _stateMachine.AddTransition<RUN, SHOT>(DragonState.SHOT);
        _stateMachine.AddTransition<RUN, ATTACK>(DragonState.ATTACK);
        _stateMachine.AddTransition<RUN, GAMECLEAR>(DragonState.GAMECLEAR);


        _stateMachine.AddTransition<RETURN, RUN>(DragonState.RUN);
        _stateMachine.AddTransition<RETURN, HIT>(DragonState.RUN);
        
        
        _stateMachine.AddTransition<ATTACK, DOWN>(DragonState.DOWN);
        
        
        _stateMachine.AddTransition<HIT, RUN>(DragonState.RUN);
        _stateMachine.AddTransition<HIT, RETURN>(DragonState.RETURN);
        _stateMachine.AddTransition<HIT, HIT>(DragonState.HIT);
        _stateMachine.AddTransition<HIT, STAN>(DragonState.STAN);
        
        
        _stateMachine.AddTransition<STAN, RUN>(DragonState.RUN);
        _stateMachine.AddTransition<STAN, RETURN>(DragonState.RETURN);
        
        
        _stateMachine.AddTransition<SHOT, RUN>(DragonState.RUN);
        _stateMachine.AddTransition<SHOT, HIT>(DragonState.HIT);
        _stateMachine.AddTransition<DOWN, RETURN>(DragonState.RETURN);


        //ステートマシン初期状態設定
        _stateMachine.SetStartState<RUN>();


        //攻撃を受けた時のリアクションを設定する
        GetComponent<EnemyBeAttacked>()?.SetReaction(BeAttacked);
        GetComponent<EnemyAttackCallBack>()?.SetOnAttackEnd(()=>_stateMachine.SendEvent(DragonState.DOWN));
        GetComponent<EnemyGameClear>()?.SetOnGameClear(()=>_stateMachine.SendEvent(DragonState.GAMECLEAR));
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
            _stateMachine.SendEvent(DragonState.ATTACK);
    }


    /// <summary>
    /// 被攻撃時処理
    /// </summary>
    /// <param name="parameter"> アイテムのパラーメーター</param>
    public void BeAttacked(ItemParameter parameter)
    {
        if (_stateMachine.CompareState<ATTACK>()) return;

        //ノックバック処理
        GetComponent<EnemyHit>().KnockBack(parameter.KnockBackForce);


        //スタン値処理
        GetComponent<EnemyStan>().AddStanValue(parameter.StanValue);


        //アイテムの効果を与える
        foreach (var effect in parameter.ItemEffects)
        {
            effect.AffectTarget(gameObject);
        }


        //被攻撃状態に遷移
        _stateMachine.SendEvent(DragonState.HIT);
    }


    /// <summary>
    /// 敵移動状態
    /// </summary>
    private class RUN : StateMachine<DragonController, DragonState>.BaseState
    {
        //アニメーターコンポーネント
        AnimationEndChecker _endChecker;


        //火の玉発射コンポーネント
        FireBallShot _fireBallShot;




        override protected internal void Enter()
        {
            //移動アニメーションを開始
            Context.GetComponent<Animator>().Play("Run");


            //敵移動コンポーネントを有効化
            Context.GetComponent<EnemyRun>().enabled = true;



            _endChecker = Context.GetComponent<AnimationEndChecker>();


            //火の玉発射コンポーネントを取得して有効化する
            _fireBallShot = Context.GetComponent<FireBallShot>();
            _fireBallShot.enabled = true;


            //RUNの状態を保存する
            Context._runState = DragonState.RUN;
        }


        protected internal override void Update()
        {
            //火の玉が発射可能でアニメーションが終了していたら
            //火の玉発射状態に遷移する
            if (_fireBallShot.ReadyToShot && !_endChecker.IsPlaying)
                StateMachine.SendEvent(DragonState.SHOT);
        }


        protected internal override void Exit()
        {
            //敵移動コンポーネントを無効化
            Context.GetComponent<EnemyRun>().enabled = false;


            //火の玉発射コンポーネントを無効化する
            _fireBallShot.enabled = false;
        }
    }


    /// <summary>
    /// ドラゴン戻り処理
    /// </summary>
    private class RETURN : StateMachine<DragonController, DragonState>.BaseState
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
            Context._runState = DragonState.RETURN;
        }


        protected internal override void Update()
        {
            //初期位置に戻ったら処理をする
            if (_correctPosition.IsStartPosition)
            {
                //アニメーションが終了していたらRUN状態に遷移する
                if (!_endChecker.IsPlaying)
                {
                    StateMachine.SendEvent(DragonState.RUN);
                }
            }
        }


        protected internal override void Exit()
        {
            //移動速度を等倍にする
            Context.GetComponent<EnemyRun>()?.ResetSpeedMultiplier();
        }
    }


    /// <summary>
    /// ドラゴン弾発射処理
    /// </summary>
    private class SHOT : StateMachine<DragonController, DragonState>.BaseState
    {
        //アニメーターコンポーネント
        AnimationEndChecker _endChecker;

        protected internal override void Enter()
        {
            //アニメーターコンポーネントを取得して
            //Shotアニメーションを再生する
            Context.GetComponent<Animator>().Play("Shot");


            _endChecker = Context.GetComponent<AnimationEndChecker>();


            //火の玉発射コンポーネントを取得して有効化する
            Context.GetComponent<FireBallShot>().enabled = true;
        }


        protected internal override void Update()
        {
            //アニメーションが再生終了したら移動状態に遷移する
            if(!_endChecker.IsPlaying)
                StateMachine.SendEvent(DragonState.RUN);
        }


        protected internal override void Exit()
        {
            //火の玉発射コンポーネントを取得する
          　FireBallShot fireBallShot = Context.GetComponent<FireBallShot>();


            //発射処理を強制終了して無効化する
            fireBallShot.ForcedTermination();
            fireBallShot.enabled = false;
        }
    }



    /// <summary>
    /// 敵被弾状態
    /// </summary>
    private class HIT : StateMachine<DragonController, DragonState>.BaseState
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
                    StateMachine.SendEvent(DragonState.STAN);


                else if (Context.GetComponent<EnemyCorrectPosition>().IsLimitedPosition)
                    StateMachine.SendEvent(DragonState.RETURN);

                //スタン値がたまっていなかったら移動状態に遷移させる
                else
                    StateMachine.SendEvent(Context._runState);
            }
        }
    }


    /// <summary>
    /// 敵スタン状態
    /// </summary>
    private class STAN : StateMachine<DragonController, DragonState>.BaseState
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
                    StateMachine.SendEvent(DragonState.RETURN);
                else
                    StateMachine.SendEvent(Context._runState);
            }
        }
    }


    /// <summary>
    /// 敵攻撃状態
    /// </summary>
    private class ATTACK : StateMachine<DragonController, DragonState>.BaseState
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
    /// ドラゴンダウン処理
    /// </summary>
    private class DOWN : StateMachine<DragonController, DragonState>.BaseState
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
            //後退限界ポジションに自身がついたらドラゴン戻り状態に遷移する
            if (_correctPosition.IsLimitedPosition)
                StateMachine.SendEvent(DragonState.RETURN);
        }


        protected internal override void Exit()
        {
            //スタンゲージを有効化する
            Context.GetComponent<EnemyStanGaugeSwitch>().Enable();
        }
    }


    /// <summary>
    /// ドラゴンゲームクリア状態処理
    /// </summary>
    private class GAMECLEAR : StateMachine<DragonController, DragonState>.BaseState
    {
        override protected internal void Enter()
        {
            //敵移動コンポーネントを有効化
            Context.GetComponent<EnemyRun>().enabled = true;
        }
    }
}
