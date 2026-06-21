//=============================================================================
//
//  プレイヤーのパラメーターをリセットするコンポーネント [ResetPlayerParameter.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月24日
//														 更新日　6月24日
//=============================================================================
using UnityEngine;


/// <summary>
/// プレイヤーのパラメーターをリセットするコンポーネント
/// </summary>
public class ResetPlayerParameter : MonoBehaviour
{
    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //プレイヤーのパラメーターをリセットする
        PlayerScript.ResetValue();


        //コンポーネントを無効化する
        enabled = false;
    }
}
