using System.Collections;
using TMPro;
using UnityEngine;


public class TextAnimation : MonoBehaviour
{
    private TMP_Text tmpText;

    [Header("一文字ごとに待機させる時間")]
    [SerializeField] private float TextTime;

    void Start()
    {
        tmpText = GetComponent<TMP_Text>();
        
        StartCoroutine(Simple());
    }

    private IEnumerator Simple()
    {
        // 文字の表示数を0にする
        tmpText.maxVisibleCharacters = 0;
       
        // テキストの文字数分ループ
        for (var i = 0; i < tmpText.text.Length; i++)
        {
            // 一文字ごとにTextTime秒待機
            yield return new WaitForSeconds(TextTime);
           
            // 文字の表示数を増やしていく
            tmpText.maxVisibleCharacters = i + 1;
        }
    }
}
