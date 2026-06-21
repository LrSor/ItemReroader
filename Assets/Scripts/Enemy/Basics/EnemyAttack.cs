//=============================================================================
//
//  敵攻撃処理 [EnemyAttack.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月12日
//														 更新日　5月12日
//=============================================================================
using UnityEngine;


/// <summary>
/// 敵攻撃処理
/// </summary>
public class EnemyAttack : MonoBehaviour
{
    //後退速度
    [SerializeField, Min(0.0f)] private float _speed = 1.0f;


    //攻撃判定オブジェクト
    [SerializeField] GameObject _attackCollision;


    //初期座標(X座標のみ)
    private float _startPosition;


    /// <summary>
    /// 初期座標(X座標のみ)に到着したかどうか
    /// </summary>
    public bool IsArrived { get { return _startPosition >= transform.position.x; } }


    //攻撃モーション中かどうか
    private bool _isAttacked = false;


    /// <summary>
    /// スタート処理
    /// </summary>
    void Start()
    {
        //初期位置の取得
        _startPosition = transform.position.x;


        //このコンポーネントは無効化しておく
        enabled = false;
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        //攻撃モーション中だったら終了
        if (!_isAttacked) return;

        //1秒間に _speed の値分移動
        Vector3 newPosition = transform.position;
        newPosition.x += -_speed * Time.deltaTime;


        //初期座標(Xのみ)についたらコンポーネントを無効化する
        if (newPosition.x <= _startPosition)
        {
            //ポジションを初期座標(Xのみ)に補正する
            newPosition.x = _startPosition;


            //攻撃モーション終了フラグを折っておく
            _isAttacked = false;


            //コンポーネントを無効化する
            enabled = false;
        }


        //ポジションを更新する
        transform.position = newPosition;
    }


    /// <summary>
    /// 攻撃モーション終了フラグを立たせる
    /// </summary>
    public void AttackEnds()
    {
        //攻撃終了フラグを立たせる
        _isAttacked = true;


        //コンポーネントを有効化する
        enabled = true;
    }


    /// <summary>
    /// 攻撃開始処理
    /// </summary>
    public void Attack()
    {
        //攻撃終了フラグを折る
        _isAttacked = false;


        //攻撃判定オブジェクトを有効化する
        _attackCollision.SetActive(true);
    }
}
