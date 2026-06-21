using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class TutorialDisplay : MonoBehaviour
{
    [Header("チュートリアル説明UI")]
    [SerializeField] private GameObject[] TutorialUI = new GameObject[8];

    [Header("チュートリアル選択UI")]
    [SerializeField] private Image TutorialSelect;

    [Header("カウントダウンテキスト")]
    [SerializeField] private GameObject countDownText;


    //チュートリアル表示フラグ
    private bool[] DisPlayFlag = new bool[8];

    public static TutorialDisplay instance;

    private bool TutorialStop = true;

    private bool TutorialStart = false;
    private bool EnemyHitText = false;

    private bool GomiText = false;

    public bool IsCompleted { get => _isCompleted; }
    private bool _isCompleted = false;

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
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        countDownText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //チュートリアルスタート
        if(TutorialStart)
        {
            if(TutorialStop)
            {
                if(!GomiText)
                {
                    //チュートリアル表示
                    if (DisPlayFlag[0])
                    {
                        TutorialUI[0].gameObject.SetActive(true);

                    }

                    //チュートリアル表示
                    if (DisPlayFlag[1])
                    {
                        DisPlayFlag[0] = false;

                        TutorialUI[0].gameObject.SetActive(false);
                        TutorialUI[1].gameObject.SetActive(true);


                    }

                    //チュートリアル表示
                    if (DisPlayFlag[2])
                    {
                        DisPlayFlag[1] = false;

                        TutorialUI[1].gameObject.SetActive(false);
                        TutorialUI[2].gameObject.SetActive(true);

                    }

                    //チュートリアル表示
                    if (DisPlayFlag[3])
                    {
                        DisPlayFlag[2] = false;

                        TutorialUI[2].gameObject.SetActive(false);
                        TutorialUI[3].gameObject.SetActive(true);
                    }


                }



                //チュートリアル表示
                if (DisPlayFlag[5])
                {
                    DisPlayFlag[4] = false;

                    TutorialUI[4].gameObject.SetActive(false);
                    TutorialUI[5].gameObject.SetActive(true);
                }

                //チュートリアル表示
                if (DisPlayFlag[6])
                {
                    TutorialUI[5].gameObject.SetActive(false);
                    TutorialUI[6].gameObject.SetActive(true);

                    //TutorialStop = false;

                }

                //チュートリアル表示
                if (DisPlayFlag[7])
                {
                    TutorialUI[6].gameObject.SetActive(false);
                    TutorialUI[7].gameObject.SetActive(true);

                    _isCompleted = true;
                }

            }

            
           

            if (!EnemyHitText)
            {
                //チュートリアル表示
                if (DisPlayFlag[4])
                {
                    DisPlayFlag[3] = false;
                    TutorialUI[3].gameObject.SetActive(false);
                    TutorialUI[4].gameObject.SetActive(true);

                    EnemyHitText = true;

                    TutorialStop = true;

                    _isCompleted = false;
                }


            }


           
        }
        else//チュートリアルスキップ
        {
            for(int i = 0; i < 8; i++)
            {
                TutorialUI[i].gameObject.SetActive(false);
            }

            _isCompleted = true;

            if (TutorialSelect.IsActive())
            {
                TutorialStop = true;
                
            }
            else
            {
                TutorialStop = false;
                
            }

            
        }

        
    }

    public void SetDisPlayFlag(int num, bool value)
    {
        DisPlayFlag[num] = value;

        if(!value)
        {
            TutorialUI[num].gameObject.SetActive(false);
        }
    }

    public void CancelEnemyHitTutorial()
    {
        TutorialUI[7].gameObject.SetActive(false);
        DisPlayFlag[7] = false;
        EnemyHitText = true;
        TutorialStop = false;

        Debug.Log("end");
    }

   


    public void TutoorialStart()
    {
        TutorialStart = true;
        TutorialSelect.gameObject.SetActive(false);
        TutorialStop = true;

        DisPlayFlag[0] = true;
    }

    public void TutoorialSkip()
    {
        TutorialStart = false;
        TutorialSelect.gameObject.SetActive(false);
        TutorialStop = false;
    }

    public void SetTutorialStopEnd()
    {
        TutorialStop = false;
        _isCompleted = true;

        for (int i = 0; i < 8; i++)
        {
            DisPlayFlag[i] = false;
            TutorialUI[i].gameObject.SetActive(false);
        }

    }

    public bool GetTutoorialStop()
    {
        return TutorialStop;
    }

    public bool GetTutoorialStart()
    {
        return TutorialStart;
    }

    public void SetDisplayFlag5()
    {
        DisPlayFlag[5] = true;
        GomiText = true;
    }

    public void SetDisplayFlag6()
    {
        DisPlayFlag[6] = true;
    }

    public void SetCountDown()
    {
        countDownText.SetActive(true);
    }
   
}
