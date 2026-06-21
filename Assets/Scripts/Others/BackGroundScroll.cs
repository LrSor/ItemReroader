using UnityEngine;
using UnityEngine.UI;

public class BackGroundScroll : MonoBehaviour
{
    private const float k_maxLength = 1f;
    private const string k_propName = "_MainTex";

    private float m_offsetX = 0.0f;

    [Header("▼スクロールの速さ")]
    [SerializeField] private Vector2 m_offsetSpeed;

    private Material m_copiedMaterial;

    void Start()
    {
        var image = GetComponent<Image>();

#if UNITY_EDITOR
    
	m_copiedMaterial = new(image.material);
        image.material = m_copiedMaterial;
#else
	
        m_copiedMaterial = image.material;
#endif
    }

    void Update()
    {
        if(TutorialDisplay.instance != null)
        {
            //チュートリアル中は動かない
            if (TutorialDisplay.instance.GetTutoorialStop() || !CountDownText.instance.GetGameStart())
            {

            }
            else
            {
                if (Time.timeScale == 0f)
                {
                    return;
                }

                //m_offsetSpeed.x += PlayerScript.instance.GetPlayerSpeed();

                //if(m_offsetSpeed.x < 0.2f)
                //{
                //    m_offsetSpeed.x = 0.2f;
                //}

                //if(m_offsetSpeed.x > 2.5f)
                //{
                //    m_offsetSpeed.x = 2.5f;
                //}

                m_offsetX += m_offsetSpeed.x * (PlayerScript.instance ? PlayerScript.instance.GetPlayerSpeed() : 1.0f);

                // xとyの値が0 ～ 1でリピートするようにする
                var x = Mathf.Repeat(m_offsetX, k_maxLength);
                //var y = Mathf.Repeat(Time.time * m_offsetSpeed.y, k_maxLength);
                var offset = new Vector2(x, 0);
                m_copiedMaterial.SetTextureOffset(k_propName, offset);
            }
        }
        else
        {
            if (Time.timeScale == 0f)
            {
                return;
            }

            //m_offsetSpeed.x += PlayerScript.instance.GetPlayerSpeed();

            //if(m_offsetSpeed.x < 0.2f)
            //{
            //    m_offsetSpeed.x = 0.2f;
            //}

            //if(m_offsetSpeed.x > 2.5f)
            //{
            //    m_offsetSpeed.x = 2.5f;
            //}

            m_offsetX += m_offsetSpeed.x * Time.deltaTime * (PlayerScript.instance ? PlayerScript.instance.CurrentSpeedRatio : 1.0f);

            // xとyの値が0 ～ 1でリピートするようにする
            var x = Mathf.Repeat(m_offsetX, k_maxLength);
            //var y = Mathf.Repeat(Time.time * m_offsetSpeed.y, k_maxLength);
            var offset = new Vector2(x, 0);
            m_copiedMaterial.SetTextureOffset(k_propName, offset);
        }

        
    }

    //private void OnDestroy()
    //{
    //    // ゲームオブジェクト破壊時にマテリアルのコピーも消しておく
    //    Destroy(m_copiedMaterial);
    //    m_copiedMaterial = null;
    //}
}
