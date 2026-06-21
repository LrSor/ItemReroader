using UnityEngine;
using UnityEngine.UI;

public class FadeManager : MonoBehaviour
{
    public static bool isFadeInstance = false;//Canvas召喚フラグ

    private bool isFadeIn = false;//フェードインするフラグ
    private bool isFadeOut = false;//フェードアウトするフラグ

    private float alpha = 0.0f;//透過率、これを変化させる

    [Header("▼フェードの時間")]
    [SerializeField]public float FadeTime = 0.5f;//フェードに掛かる時間

    Animator animator;

    void Start()
    {
        if (!isFadeInstance)//起動時
        {
            DontDestroyOnLoad(this);
            isFadeInstance = true;
        }
        else//起動時以外は重複しないようにする
        {
            Destroy(this);
        }

        animator = this.GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (isFadeIn)
        {
            
            alpha -= Time.deltaTime / FadeTime;

            if (alpha <= 0.0f)//透明になったら、フェードインを終了
            {
                isFadeIn = false;
                alpha = 0.0f;
            }

            this.GetComponentInChildren<Image>().color = new Color(0.0f, 0.0f, 0.0f, alpha);
        }
        else if (isFadeOut)
        {
            animator.SetBool("bFadeStart", true);
            alpha += Time.deltaTime / FadeTime;

            if (alpha >= 1.0f)//真っ黒になったら、フェードアウトを終了
            {
                isFadeOut = false;
                alpha = 1.0f;

                animator.SetBool("bFadeStart", false);
            }

            this.GetComponentInChildren<Image>().color = new Color(0.0f, 0.0f, 0.0f, alpha);
        }
    }

    //フェードイン
    public void fadeIn()
    {
        isFadeIn = true;
        isFadeOut = false;
    }

    //フェードアウト
    public void fadeOut()
    {
        isFadeOut = true;
        isFadeIn = false;
    }
}
