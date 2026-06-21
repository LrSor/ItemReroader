//=============================================================================
//
//  敵スタンコンポーネント [EnemyStan.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月19日
//														 更新日　5月19日
//=============================================================================
using DG.Tweening;
using UnityEngine;
using static EnemyStatusParameter;


/// <summary>
/// 敵スタンコンポーネント
/// </summary>
public class EnemyStan : MonoBehaviour
{
    //スタンのパラメータ
    private EnemyStatusParameter.StanParameters _stanParameters;


    /// <summary>
    /// 現在のスタン値
    /// </summary>
    public float CurrentStanValue { get { return _currentStanValue; } }
    private float _currentStanValue = 0.0f;


    /// <summary>
    /// スタン値の最大値
    /// </summary>
    public float MaxStanValue { get => _stanParameters?.MaxStanValue ?? 1.0f; }


    /// <summary>
    /// 敵スタンフラグ
    /// </summary>
    public bool IsStan {  get { return _isStan; } }
    private bool _isStan = false;


    /// <summary>
    /// スタンのパラメータをセットする
    /// </summary>
    private void Awake()
    {
        //EnemyStatusコンポーネントを取得する
        EnemyStatus enemyStatus = GetComponent<EnemyStatus>();


        //パラメータをセットする
        _stanParameters = enemyStatus ? enemyStatus.StanParameters : new();
        _currentStanValue = _stanParameters.InitStanValue;
    }


    /// <summary>
    /// スタン値を増加させる
    /// 引数：スタン値の加算値
    /// </summary>
    /// <param name="value"> スタン値の加算値</param>
    public void AddStanValue(float value)
    {
        //既にスタン状態だったら終了
        if (_isStan) return;


        //スタン値に加算値を加算し0～_maxValueの値の間に収める
        _currentStanValue = Mathf.Clamp(
            _currentStanValue + value,
            0, _stanParameters?.MaxStanValue ?? 1.0f
            );


        //現在のスタン値がスタン値の最大値に達していたらスタンフラグを立たせる
        if (_currentStanValue >= (_stanParameters?.MaxStanValue ?? 1.0f)) 
        {
            _isStan = true;
        }
    }


    /// <summary>
    /// スタンの処理を開始する
    /// </summary>
    public void Play()
    {
        //スタン処理
        DOTween.To(
            () => _currentStanValue,
            (value) => _currentStanValue = value,
            0.0f,
            _stanParameters?.StanTime ?? 1.0f
            )
            .SetEase(Ease.Linear)
            .OnComplete(() => _isStan = false)  //終了時にスタンフラグを折る
            .Play();
    }
}
