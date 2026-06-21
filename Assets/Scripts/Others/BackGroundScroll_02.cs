using UnityEngine;
using UnityEngine.UI;

public class BackGroundScroll_02 : MonoBehaviour
{
    UnityEngine.UI.Image image;

    private const float k_maxLength = 1f;
    private const string k_propName = "_MainTex";

    private float m_offsetX = 0.0f;

    [Header("▼スクロールの速さ")]
    [SerializeField] private Vector2 m_offsetSpeed;

    private Material m_copiedMaterial;

    void Start()
    {
        image = GetComponent<Image>();

        m_copiedMaterial = new(image.material);
        image.material = m_copiedMaterial;
    }

    void Update()
    {
        if(TutorialDisplay.instance != null)
        {
            //チュートリアル中は動かない
            if (!TutorialDisplay.instance.GetTutoorialStop())
            {
                if (CountDownText.instance.GetGameStart())
                {
                    MoveOffset();
                }

                //MoveOffset();
            }

            
        }
        else
        {
            if(CountDownText.instance != null)
            {
                if (CountDownText.instance.GetGameStart())
                {
                    MoveOffset();
                }
            }
            else
            {
                MoveOffset();

            }
            
            
        }
    }

    private void MoveOffset()
    {
        if (Time.timeScale == 0f) return;

        m_offsetX += m_offsetSpeed.x * Time.deltaTime * (PlayerScript.instance ? PlayerScript.instance.CurrentSpeedRatio : 1.0f) * 0.5f;

        // xとyの値が0 ～ 1でリピートするようにする
        var x = Mathf.Repeat(m_offsetX, k_maxLength);
        var offset = new Vector2(x, 0);
        m_copiedMaterial.SetTextureOffset(k_propName, offset);
    }

    internal void SetImageEnable(bool n)
    {
        image.enabled = n;
    }
}
