//=============================================================================
//
//  敵移動コンポーネント [EnemyRun.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月12日
//														 更新日　5月12日
//=============================================================================
using UnityEngine;



/// <summary>
/// 敵移動コンポーネント
/// </summary>
public class EnemyRun : MonoBehaviour
{
    //移動速度
    private float _speed = 1.0f;


    private float _speedMultiplier = 1.0f;


    //ステータスコンポーネント
    private EnemyStatus _enemyStatus;


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //ステータスコンポーネントを取得
        _enemyStatus = GetComponent<EnemyStatus>();


        //ステータスが存在したらステータスのスピードをセットする
        _speed = _enemyStatus ? _enemyStatus.MoveSpeed : _speed;
        

        //コンポーネントを無効化する
        enabled = false;
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        //新しいポジションを作成(ベースは現在地)
        Vector3 newPosition = transform.position;


        //1秒間に _speed の値分移動
        newPosition.x += _speed * _speedMultiplier * Time.deltaTime * (_enemyStatus ? _enemyStatus.SlowDownMagnification : 1.0f);


        //ポジションを更新
        transform.position = newPosition;
    }


    public void SetSpeedMultiplier(float mult)
    {
        _speedMultiplier = mult;
    }

    public void ResetSpeedMultiplier()
    {
        _speedMultiplier = 1.0f;
    }
}
