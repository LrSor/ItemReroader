using NUnit.Framework;
using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    // 現在存在しているオブジェクト実体の記憶領域
    static DontDestroy _instance = null;

    // オブジェクト実体の参照（初期参照時、実体の登録も行う）
    static DontDestroy instance
    {
        get { return _instance ?? (_instance = FindAnyObjectByType<DontDestroy>()); }
    }

    void Awake()
    {

        // ※オブジェクトが重複していたらここで破棄される
        // 自身がインスタンスでなければ自滅
        if (this != instance)
        {
            Destroy(gameObject);
            return;
        }
        // 以降破棄しない DDOLに登録
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {

        // ※破棄時に、登録した実体の解除を行なっている

        // 自身がインスタンスなら登録を解除
        if (this == instance) _instance = null;

    }
}
