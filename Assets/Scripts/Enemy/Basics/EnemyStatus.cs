//=============================================================================
//
//  敵のステータスコンポーネント [EnemyStatus.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月23日
//														 更新日　5月23日
//=============================================================================
using UnityEngine;


/// <summary>
/// 敵のステータスコンポーネント
/// </summary>
public class EnemyStatus : MonoBehaviour
{
    //ステータスのデータ
    [SerializeField] private  EnemyStatusParameter _parameter;


    //各ステータスのコンポーネント
    EnemyStan _enemyStan;
    EnemySlowDown _enemySlowDown;


    /// <summary>
    /// スタンのパラメーター
    /// </summary>
   public EnemyStatusParameter.StanParameters StanParameters { get => _parameter ? _parameter.StanParameter : new(); }


    /// <summary>
    /// スタン値の最大値
    /// </summary>
    public float MaxStanValue { get => _parameter?.MaxStanValue ?? 0.0f; }


    /// <summary>
    /// 現在のスタン値
    /// </summary>
    public float StanValue { get => _enemyStan?.CurrentStanValue ?? 0.0f; }


    /// <summary>
    /// スタン状態かどうか
    /// </summary>
    public bool IsStan { get => _enemyStan?.IsStan ?? false; }


    /// <summary>
    /// 敵の移動速度
    /// </summary>
    public float MoveSpeed { get => _parameter?.MoveSpeed ?? 1.0f; }


    /// <summary>
    /// 硬直時間
    /// </summary>
    public float Sitffines { get => _parameter?.Sitffness ?? 1.0f; }
   

    /// <summary>
    /// スピードに影響を与える
    /// 範囲は 0.0f～1.0f
    /// </summary>
    public float SlowDownMagnification{ get => _enemySlowDown?.SlowDownMagnification ?? 1.0f; }


    /// <summary>
    ///  鞄の重さを無視するかどうか
    /// </summary>
    public bool IgnoreBagWeight { get; set; } = false;


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //各ステータスのコンポーネントを格納する
        _enemyStan = GetComponent<EnemyStan>();
        _enemySlowDown = GetComponent<EnemySlowDown>();
    }
}
