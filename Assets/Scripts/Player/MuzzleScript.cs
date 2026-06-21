using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class MuzzleScript : MonoBehaviour
{
    [Header("剣オブジェクト")]
    [SerializeField] private GameObject SwordPrehub;

    [Header("剣の射出する角度")]
    [SerializeField] private float SwordThrowingAngle;


    [Header("鎌オブジェクト")]
    [SerializeField] private GameObject ScythePrehub;

    [Header("鎌の射出する角度")]
    [SerializeField] private float ScytheThrowingAngle;


    [Header("スラアクオブジェクト")]
    [SerializeField] private GameObject SuraPrehub;

    [Header("スラアクの射出する角度")]
    [SerializeField] private float SuraThrowingAngle;


    [Header("手裏剣オブジェクト")]
    [SerializeField] private GameObject SyurikenPrehub;

    [Header("手裏剣の射出する角度")]
    [SerializeField] private float SyurikenThrowingAngle;


    [Header("斧オブジェクト")]
    [SerializeField] private GameObject AxePrehub;

    [Header("斧の射出する角度")]
    [SerializeField] private float AxeThrowingAngle;


    [Header("銃オブジェクト")]
    [SerializeField] private GameObject LastPrehub;

    [Header("銃の射出する角度")]
    [SerializeField] private float LastThrowingAngle;


    [Header("鞭オブジェクト")]
    [SerializeField] private GameObject WhipPrehub;

    [Header("鞭の射出する角度")]
    [SerializeField] private float WhipThrowingAngle;


    [Header("バットオブジェクト")]
    [SerializeField] private GameObject BatPrehub;

    [Header("バットの射出する角度")]
    [SerializeField] private float BatThrowingAngle;


    [Header("人形オブジェクト")]
    [SerializeField] private GameObject EffigyPrehub;

    [Header("人形の射出する角度")]
    [SerializeField] private float EffigyThrowingAngle;


    [Header("弓オブジェクト")]
    [SerializeField] private GameObject BowPrehub;

    [Header("弓の射出する角度")]
    [SerializeField] private float BowThrowingAngle;


    [Header("パイプオブジェクト")]
    [SerializeField] private GameObject PipePrehub;

    [Header("パイプの射出する角度")]
    [SerializeField] private float PipeThrowingAngle;


    [Header("王冠オブジェクト")]
    [SerializeField] private GameObject CrownPrehub;

    [Header("王冠の射出する角度")]
    [SerializeField] private float CrownThrowingAngle;



    [Header("エネミーオブジェクト")]
    [SerializeField] private GameObject EnemyPrehub;

   

    private Animator anim;

    public static MuzzleScript instance;

    private bool Rotation;

    
    public enum ITEM_TYPE   //アイテムの種類
    {
       SPEAR,   //槍
       DAGGER,  //ダガー
       SYURIKEN,//手裏剣
       AXE,      //斧
       BAT,     //バット
       WHIP,    //鞭
       EFFIGY,  //人形
       BOW,     //弓
       KNIFE,    //葉切包丁
       EXCULLIBUR,     //エクスカリバー
       PIPE,    //笛
       CROWN    //王冠
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            //DontDestroyOnLoad(this.gameObject);
        }
        //else
        //{
        //    Destroy(this.gameObject);
        //}
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rotation = false;

        GameObject player = GameObject.Find("Player");
        anim = player.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //GameObject player = GameObject.Find("Wizard");

        //if (!Rotation)
        //{
        //    player.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
        //}
        //else
        //{
        //    player.transform.rotation = Quaternion.Euler(0.0f, 180.0f, 0.0f);
        //}

        //if (Rotation)
        //{
        //    Invoke(nameof(RotationReset), 1.0f);
        //}
    }

    //アイテムを放物線状に発射
    public void ThrowingShootItem(ITEM_TYPE type)
    {

        Rotation = true;
        anim.SetTrigger("tThrow");
        GameObject fireBall = FindAnyObjectByType<FireBallController>()?.gameObject;

        //剣
        if (type == ITEM_TYPE.SPEAR)
        {
            if (SwordPrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(SwordPrehub, this.transform.position, Quaternion.identity);


                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = SwordThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }

        //鎌
        if (type == ITEM_TYPE.DAGGER)
        {
            if (ScythePrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(ScythePrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = ScytheThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }

        //スラアク
        if (type == ITEM_TYPE.KNIFE)
        {
            if (SuraPrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(SuraPrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = SuraThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }


        //手裏剣
        if (type == ITEM_TYPE.SYURIKEN)
        {
            if (SyurikenPrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(SyurikenPrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = SyurikenThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }

        //斧
        if (type == ITEM_TYPE.AXE)
        {
            if (AxePrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(AxePrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = AxeThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }

        //銃
        if (type == ITEM_TYPE.EXCULLIBUR)
        {
            if (LastPrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(LastPrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = LastThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }

        //鞭
        if (type == ITEM_TYPE.WHIP)
        {
            if (WhipPrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(WhipPrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = WhipThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }

        //棍棒
        if (type == ITEM_TYPE.BAT)
        {
            if (BatPrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(BatPrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = BatThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }

        //人形
        if (type == ITEM_TYPE.EFFIGY)
        {
            if (EffigyPrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(EffigyPrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = EffigyThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }

        //弓
        if (type == ITEM_TYPE.BOW)
        {
            if (BowPrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(BowPrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = BowThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }

        //笛
        if (type == ITEM_TYPE.PIPE)
        {
            if (PipePrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(PipePrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = PipeThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }

        //王冠
        if (type == ITEM_TYPE.CROWN)
        {
            if (CrownPrehub != null && EnemyPrehub != null)
            {
                // Ballオブジェクトの生成
                GameObject ball = Instantiate(CrownPrehub, this.transform.position, Quaternion.identity);

                // 標的の座標
                Vector3 targetPosition = fireBall ? fireBall.transform.position : EnemyPrehub.transform.position;

                // 射出角度
                float angle = CrownThrowingAngle;

                // 射出速度を算出
                Vector3 velocity = CalculateVelocity(this.transform.position, targetPosition, angle);

                // 射出
                Rigidbody rid = ball.GetComponent<Rigidbody>();
                rid.AddForce(velocity * rid.mass, ForceMode.Impulse);


            }
            else
            {
                throw new System.Exception("射出するオブジェクトまたは標的のオブジェクトが未設定です。");
            }
        }


    }


    /// <summary>
    /// 標的に命中する射出速度の計算
    /// </summary>
    /// <param name="pointA">射出開始座標</param>
    /// <param name="pointB">標的の座標</param>
    /// <returns>射出速度</returns>
    private Vector3 CalculateVelocity(Vector3 pointA, Vector3 pointB, float angle)
    {
        // 射出角をラジアンに変換
        float rad = angle * Mathf.PI / 180;

        // 水平方向の距離x
        float x = Vector2.Distance(new Vector2(pointA.x, pointA.z), new Vector2(pointB.x, pointB.z));

        // 垂直方向の距離y
        float y = pointA.y - pointB.y;

        // 斜方投射の公式を初速度について解く
        float speed = Mathf.Sqrt(-Physics.gravity.y * Mathf.Pow(x, 2) / (2 * Mathf.Pow(Mathf.Cos(rad), 2) * (x * Mathf.Tan(rad) + y)));

        if (float.IsNaN(speed))
        {
            // 条件を満たす初速を算出できなければVector3.zeroを返す
            return Vector3.zero;
        }
        else
        {
            return (new Vector3(pointB.x - pointA.x, x * Mathf.Tan(rad), pointB.z - pointA.z).normalized * speed);
        }
    }

    private void RotationReset()
    {
        Rotation = false;
    }
}
