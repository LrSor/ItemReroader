//=============================================================================
//
//  敵ダウン状態処理コンポーネント [EnemyDown.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　7月7日
//														 更新日　7月9日
//=============================================================================
using DG.Tweening;
using UnityEngine;


/// <summary>
/// 敵ダウン状態処理コンポーネント
/// </summary>
public class EnemyDown : MonoBehaviour
{
    //初期位置
    [SerializeField] private GameObject _startPosition;


    //吹っ飛びの戻る位置
    [SerializeField] private GameObject _returnPosition;


    //吹っ飛びの戻る角度
    [SerializeField] private float _angle;


    //元のlinearDampingの値
    private float _oldLinearDamping;


    //1フレーム前のlinearVelocityの値
    private Vector2 _oldLinearVelocity = Vector2.zero;


    //Rigidbody格納用変数
    private Rigidbody _rigidbody;


    /// <summary>
    /// 初期位置に到達したかどうか
    /// </summary>
    public bool IsArrived { get { return _startPosition.transform.position.x >= transform.position.x; } }

    /// <summary>
    /// linearVelocityの値が静止したかどうか
    /// </summary>
    public bool IsStillness { get => !_rigidbody.useGravity; }


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //Rigidbodyコンポーネント取得
        _rigidbody = GetComponent<Rigidbody>();


