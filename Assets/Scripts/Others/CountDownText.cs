using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CountDownText : MonoBehaviour
{
    // -------------------------------------------------------
    /// <summary>
    /// ゲームステート.
    /// </summary>
    // -------------------------------------------------------
    public enum PlayState
    {
        None,
        Ready,
        Play,
        Finish,
    }

    [Header("現在のステート")]
    public PlayState CurrentState = PlayState.None;

    [Header("カウントダウン数")]
    [SerializeField] private int countStartTime = 5;

    [Header("カウントダウンテキスト")]
    [SerializeField] private TextMeshProUGUI countdownText;


    [Header("カウントダウン3")]
    [SerializeField] private GameObject Three;

    [Header("カウントダウン2")]
    [SerializeField] private GameObject Two;

    [Header("カウントダウン1")]
    [SerializeField] private GameObject One;

    [Header("GO")]
    [SerializeField] private GameObject Go;

    //[Header("黒背景")]
    //[SerializeField] private GameObject BlackImage;


    // カウントダウンの現在値.
    private float currentCountDown = 0;
    // ゲーム経過時間現在値.
    private float timer = 0;

    //インスタンス
    public static CountDownText instance;

    //ゲームスタートフラグ
    private bool GameStart = false;
     
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        CountDownStart();

        //BlackImage.SetActive(true);
    }

    void Update()
    {
        if (TutorialDisplay.instance != null)
        {
            //チュートリアル中は動かない
            if (TutorialDisplay.instance.GetTutoorialStop())
            {
               
            }
            else
            {
                //timerText.text = "Time : 000.0 s";
                // ステートがReadyのとき.
                if (CurrentState == PlayState.Ready)
                {
                    // 時間を引いていく.
                    currentCountDown -= Time.deltaTime * 1.2f;

                    int intNum = 0;
                    // カウントダウン中.
                    if (currentCountDown <= (float)countStartTime && currentCountDown > 0)
                    {
                        // int(整数)に.
                        intNum = (int)Mathf.Ceil(currentCountDown);
                        //countdownText.text = intNum.ToString();

                        //カウントダウン表示
                        if (currentCountDown <= 3 && currentCountDown > 2)
                        {
                            Three.gameObject.SetActive(true);
                        }
                        else if (currentCountDown <= 2 && currentCountDown > 1)
                        {
                            Three.gameObject.SetActive(false);
                            Two.gameObject.SetActive(true);
                        }
                        else if (currentCountDown <= 1 && currentCountDown > 0)
                        {
                            Two.gameObject.SetActive(false);
                            One.gameObject.SetActive(true);
                        }

                    }
                    else if (currentCountDown <= 0)
                    {
                        // 開始.
                        StartPlay();
                        intNum = 0;
                        //countdownText.text = "Start!!";

                        //GO表示
                        One.gameObject.SetActive(false);
                        Go.gameObject.SetActive(true);

                        GameStart = true;
                        //BlackImage.SetActive(false);

                        // Start表示を少しして消す.
                        StartCoroutine(WaitErase());
                    }
                }
            }
        }
        else
        {
            //timerText.text = "Time : 000.0 s";
            // ステートがReadyのとき.
            if (CurrentState == PlayState.Ready)
            {
                // 時間を引いていく.
                currentCountDown -= Time.deltaTime;

                int intNum = 0;
                // カウントダウン中.
                if (currentCountDown <= (float)countStartTime && currentCountDown > 0)
                {
                    // int(整数)に.
                    intNum = (int)Mathf.Ceil(currentCountDown);
                    countdownText.text = intNum.ToString();

                    //カウントダウン表示
                    if (currentCountDown <= 3 && currentCountDown > 2)
                    {
                        Three.gameObject.SetActive(true);
                    }
                    else if (currentCountDown <= 2 && currentCountDown > 1)
                    {
                        Three.gameObject.SetActive(false);
                        Two.gameObject.SetActive(true);
                    }
                    else if (currentCountDown <= 1 && currentCountDown > 0)
                    {
                        Two.gameObject.SetActive(false);
                        One.gameObject.SetActive(true);
                    }
                }
                else if (currentCountDown <= 0)
                {
                    // 開始.
                    StartPlay();
                    intNum = 0;
                    countdownText.text = "Start!!";

                    //GO表示
                    One.gameObject.SetActive(false);
                    Go.gameObject.SetActive(true);

                    GameStart = true;

                    // Start表示を少しして消す.
                    StartCoroutine(WaitErase());
                }
            }
        }

        
       
    }

    // -------------------------------------------------------
    /// <summary>
    /// カウントダウンスタート.
    /// </summary>
    // -------------------------------------------------------
    void CountDownStart()
    {
        currentCountDown = (float)countStartTime;
        SetPlayState(PlayState.Ready);
        //countdownText.gameObject.SetActive(true);
    }

    // -------------------------------------------------------
    /// <summary>
    /// ゲームスタート.
    /// </summary>
    // -------------------------------------------------------
    void StartPlay()
    {
        Debug.Log("Start!!!");
        SetPlayState(PlayState.Play);
    }

    // -------------------------------------------------------
    /// <summary>
    /// 少し待ってからStart表示を消す.
    /// </summary>
    // -------------------------------------------------------
    IEnumerator WaitErase()
    {
        yield return new WaitForSeconds(1f);
        countdownText.gameObject.SetActive(false);
    }

    // -------------------------------------------------------
    /// <summary>
    /// 現在のステートの設定.
    /// </summary>
    /// <param name="state"> 設定するステート. </param>
    // -------------------------------------------------------
    void SetPlayState(PlayState state)
    {
        CurrentState = state;
    }

    public bool GetGameStart()
    {
        return GameStart;
    }
}
