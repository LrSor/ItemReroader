//=============================================================================
//
//  [EnemyStanGaugeSwitch.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　9月20日
//														 更新日　9月20日
//=============================================================================
using UnityEngine;



/// <summary>
/// スタンゲージのアクティブ操作
/// </summary>
public class EnemyStanGaugeSwitch : MonoBehaviour
{
    //スタンゲージ
    [SerializeField] GameObject _stanGauge;




    /// <summary>
    /// スタンゲージ有効化
    /// </summary>
    public void Enable()
    {
        _stanGauge.SetActive(true);
    }




    /// <summary>
    /// スタンゲージ無効化
    /// </summary>
    public void Disable ()
    {
        _stanGauge.SetActive(false);
    }
}