        //コンポーネントを無効化しておく
        enabled = false;
    }


    /// <summary>
    /// 物理更新処理
    /// </summary>
    private void FixedUpdate()
    {
        //linearVelocity.yの値が前回のフレームから
        //変わっていなかったら(静止していたら)コンポーネントを無効化する
        if (_rigidbody.linearVelocity.y == _oldLinearVelocity.y)
        {
            //重力を無効化する
            _rigidbody.useGravity = false;


            //positionのx以外物理で動かないようにする
            _rigidbody.constraints = RigidbodyConstraints.FreezeAll & ~RigidbodyConstraints.FreezePositionX;


            //コンポーネントを無効化する
            enabled = false;
        }
        else
        {
            //現在のlinearVelocity.yの値を格納する
            _oldLinearVelocity.y = _rigidbody.linearVelocity.y;
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        //コンポーネントが有効ではなかったら終了
        if (!enabled) return;

        Vector3 newVelocity = _rigidbody.linearVelocity;
        newVelocity.x = 0.0f;

        _rigidbody.linearVelocity = newVelocity;

        //空気抵抗を元に戻す
        _rigidbody.linearDamping = _oldLinearDamping;
    }


    /// <summary>
    /// ダウン処理開始
    /// </summary>
    public void Down()
    {
        //Rigidbodyコンポーネントが取得出来ていなかったら終了
        if (!_rigidbody) return;


        //重力を有効化する
        _rigidbody.useGravity = true;


        //現在のlinearDampingの値を格納する
        _oldLinearDamping = _rigidbody.linearDamping;


        //linearDampingの値を0.0fにする(空気抵抗を考慮しないようにする)
        _rigidbody.linearDamping = 0.0f;


        // 射出角をラジアンに変換
        float rad = _angle * Mathf.PI / 180;


        //水平方向の目的地までの距離を求める
        float x = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(_returnPosition.transform.position.x, _returnPosition.transform.position.z)
            );


        //鉛直方向の目的地までの距離を求める
        float y = transform.position.y - _returnPosition.transform.position.y;


        //目的地へのベクトルを求める
        Vector3 vec = _returnPosition.transform.position - transform.position;


        //初速度を求める
        float speed = Mathf.Sqrt(-Physics.gravity.y * Mathf.Pow(x, 2) / (2 * Mathf.Pow(Mathf.Cos(rad), 2) * (x * Mathf.Tan(rad) + y)));


        //各軸のVelocityを求める
        Vector3 vel = float.IsNaN(speed) ? Vector3.zero : new Vector3(vec.x, x * Mathf.Tan(rad), vec.z).normalized * speed;


        //Velocityの方向にオブジェクトを射出する
        _rigidbody.AddForce(vel, ForceMode.Impulse);


        //positionのxとyのみ物理を考慮するようにする
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;


        //linearVelocity.yの値を0.0f以外にする
        //Rigidbodyが更新されないと値が変更されないため
        _oldLinearVelocity.y = 0.1f;


        //linearVelocity.xの値を0.1f秒後に取得して
        //コンポーネントを有効化する
        DOVirtual.DelayedCall(0.1f, () =>
        {
            _oldLinearVelocity.x = _rigidbody.linearVelocity.x;
            enabled = true;
        });
    }
    
    
    /// <summary>
    /// ダウン処理開始
    /// </summary>
    public void Down(Vector3 targetPosition)
    {
        //Rigidbodyコンポーネントが取得出来ていなかったら終了
        if (!_rigidbody) return;


        //重力を有効化する
        _rigidbody.useGravity = true;


        //現在のlinearDampingの値を格納する
        _oldLinearDamping = _rigidbody.linearDamping;


        //linearDampingの値を0.0fにする(空気抵抗を考慮しないようにする)
        _rigidbody.linearDamping = 0.0f;


        // 射出角をラジアンに変換
        float rad = _angle * Mathf.PI / 180;


        //水平方向の目的地までの距離を求める
        float x = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(targetPosition.x, targetPosition.z)
            );


        //鉛直方向の目的地までの距離を求める
        float y = transform.position.y - targetPosition.y;


        //目的地へのベクトルを求める
        Vector3 vec = targetPosition - transform.position;


        //初速度を求める
        float speed = Mathf.Sqrt(-Physics.gravity.y * Mathf.Pow(x, 2) / (2 * Mathf.Pow(Mathf.Cos(rad), 2) * (x * Mathf.Tan(rad) + y)));


        //各軸のVelocityを求める
        Vector3 vel = float.IsNaN(speed) ? Vector3.zero : new Vector3(vec.x, x * Mathf.Tan(rad), vec.z).normalized * speed;


        //Velocityの方向にオブジェクトを射出する
        _rigidbody.AddForce(vel, ForceMode.Impulse);


        //positionのxとyのみ物理を考慮するようにする
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;


        //linearVelocity.yの値を0.0f以外にする
        //Rigidbodyが更新されないと値が変更されないため
        _oldLinearVelocity.y = 0.1f;


        //linearVelocity.xの値を0.1f秒後に取得して
        //コンポーネントを有効化する
        DOVirtual.DelayedCall(0.1f, () =>
        {
            _oldLinearVelocity.x = _rigidbody.linearVelocity.x;
            enabled = true;
        });
    }


    private float GetInitialVelocity()
    {
        float k = _rigidbody.linearDamping;
        float g = Physics.gravity.y;
        float m = _rigidbody.mass;
        float dy = transform.position.y - _returnPosition.transform.position.y;
        float r = _angle * Mathf.Deg2Rad;
        float l = Vector3.Distance(_returnPosition.transform.position, transform.position);

        float A = -m / k * g;
        float B = -k / m;
        float C = g;
        float D = k / m * dy + Mathf.Tan(r) * k / m * l + m / k * g;
        float T = -D / C - 1.0f / B * GetLambertW(A * B / C * Mathf.Exp(-B * D / C));

        return k * l / m / (1.0f - Mathf.Exp(-k / m * T)) / Mathf.Cos(r);
    }


    private float GetLambertW(float x)
    {
        return PrecLambertW(x, DesyLambertW(x));
    }


    private float PrecLambertW(float x, float initial)
    {
        const float Prec = 0.00000001f;
        const int Iteration = 100;

        float w = initial;

        for (int i = 0; i < Iteration; i++)
        {
            float wTimesExpW = w * Mathf.Exp(x);
            float wPlusOneTimesExp = (w + 1) * Mathf.Exp(x);

            if (Prec > Mathf.Abs((x - wTimesExpW) / wPlusOneTimesExp))
                break;
            w = w - (wTimesExpW - x) / (wPlusOneTimesExp - (w + 2) * (wTimesExpW - x) / (2.0f * w + 2.0f));
        }

        return w;
    }


    private float DesyLambertW(float x)
    {
        if (x <= 500.0f) 
        {
            float lx1 = Mathf.Log(x + 1.0f);
            Debug.Log(lx1);
            return 0.665f * (1.0f + 0.0195f * lx1) * lx1 + 0.04f;
        }
        Debug.Log("ab");

        return Mathf.Log(x - 4.0f) - (1.0f - 1.0f / Mathf.Log(x)) * Mathf.Log(Mathf.Log(x));
    }
}
