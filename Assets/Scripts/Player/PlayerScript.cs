using DG.Tweening;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [Header("メインカメラ")]
    [SerializeField] private Camera MainCamera;

    [Header("インベントリコントローラー")]
    [SerializeField] InventoryController inventoryController;

    [Header("プレイヤーの体力")]
    [SerializeField] private int Hp = 3;

    private static int currentHp = 0;

    //[Header("プレイヤーの現在のスピード")]
    //[SerializeField]
    private float CurrentPlayerSpeed = 0.0f;

    [Header("プレイヤーのスピード")]
    [SerializeField] private float PlayerSpeed = 1.0f;

    private static float _playerSpeedOffset = 0.0f;

    [Header("プレイヤーのスピードの最大減少率")]
    [SerializeField, Range(0.0f, 1.0f)] private float _maxDecreaseRate = 0.0f;


    [Header("メインインベントリ")]
    [SerializeField] private GameObject MainInventry;

    private ItemGrid ItemGridScript;

    [SerializeField] private GameObject _pokapoka;
    [SerializeField] private float _rumbleTime = 3.0f;

    [SerializeField] private DamageEffect DamageEffectScript;

    [Header("クリア後のプレイヤーのスピード")]
    [SerializeField] private float ClearPlayerSpeed = 0.03f;

    private int ItemCount = 0;   //持っているアイテムの数

    private Animator anim;  //アニメーター

    private bool Dead = false;      //死亡フラグ

    private bool GameClear = false;     //クリアフラグ

    public bool IsRumble { get => _isRumble; }
    private bool _isRumble = false;

    private bool SceneChange = false;   //シーン遷移フラグ
    


    public static PlayerScript instance;
    public float CurrentSpeedRatio { get => _currentSpeedRatio; }
    private float _currentSpeedRatio = 1.0f;

    private IgnoreBagWeight _ignoreBagWeight = null;

    private bool GameClearMove = false;     //ゲームクリア後の移動フラグ
    float GoalPosX = 15.7f;     //ゴールのX座標

    //SE
    [Header("被ダメージ効果音")]
    [SerializeField] private AudioClip DamageSound;


    AudioSource audioSource;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        //else
        //{
        //    Destroy(this.gameObject);
        //}

        if (currentHp <= 0)
        {
            currentHp = Hp;
        }

        PlayerSpeed += _playerSpeedOffset;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //60FPS固定
        Application.targetFrameRate = 60;

        //PlayerSpeed = CurrentPlayerSpeed;

        //GameObject player = GameObject.Find("Wizard");
        anim = gameObject.GetComponent<Animator>();

        ItemGridScript = MainInventry.GetComponent<ItemGrid>();

        //DamageEffectScript =gameObject.GetComponent<DamageEffect>();

        _ignoreBagWeight = GetComponent<IgnoreBagWeight>();

        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(TutorialDisplay.instance != null)
        {
            //チュートリアル中は動かない
            if (TutorialDisplay.instance.GetTutoorialStop() || !CountDownText.instance.GetGameStart())
            {
                //アニメーション停止
                //anim.SetFloat("AnimSpeed", 0.0f);
                CurrentPlayerSpeed = 0.0f;
            }
            else
            {
                PlayerMove();
            }
        }
        else
        {
            //カウントダウンが終わったら動く
            if (CountDownText.instance.GetGameStart())
            {
                PlayerMove();
            }
            
        }

        
    }

    private void PlayerMove()
    {
        //アニメーション再開
        anim.SetFloat("AnimSpeed", 1.0f);

        if (Time.timeScale == 0f)
        {
            return;
        }


        //Debug.Log(Second);


        Vector3 pos = transform.position;

        //クリアしていないなら
        if (!GameClear)
        {
            if (_isRumble) return;


            //インベントリにあるアイテムの数をカウント
            ItemCount = ItemGridScript.GetOccupySize();

            //Rigidbody PlayerRb = gameObject.GetComponent<Rigidbody>();
            //PlayerRb.AddForce(transform.right * ItemCount * -Speed);

            //Debug.Log(ItemCount);

            if (!Dead)
            {
                

                ////移動
                //pos.x += PlayerSpeed;

                //アイテムを持っているならその数分後退する
                //if (ItemCount > 0)
                {
                    CurrentPlayerSpeed = PlayerSpeed * Time.deltaTime;

                    //インベントリにあるアイテムの数をカウント
                    ItemCount = ItemGridScript.GetOccupySize();
                    float progress = Mathf.Clamp01((float)ItemCount / (float)ItemGridScript.GridSize);

                    if (_ignoreBagWeight ? _ignoreBagWeight.IsIgnoring : false)
                    {
                        _currentSpeedRatio = 1.0f;
                    }
                    else
                    {
                        _currentSpeedRatio = 1.0f - _maxDecreaseRate * progress;
                        CurrentPlayerSpeed *= _currentSpeedRatio;
                    }
                }

                //画面外に行かないようにする
                if (transform.position.x > 9)
                {
                    pos.x = 9;
                }


            }

            if (currentHp <= 0)
            {
                anim.SetBool("bDead", true);
                currentHp = 0;
                Dead = true;
            }
           

            if (Dead)
            {
                pos.y = 2.63f;

                CurrentPlayerSpeed = 0.0f;
                _currentSpeedRatio = 0.0f;
                Invoke("SetSceneChangeTrue", 2.0f);

                //SetSceneChangeTrue();
            }
        }


        //クリアしたなら移動
        if (GameClear)
        {
           

            //カメラ移動
            Vector3 cameraPos = MainCamera.transform.position;

            if(cameraPos.x <= GoalPosX)
            {
                cameraPos.x += ClearPlayerSpeed;

               
            }

            if(cameraPos.x > GoalPosX)
            {
                cameraPos.x = GoalPosX;
                //カメラが一定位置まで行ったらプレイヤーも移動
                GameClearMove = true;
            }

            MainCamera.transform.position = cameraPos;

           
            if(GameClearMove)
            {
                //プレイヤー移動
                pos.x += ClearPlayerSpeed;
            }
         
          

            //背景停止
            CurrentPlayerSpeed = 0.0f;
            _currentSpeedRatio = 0.0f;
        }

        transform.position = pos;
    }


    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("ATTACK"))
        {
            if (GameClear) return;
            if (_isRumble) return;

            GameObject target = collision.transform.root.gameObject;

            target.SetActive(false);
            Animator animator = GetComponent<Animator>();
            animator.enabled = false;

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.enabled = false;
            
            _pokapoka.SetActive(true);

            var seq = DOTween.Sequence();
            seq.Append(DOVirtual.DelayedCall(
                    _rumbleTime * 0.3f,
                    () =>
                    {
                        PlayerDamage();


                        target.GetComponent<EnemyAttackCallBack>()?.OnAtttack();
                    },
                    false))
               .Append(DOVirtual.DelayedCall(
                    _rumbleTime * 0.4f,
                    () =>
                    {
                       target.SetActive(true);


                       target.GetComponent<EnemyAttackCallBack>()?.OnAtttackEnd();
                    },
                    false))
               .Append(DOVirtual.DelayedCall(
                    _rumbleTime * 0.3f,
                    () =>
                    {
                        animator.enabled = true;
                        spriteRenderer.enabled = true;

                        _pokapoka.SetActive(false);
                        _isRumble = false;
                    }));



            _isRumble = true;

            CurrentPlayerSpeed = 0.0f;
            _currentSpeedRatio = 0.0f;
        }

        if (collision.gameObject.CompareTag("GOAL"))
        {
            SceneChange = true;
        }
    }

    public void PlayerDamage()
    {
        if (!GameClear)
        {
            DamageEffectScript.Damaged();

            CameraShake.instance.CameraShaker();

            audioSource.PlayOneShot(DamageSound);

            inventoryController.AddHP(-1);

            currentHp -= 1;

            //anim.SetTrigger("tDamage");
        }
       
    }
    public void PlayerDamage_Inventory()
    {
        currentHp -= 1;

        //anim.SetTrigger("tDamage");

        DamageEffectScript.Damaged();

        CameraShake.instance.CameraShaker();
    }

    public  bool GetSceneChange()
    {
        return SceneChange;
    }

    private void SetSceneChangeTrue()
    {
        SceneChange = true;
    }

    public bool GetGameClear()
    {
        return GameClear;
    }

    public void SetGameClear()
    {
        GameClear = true;
        ItemGridScript.SaveProtection();

    }

    public float GetPlayerSpeed()
    {
        if (TutorialDisplay.instance && !TutorialDisplay.instance.IsCompleted) return 0.0f;

        return CurrentPlayerSpeed;
    }

    public static void AddHp()
    {
        ++currentHp;
    }


    public static void ResetValue()
    {
        currentHp = 0;
        _playerSpeedOffset = 0;
    }

    public bool GetDead()
    {
        return Dead;
    }

    public void PlusCurrentHp()
    {
        currentHp += 1;
    }

    public void SetGameClearMove(bool value)
    {
        GameClearMove = value;
    }
}
