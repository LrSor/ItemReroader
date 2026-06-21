//=============================================================================
//
//  簡易有限状態機械 [StateMachine.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月3日
//														 更新日　6月2日
//=============================================================================
using System;
using System.Collections.Generic;


/// <summary>
/// ステートマシン
/// </summary>
/// <typeparam name="TContext"> 対象となるクラス</typeparam>
/// <typeparam name="TEvent"> イベントの型</typeparam>
public class StateMachine<TContext,TEvent>
{
    /// <summary>
    /// ステートマシンの状態
    /// </summary>
    private enum StateMachineState
    {
        IDLE,
        UPDATE,
        TRANSITION,
    }
    

    /// <summary>
    /// ステートの基底クラス
    /// </summary>
    public abstract class BaseState
    {
        /// <summary>
        /// 対象となるステートマシン
        /// </summary>
        public StateMachine<TContext, TEvent> StateMachine { get { return _stateMachine; } }
        private StateMachine<TContext, TEvent> _stateMachine;


        /// <summary>
        /// 対象となるクラス
        /// </summary>
        public TContext Context { get { return _context; } }
        private TContext _context;



        /// <summary>
        /// 再遷移可能かどうか
        /// </summary>
        virtual public bool ReTransition => true;



        /// <summary>
        /// その状態の重み
        /// </summary>
        virtual public byte Weight => 0;


        /// <summary>
        /// 対処のステートマシンとクラスを設定する
        /// </summary>
        /// <param name="stateMachine"></param>
        /// <param name="context"></param>
        protected internal void SetOwner(StateMachine<TContext,TEvent> stateMachine,TContext context)
        {
            _stateMachine = stateMachine;
            _context = context;
        }


        /// <summary>
        /// その状態になったときの処理
        /// </summary>
        protected internal virtual void Enter() { }


        /// <summary>
        /// 更新処理
        /// </summary>
        protected internal virtual void Update() { }


        /// <summary>
        /// その状態が終了するときの処理
        /// </summary>
        protected internal virtual void Exit() { }
    }


    /// <summary>
    /// ひとつ前のステート
    /// </summary>
    public Type OldState { get => _oldState; }
    private Type _oldState = null;
    

    //現在のステート
    private BaseState _currentState = null;
    
    
    //次のステート
    private BaseState _nextState = null;
    

    //対象のクラス
    private TContext _context;


    //起動しているかどうか
    private bool _isRunning = false;


    //イベントのリスト
    static Dictionary<Type, Dictionary<TEvent, Type>> _eventList = new();
    
    
    //現在稼働中のステートマシンの数(同じ種類)
    public uint Count { get { return _stateMachineCount; } }
    static uint _stateMachineCount = 0;


    /// <summary>
    /// 現在のステートのタイプを取得
    /// </summary>
    public Type CurrentStateType { get=>_currentState.GetType(); }


    //現在のステート
    private StateMachineState _state = StateMachineState.IDLE;


    /// <summary>
    /// コンストラクタ
    /// 引数：対象のクラス
    /// </summary>
    /// <param name="context"></param>
    public StateMachine(TContext context)
    {
        //コンテキストの設定
        _context = context;

        //稼働中のステートマシンの数を追加
        _stateMachineCount++;
    }


    /// <summary>
    /// デストラクタ
    /// </summary>
    ~StateMachine()
    { 
        //稼働中のステートマシンの数を減少させる
        _stateMachineCount--;


        //稼働中のステートマシンがなかったらイベントリストを解放する
        if (_stateMachineCount == 0)
        {
            _eventList.Clear();
        }
    }


    /// <summary>
    /// 初期ステートの設定
    /// </summary>
    /// <typeparam name="TState"></typeparam>
    public void SetStartState<TState>() where TState : BaseState, new()
    {
        //初期のステートを設定する
        _currentState = new TState();


        //ステートマシンとコンテキストを設定する
        _currentState.SetOwner(this, _context);
    }


