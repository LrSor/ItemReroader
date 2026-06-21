//=============================================================================
//
//  追加したアイテムをリセットする [ResetAddItems.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　7月10日
//														 更新日　7月10日
//=============================================================================
using UnityEngine;


/// <summary>
/// 追加したアイテムをリセットするコンポーネント
/// </summary>
public class ResetAddItems : MonoBehaviour
{
    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //追加したアイテムをリセットする
        RewardManager.ResetAddItems();


        //コンポーネントを無効化する
        enabled = false;
    }
}
