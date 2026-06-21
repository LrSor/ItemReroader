//=============================================================================
//
//  敵被弾時処理 [EnemyHit.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月12日
//														 更新日　5月12日
//=============================================================================
using UnityEngine;


/// <summary>
/// 敵被弾時処理
/// </summary>
public class EnemyHit : MonoBehaviour
{
    //硬直時間
    private float _sitffnessTime = 1.0f; 


    //ヒットエフェクト
    [SerializeField] private GameObject _hitEffect; 


    //エフェクト発生場所
    [SerializeField] private GameObject _hitEffectGenerator; 


    //SE
    [Header("被ダメージ効果音")]
    [SerializeField] private AudioClip DamageSound;

    AudioSource audioSource;

    /// <summary>
    /// 硬直が終了したかどうか
    /// </summary>
    public bool IsSitffness { get { return _isSitffness; } }
    private bool _isSitffness = false;


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //EnemyStatusコンポーネントを取得する
        var enemyStatus = GetComponent<EnemyStatus>();


        //硬直時間を設定する
        _sitffnessTime = enemyStatus ? enemyStatus.Sitffines : _sitffnessTime;


        //コンポーネントを無効化する(更新処理がないため)
        enabled = false;
        audioSource = GetComponent<AudioSource>();
    }


    /// <summary>
    /// ノックバック処理
    /// 引数：ノックバックの強さ(マイナスは何もせず終了)
    /// </summary>
    /// <param name="force"> ノックバックの強さ</param>
    public void KnockBack(float force = 1.0f)
    {
        audioSource?.PlayOneShot(DamageSound);

        //ノックバックの強さがマイナスだったら終了
        if (force < 0) return;


        //ノックバック処理
        GetComponent<Rigidbody>().AddForce(-transform.right * force, ForceMode.VelocityChange);


        //ヒットエフェクト複製
        GameObject hitEffect = Instantiate(_hitEffect);
        //hitEffect.transform.SetParent(transform, false);


        //エフェクト発生場所の設定
        hitEffect.transform.position = _hitEffectGenerator.transform.position;


        //硬直処理
        _isSitffness = true;
        CancelInvoke();
        Invoke("ReturnedFromSitffness", _sitffnessTime);
    }


    /// <summary>
    /// 硬直フラグを折る
    /// </summary>
    private void ReturnedFromSitffness()
    {
        _isSitffness = false;
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
    }
}
