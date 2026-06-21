//=============================================================================
//
//  火の玉制御用コンポーネント  [FireBallController.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　7月3日
//														 更新日　7月3日
//=============================================================================
using UnityEngine;


/// <summary>
/// 火の玉制御用コンポーネント
/// </summary>
public class FireBallController : MonoBehaviour
{
    [SerializeField] private float _angleOffset = 50.0f;

    //移動速度
    private float _speed = 1.0f;

    private Vector3 _velocity = Vector3.zero;


    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        Vector3 newPosition = transform.position;
        newPosition += _speed * Time.deltaTime * _velocity;
        transform.position = newPosition;
    }


    /// <summary>
    /// 衝突処理
    /// </summary>
    /// <param name="other">衝突対象</param>
    private void OnTriggerEnter(Collider other)
    {
        //衝突したのがプレイヤーだったら処理を実行する
        if(other.CompareTag("Player"))
        {
            //ItemGridコンポーネントを取得してアイテムに火をつける
            FindAnyObjectByType<ItemGrid>()?.SetTrueRandomFire();


            //自身を破壊する
            Destroy(gameObject);
        }
    }


    /// <summary>
    /// スピードを設定する
    /// </summary>
    /// <param name="speed"></param>
    public void SetFireBallInfo(float speed, GameObject target)
    {
        _speed = speed;

        _velocity = (target.transform.position - transform.position).normalized;


        Vector3 newAngle = transform.eulerAngles;
        newAngle.z += Mathf.Atan2(_velocity.y, _velocity.x) * Mathf.Rad2Deg;
        transform.eulerAngles = newAngle;
    }
}
