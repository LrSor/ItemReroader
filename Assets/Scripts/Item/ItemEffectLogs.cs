//=============================================================================
//
//  アイテムの効果のログを出すコンポーネント [ItemEffectLogs.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月25日
//														 更新日　5月25日
//=============================================================================
using TMPro;
using UnityEngine;


/// <summary>
/// アイテムの効果のログを出すコンポーネント
/// </summary>
public class ItemEffectLogs : MonoBehaviour
{
    //TextMeshProUGUIコンポーネント格納用変数
    private TextMeshProUGUI _textMeshPro;
    private string _text = string.Empty;

    /// <summary>
    /// ItemEffectLogsのインスタンス
    /// </summary>
    static public ItemEffectLogs Instance { get => _instance; } 
    static private ItemEffectLogs _instance;


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //TextMeshProUGUIのコンポーネントを取得する
        _textMeshPro = GetComponent<TextMeshProUGUI>();


        //TextMeshProUGUIコンポーネントがなかったら無効化して終了
        if(!_textMeshPro)
        {
            enabled = false;
            return;
        }


        //インスタンスを自分自身に設定する
        _instance = this;
    }


    /// <summary>
    /// 遅延更新処理
    /// </summary>
    void LateUpdate()
    {
        //TextMeshProUGUIにテキストをセットする
        _textMeshPro.text = _text;


        //テキストを初期化する
        _text = string.Empty;
    }


    /// <summary>
    /// 破壊時処理
    /// </summary>
    private void OnDestroy()
    {
        //他のシーンで参照されないようにインスタンスをnullにしておく
        _instance = null;
    }


    /// <summary>
    /// テキスト追加
    /// </summary>
    /// <param name="effectText"></param>
    public void AddEffefctText(string effectText)
    {
        _text += effectText;
    }    
}
