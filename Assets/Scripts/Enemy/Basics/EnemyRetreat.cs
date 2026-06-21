//=============================================================================
//
//  [EnemyRetreat.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月23日
//														 更新日　5月23日
//=============================================================================
using UnityEngine;


/// <summary>
/// 敵後退処理
/// </summary>
public class EnemyRetreat : MonoBehaviour
{
    //プレイヤーコンポーネント
    private PlayerScript _player;


    /// <summary>
    /// 起動時処理
    /// </summary>
    void Awake()
    {
        //プレイヤーからプレイヤーコンポーネントを取得する
        _player = FindAnyObjectByType<PlayerScript>();
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        //現在の座標を取得
        Vector3 newPosition = transform.position;


        //プレイヤーのスピード分後退する
        newPosition.x -= _player ? _player.GetPlayerSpeed() : 1.0f * Time.deltaTime;


        //座標の設定
        transform.position = newPosition;
    }
}
