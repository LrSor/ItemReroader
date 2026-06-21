//=============================================================================
//
//  火の玉発射用コンポーネント  [FireBallShot.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　7月3日
//														 更新日　7月3日
//=============================================================================
using DG.Tweening;
using UnityEngine;


/// <summary>
/// 火の玉発射用コンポーネント
/// </summary>
public class FireBallShot : MonoBehaviour
{
    /// <summary>
    /// 火の玉発射用コンポーネントの状態
    /// </summary>
    enum FireBallShotState
    {
        Stanby,
        Charge,
        Shot,
    }


    //発射間隔
    [SerializeField] private float _shotRate = 1.0f;


    //チャージ時間
    [SerializeField] private float _chargeTime = 1.0f;


    //時間計測用変数
    private float _time;


    //発射するオブジェクト
    [SerializeField] private GameObject _fireBallPrefab;


    [SerializeField] private GameObject _muzzle;


    [SerializeField] private GameObject _target;


    /// <summary>
    /// 発射可能かどうか
    /// </summary>
    public bool ReadyToShot { get => _time > _shotRate && !_fireBallObject; }


    /// <summary>
    /// 完了したかどうか
    /// </summary>
    public bool IsCompleted { get => _isCompleted; }
    private bool _isCompleted = false;


    //火の玉発射の状態管理用ステートマシン
    private StateMachine<FireBallShot, FireBallShotState> _stateMachine;


    //生成した火の玉のオブジェクト
    private GameObject _fireBallObject;


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //ステートマシン初期化
        _stateMachine = new(this);


        //ステートマシンに状態遷移を追加する
        _stateMachine.AddTransition<Stanby, Charge>(FireBallShotState.Charge);
        _stateMachine.AddTransition<Charge, Shot>(FireBallShotState.Shot);
        _stateMachine.AddTransition<Charge, Stanby>(FireBallShotState.Stanby);
        _stateMachine.AddTransition<Shot, Stanby>(FireBallShotState.Stanby);


        //ステートマシンに初期状態を設定する
        _stateMachine.SetStartState<Stanby>();
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        //ステートマシンを更新する
        _stateMachine.Update();
    }


    /// <summary>
    /// 火の玉発射
    /// </summary>
    public void ShotFireBall()
    {
        //発射可能だったら処理をする
        if (ReadyToShot && !_fireBallObject) 
        {
            //チャージ状態にする
            _stateMachine.SendEvent(FireBallShotState.Charge);


            //経過時間をリセットする
            _time = 0;


            //完了フラグを折る
            _isCompleted = false;
        }
    }


    /// <summary>
    /// 強制終了
    /// </summary>
    public void ForcedTermination()
    {
        if (_stateMachine.CurrentStateType != typeof(Stanby) && !_isCompleted) 
        {
            _stateMachine.SendEvent(FireBallShotState.Stanby);
            Destroy(_fireBallObject);
            _fireBallObject = null;
            _time = 0;
        }
    }


    /// <summary>
    /// 待機状態
    /// </summary>
    private class Stanby : StateMachine<FireBallShot,FireBallShotState>.BaseState
    {
        protected internal override void Update()
        {
            //経過時間を加算していく
            Context._time += Time.deltaTime;
        }
    }


    /// <summary>
    /// チャージ状態
    /// </summary>
    private class Charge : StateMachine<FireBallShot, FireBallShotState>.BaseState
    {
        protected internal override void Enter()
        {
            //火の玉を作成する
            Context._fireBallObject = Instantiate(Context._fireBallPrefab);
            Context._fireBallObject.transform.position = Context._muzzle.transform.position;

            //火の玉のスケールを取得する
            Vector3 fireBallScale = Context._fireBallObject.transform.localScale;


            //火の玉のスケールを小さくする
            Context._fireBallObject.transform.localScale *= 0.3f;


            //火の玉を親子付けする
            Context._fireBallObject.transform.SetParent(Context._muzzle.transform);


            //火の玉を徐々に大きくしていく
            //終了したら発射する
            Context._fireBallObject.transform.DOScale(
                fireBallScale,
                Context._chargeTime
                )
                .OnComplete(() =>
                {
                    StateMachine.SendEvent(FireBallShotState.Shot);
                });
        }
    }


    /// <summary>
    /// 発射状態
    /// </summary>
    private class Shot : StateMachine<FireBallShot, FireBallShotState>.BaseState
    {
        protected internal override void Enter()
        {
            //経過時間をリセットする
            Context._time = 0;


            //完了フラグを立てる
            Context._isCompleted = true;


            //火の玉の親子付けを解除する
            Context._fireBallObject.transform.SetParent(null);


            //火の玉のスピードを設定する
            Context._fireBallObject.GetComponent<FireBallController>()?.SetFireBallInfo(2.0f, Context._target);


            //タグを設定する
            Context._fireBallObject.tag = "FireBall";
        }

        protected internal override void Update()
        {
            //スタンバイ状態にする
            StateMachine.SendEvent(FireBallShotState.Stanby);
        }
    }
}
