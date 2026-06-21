using UnityEngine;
using UnityEngine.UI;

public class DamageEffect : MonoBehaviour
{
    [Header("エフェクトイメージ")]
    [SerializeField] private Image DamageImg;
    void Start()
    {
        DamageImg.color = Color.clear;
    }


    void Update()
    {
        DamageImg.color = Color.Lerp(DamageImg.color, Color.clear, Time.deltaTime);
    }

    public void Damaged()
    {
        DamageImg.color = new Color(0.7f, 0, 0, 0.7f);
    }
}
