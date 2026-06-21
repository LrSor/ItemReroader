//=============================================================================
//
//  敵ゲームクリア状態コンポーネント [EnemyGameClear.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　8月10日
//														 更新日　8月10日
//=============================================================================
using System;
using UnityEngine;


/// <summary>
/// 敵ゲームクリア処理コンポーネント
/// </summary>
public class EnemyGameClear : MonoBehaviour
{
    /// ゴール判定コンポーネント
    [SerializeField] GoalScript _goalScript;


    /// クリア距離コンポーネント
    [SerializeField] private ClearDistance _clearDistance;


    //仮のゲームクリアの許容値
    [SerializeField] private float _temporaryClearDistance = 1.0f;


    /// クリア時コールバック
    private Action _onGameClear = null;


    //ゲームクリアのフラグ
    private bool _isGameClear = false;


    //仮のゲームクリアフラグ
    private bool _isGameClearTemporary = false;
        
    
    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        if (!_isGameClear)
        {
            if (PlayerScript.instance.GetGameClear())
            {
                _isGameClear = true;
            }
            else
            {
                if(_clearDistance.CurrentDistance <= _temporaryClearDistance && !_isGameClearTemporary)
                {
                    _onGameClear?.Invoke();
                    _isGameClearTemporary = true;
                }

                return;
            }
        }


        //ポジションを移動する
        Vector3 newPosition = transform.position;
        newPosition.x -= _goalScript.movespeed;
        transform.position = newPosition;
    }


    /// <summary>
    /// ゲームクリア時のコールバックの設定
    /// </summary>
    /// <param name="callback"></param>
    public void SetOnGameClear(Action callback)
    {
        _onGameClear = callback;
    }
}
