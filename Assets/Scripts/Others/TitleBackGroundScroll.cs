using UnityEngine;
using UnityEngine.UI;

public class TitleBackGroundScroll : MonoBehaviour
{
    private const float k_maxLength = 1f;
    private const string k_propName = "_MainTex";

    [Header("▼スクロールの速さ")]
    [SerializeField] private Vector2 m_offsetSpeed;

    private Material m_copiedMaterial;

    private void Start()
    {
        var image = GetComponent<Image>();
        m_copiedMaterial = new(image.material);
        image.material = m_copiedMaterial;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        // xとyの値が0 ～ 1でリピートするようにする
        var x = Mathf.Repeat(Time.time * m_offsetSpeed.x, k_maxLength);
        //var y = Mathf.Repeat(Time.time * m_offsetSpeed.y, k_maxLength);
        var offset = new Vector2(x, 0);
        m_copiedMaterial.SetTextureOffset(k_propName, offset);
    }

    //private void OnDestroy()
    //{
    //    // ゲームオブジェクト破壊時にマテリアルのコピーも消しておく
    //    Destroy(m_copiedMaterial);
    //    m_copiedMaterial = null;
    //}
}
