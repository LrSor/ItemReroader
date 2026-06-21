//=============================================================================
//
//  敵のステータスのパラメーター [EnemyParameter.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月23日
//														 更新日　5月23日
//=============================================================================
using System;
using UnityEngine;


/// <summary>
/// 敵のステータスのパラメーター
/// </summary>
[CreateAssetMenu(fileName = "EnemyStatusParameter", menuName = "Scriptable Objects/EnemyStatusParameter")]
public class EnemyStatusParameter : ScriptableObject
{
    #region StanParameter


    [Serializable]
    public class StanParameters
    {
        public float MaxStanValue { get => _maxStanValue; }
        [SerializeField] private float _maxStanValue = 1.0f;

        public float InitStanValue { get => _initStanValue; }
        [SerializeField] private float _initStanValue = 0.0f;

        public float StanTime { get => _stanTime; }
        [SerializeField] private float _stanTime = 1.0f;
    }


    /// <summary>
    /// スタン関連のパラメーター
    /// </summary>
    public StanParameters StanParameter { get => _stanParameter; }
    [Header("スタン関連"), SerializeField] private StanParameters _stanParameter = new();


    /// <summary>
    /// スタン最大値
    /// </summary>
    public float MaxStanValue { get => _stanParameter.MaxStanValue; }


    /// <summary>
    /// スタン初期値
    /// </summary>
    public float InitStanValue { get => _stanParameter.InitStanValue; }


    /// <summary>
    /// スタン時間
    /// </summary>
    public float StanTime { get => _stanParameter.StanTime; }


    #endregion 

    /// <summary>
    /// 移動速度
    /// </summary>
    public float MoveSpeed { get => _moveSpeed; }
    [Header("移動速度"), SerializeField] private float _moveSpeed = 1.0f;


    /// <summary>
    /// 硬直時間
    /// </summary>
    public float Sitffness { get => _sitffness; }
    [Header("硬直時間"), SerializeField] private float _sitffness = 1.0f;
}
