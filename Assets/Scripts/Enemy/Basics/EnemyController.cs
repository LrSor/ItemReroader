//=============================================================================
//
//  敵制御用コンポーネント [EnemyController.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　4月25日
//														 更新日　5月23日
//=============================================================================
using UnityEngine;


/// <summary>
/// 敵制御用コンポーネント
/// </summary>
[RequireComponent(typeof(EnemyRun), typeof(EnemyHit), typeof(EnemyAttack))]
public class EnemyController : MonoBehaviour
{
    /// <summary>
    /// 敵の状態
    /// </summary>
    private enum ENEMYSTATE
    {
        IDLE,
        RUN,
        ATTACK,
        HIT,
        STAN,
    }


    //敵の状態管理用ステートマシン
    StateMachine<EnemyController, ENEMYSTATE> _stateMachine;


    /// <summary>
    /// 起動時処理
    /// </summary>
    void Awake()
    {
        //ステートマシン初期化
        _stateMachine = new StateMachine<EnemyController, ENEMYSTATE>(this);


        //ステートマシンに状態遷移追加
        _stateMachine.AddTransition<ENEMYSTATE_RUN, ENEMYSTATE_HIT>(ENEMYSTATE.HIT);
        _stateMachine.AddTransition<ENEMYSTATE_RUN, ENEMYSTATE_ATTACK>(ENEMYSTATE.ATTACK);
        _stateMachine.AddTransition<ENEMYSTATE_ATTACK, ENEMYSTATE_RUN>(ENEMYSTATE.RUN);
        _stateMachine.AddTransition<ENEMYSTATE_HIT, ENEMYSTATE_RUN>(ENEMYSTATE.RUN);
        _stateMachine.AddTransition<ENEMYSTATE_HIT, ENEMYSTATE_HIT>(ENEMYSTATE.HIT);
        _stateMachine.AddTransition<ENEMYSTATE_HIT, ENEMYSTATE_STAN>(ENEMYSTATE.STAN);
        _stateMachine.AddTransition<ENEMYSTATE_STAN, ENEMYSTATE_RUN>(ENEMYSTATE.RUN);


        //ステートマシン初期状態設定
        _stateMachine.SetStartState<ENEMYSTATE_RUN>();


        //攻撃を受けた時のリアクションを設定する
        GetComponent<EnemyBeAttacked>()?.SetReaction(BeAttacked);
        GetComponent<EnemyAttackCallBack>()?.SetOnAttackEnd(() => GetComponent<EnemyAttack>().AttackEnds());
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
    /// <param name="collider"></param>
    private void OnTriggerEnter(Collider collider)
    {
        //プレイヤーと接触したら攻撃状態に遷移
        if (collider.gameObject.CompareTag("Player"))
        {
            _stateMachine.SendEvent(ENEMYSTATE.ATTACK);
        }
    }


    /// <summary>
    /// 被攻撃時処理
    /// </summary>
    /// <param name="parameter"> アイテムのパラーメーター</param>
    public void BeAttacked(ItemParameter parameter)
    {
        //ノックバック処理
        GetComponent<EnemyHit>().KnockBack(parameter.KnockBackForce);


        //スタン値処理
        GetComponent<EnemyStan>().AddStanValue(parameter.StanValue);
        

        //アイテムの効果を与える
        foreach(var effect in parameter.ItemEffects)
        {
            effect.AffectTarget(gameObject);
        }
        

        //被攻撃状態に遷移
        _stateMachine.SendEvent(ENEMYSTATE.HIT);
    }


    /// <summary>
    /// 敵移動状態
    /// </summary>
    private class ENEMYSTATE_RUN : StateMachine<EnemyController, ENEMYSTATE>.BaseState
    {
        override protected internal void Enter()
        {
            //移動アニメーションを開始
            Context.GetComponent<Animator>().Play("Enemy_Run");


            //敵移動コンポーネントを有効化
            Context.GetComponent<EnemyRun>().enabled = true;
        }


        protected internal override void Exit()
        {
            //敵移動コンポーネントを無効化
            Context.GetComponent<EnemyRun>().enabled = false;
        }
    }


    /// <summary>
    /// 敵被弾状態
    /// </summary>
    private class ENEMYSTATE_HIT : StateMachine<EnemyController, ENEMYSTATE>.BaseState
    {
        //敵攻撃
        EnemyHit _hit;


        protected internal override void Enter()
        {
            //敵被弾アニメーションを再生する
            Context.GetComponent<Animator>().Play("Enemy_Hurt", 0, 0);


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
                    StateMachine.SendEvent(ENEMYSTATE.STAN);


                //スタン値がたまっていなかったら移動状態に遷移させる
                else
                    StateMachine.SendEvent(ENEMYSTATE.RUN);
            }
        }
    }


    /// <summary>
    /// 敵スタン状態
    /// </summary>
    private class ENEMYSTATE_STAN : StateMachine<EnemyController, ENEMYSTATE>.BaseState
    {
        //敵スタンコンポーネント
        EnemyStan _stan;


        protected internal override void Enter()
        {
            //敵スタンアニメーションを再生する
            Context.GetComponent<Animator>().Play("Enemy_Stan");


            //敵スタンコンポーネントを格納する
            _stan = Context.GetComponent<EnemyStan>();
        }


        protected internal override void Update()
        {
            //スタンが終わったら移動状態に遷移する
            if (!_stan.IsStan) StateMachine.SendEvent(ENEMYSTATE.RUN);
        }
    }


    /// <summary>
    /// 敵攻撃状態
    /// </summary>
    private class ENEMYSTATE_ATTACK : StateMachine<EnemyController, ENEMYSTATE>.BaseState
    {
        //敵攻撃コンポーネント
        private EnemyAttack _enemyAttack;


        override protected internal void Enter()
        {
            //敵攻撃アニメーション再生
            Context.GetComponent<Animator>().Play("Enemy_Attack");


            //敵攻撃コンポーネントを格納し有効化する
            _enemyAttack = Context.GetComponent<EnemyAttack>();
            _enemyAttack.enabled = true;
        }


        protected internal override void Update()
        {
            //敵の攻撃が終了したら移動状態に遷移する
            if (_enemyAttack.IsArrived) StateMachine.SendEvent(ENEMYSTATE.RUN);
        }


        protected internal override void Exit()
        {
            //敵攻撃コンポーネントを無効化する
            _enemyAttack.enabled = false;
        }
    }
}
