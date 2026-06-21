//=============================================================================
//
//  スタンゲージ制御用コンポーネント [StanGaugeController.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月19日
//														 更新日　5月19日
//=============================================================================
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// スタンゲージ制御用コンポーネント
/// </summary>
public class StanGaugeController : MonoBehaviour
{
    //敵スタンコンポーネント
    [SerializeField] private EnemyStan _enemyStan;


    //スライダーコンポーネント
    private Slider _slider;


    /// <summary>
    /// 起動時処理
    /// </summary>
    void Start()
    {
        //対象となる敵スタンコンポーネントがなかったら無効化して終了
        if (!_enemyStan)
        {
            enabled = false;
            return;
        }


        //スライダーのコンポーネントを格納する
        _slider = GetComponent<Slider>();


        //スライダーの設定
        _slider.maxValue = _enemyStan.MaxStanValue;
        _slider.value= _enemyStan.CurrentStanValue;
    }


    /// <summary>
    /// 遅延更新処理
    /// </summary>
    void LateUpdate()
    {
        //スライダーのvalueを敵スタンコンポーネントのスタン値と同期させる
        _slider.value = _enemyStan.CurrentStanValue;
    }
}