    /// <summary>
    /// 初期化処理
    /// </summary>
    private void Init()
    {
        //初期のステートがなかったら終了
        if (_currentState == null) return;

        
        //初期のステートの初期化処理
        _currentState.Enter();


        //起動中フラグを立てる
        _isRunning = true;
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    public void Update()
    {
        //ステートマシンの状態がアイドル状態以外だったら終了(マルチスレッド対策)
        if (_state != StateMachineState.IDLE) return;


        //ステートマシンの状態をを更新状態にする
        _state = StateMachineState.UPDATE;


        //もし起動前だったら初期化処理
        if (!_isRunning) Init();


        //次の状態が存在していたら状態遷移
        if (_nextState != null)
        {
            //状態遷移
            ChangeState();
        }
        else
        {
            //次の状態が存在していなかったらステートの更新処理
            _currentState.Update();
        }


        //ステートマシンの状態をアイドル状態にする
        _state = StateMachineState.IDLE;
    }


    /// <summary>
    /// 状態遷移の追加
    /// </summary>
    /// <typeparam name="TCurrentState"> 現在のステート</typeparam>
    /// <typeparam name="TNextState"> 次のステート</typeparam>
    /// <param name="eventName"> イベントの名前</param>
    public void AddTransition<TCurrentState, TNextState>(TEvent eventName) where TCurrentState : BaseState where TNextState : BaseState
    {
        //TCurrentStateのタイプを取得する
        var stateType = typeof(TCurrentState);


        //イベントリストにTCurrentStateのタイプがあるかどうか調べる
        if (!_eventList.ContainsKey(stateType)) 
        {
            //無かったら追加
            _eventList.Add(stateType, new());
        }


        //TCurrentStateのタイプのイベントリストにeventNameのイベントが存在していなかったらイベントを追加
        if (!_eventList[stateType].ContainsKey(eventName)) 
        {
            //次のステートの情報を取得
            var nextStateType = typeof(TNextState);


            //イベントを追加
            _eventList[stateType].Add(eventName, nextStateType);


            //次のステートのTNextStateのタイプがなかったら追加
            if (!_eventList.ContainsKey(nextStateType))
            {
                _eventList.Add(nextStateType, new());
            }
        }
    }


    /// <summary>
    /// 状態遷移の削除
    /// </summary>
    /// <typeparam name="TCurrentState">現在のステート</typeparam>
    /// <typeparam name="TNextState">次のステート</typeparam>
    /// <param name="eventName">イベントの名前</param>
    public void RemoveTransition<TCurrentState, TNextState>(TEvent eventName) where TCurrentState : BaseState where TNextState : BaseState
    {
        //TCurrentStateのタイプを取得する
        var stateType = typeof(TCurrentState);


        //イベントリストにTCurrentStateのタイプがあるかどうか調べる
        if (!_eventList.ContainsKey(stateType))
        {
            //無かったら終了
            return;
        }


        //stateTypeのイベントリストを取得する
        var eventInstance = _eventList[stateType];


        //TCurrentStateのタイプのイベントリストにeventNameのイベントが存在していなかったらイベントを削除
        if (eventInstance.ContainsKey(eventName))
        {
            //遷移先の型のTypeを取得する
            Type nextStateType = typeof(TNextState);


            //イベントの遷移先が違かったら終了
            if (eventInstance[eventName] != nextStateType) return;


            //イベントを削除
            _eventList[stateType].Remove(eventName);
        }
    }


    /// <summary>
    /// イベントの送信
    /// </summary>
    /// <param name="eventName"></param>
    public void SendEvent(TEvent eventName)
    {
        //現在のステートのイベントリストを取得する
        Dictionary<TEvent, Type> eventList = _eventList[_currentState.GetType()];
        

        //イベントリストにeventNameがなかったら終了
        if (!eventList.ContainsKey(eventName)) return;


        //新しいステート
        BaseState newState;


        //次のステートが既に存在しているかどうかを調べる
        if (_nextState != null)
        {
            //存在していたらそのステートが再遷移可能かどうかを調べ、可能でなかったら終了
            if (!_nextState.ReTransition) return;


            //新しいステートの作成
            newState = (BaseState)Activator.CreateInstance(eventList[eventName]);


            //重みを調べ存在しているステートより重みが軽かったら終了
            if (newState.Weight < _nextState.Weight) return;
        }
        else
        {
            //存在していなかったら新しいステートの作成
            newState = (BaseState)Activator.CreateInstance(eventList[eventName]);
        }


        //次のステートに新しいステートをセットして初期化
        _nextState = newState;
        _nextState.SetOwner(this, _context);
    }


    /// <summary>
    /// Tstateが現在のステートと同じか確認する
    /// </summary>
    /// <typeparam name="TState">確かめたいステート</typeparam>
    /// <returns>同じかどうか</returns>
    public bool CompareState<TState>() where TState : BaseState
    {
        return typeof(TState) == _currentState.GetType();
    }


    /// <summary>
    /// 状態遷移
    /// </summary>
    private void ChangeState()
    {
        //次の状態が存在していなかったら終了
        if (_nextState == null) return;


        //ステートマシンの状態を状態遷移状態にする
        _state = StateMachineState.TRANSITION;


        //現在のステートの終了処理
        _currentState.Exit();


        //現在のステートを保存する
        _oldState = _currentState.GetType();


        //次のステートを現在のステートにする
        _currentState = _nextState;


        //現在のステートの初期化処理
        _currentState.Enter();


        //次のステートをnullにしておく
        _nextState = null;


        //ステートマシンの状態を更新状態にする
        _state = StateMachineState.UPDATE;
    }
}
