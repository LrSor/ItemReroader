using Unity.VisualScripting;
using UnityEngine;

public class BackGroundController : MonoBehaviour
{
    [Header("通常時使う背景")]
    [SerializeField] BackGroundScroll_02[] NormalBack = new BackGroundScroll_02[9];

    [Header("勝利時使う背景")]
    [SerializeField] BackGroundScroll_02[] WinBack = new BackGroundScroll_02[5];

    [Header("敗北時使う背景")]
    [SerializeField] BackGroundScroll_02[] LoseBack = new BackGroundScroll_02[5];

    [Header("勝利文字")]
    [SerializeField] UnityEngine.UI.Image WinImage;
    [Header("敗北文字")]
    [SerializeField] UnityEngine.UI.Image LoseImage;
    UnityEngine.UI.Image WinorLose;

    bool ontimer;
    float timer;

    private void Start()
    {
        ontimer = false;
        timer = 0;
    }

    private void FixedUpdate()
    {
        if (ontimer)
        {
            timer += Time.deltaTime;

            if (0.1f < timer)
            {
                WinorLose.color += new Color(0, 0, 0, 0.04f);

                if (1 < WinorLose.color.a) WinorLose.color = new Color(1, 1, 1, 1);
            }
        }
    }


    internal void SetUseNormalBack(bool n)
    {
        foreach (var back in NormalBack)
        {
            back.SetImageEnable(n);
        }
    }

    internal void SetUseWinBack(bool n)
    {
        foreach (var back in WinBack)
        {
            back.SetImageEnable(n);
        }
        if (n) WinorLose = WinImage;
        ontimer = true;
    }

    internal void SetUseLoseBack(bool n)
    {
        foreach (var back in LoseBack)
        {
            back.SetImageEnable(n);
        }
        if (n) WinorLose = LoseImage;
        ontimer = true;
    }

    private void Update()
    {
        //使うときはこんな感じ
        if (Input.GetKeyDown(KeyCode.A))
        {
            SetUseNormalBack(false);
            SetUseWinBack(true);
        }
    }
}
