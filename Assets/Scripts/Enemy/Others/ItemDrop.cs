//=============================================================================
//
// アイテムドロップコンポーネント [ItemDrop.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　4月25日
//														 更新日　4月26日
//=============================================================================
using System.Collections.Generic;
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    [SerializeField] float _dropSpeed = 1.0f;                   //アイテムドロップのスピード

    [SerializeField] InventoryController _inventoryController;  //インベントリ制御用コンポーネント

    private IEnumerator<WaitForSeconds> _coroutine; //コールチン格納用の変数

    //=============================================================================
    // スタート処理
    //=============================================================================
    void Start()
    {
        if(!_inventoryController)
        {
            enabled = false;

            return;
        }

        _coroutine = Loop(_dropSpeed);

        //StartCoroutine(_coroutine);   //現在はInventoryControllerで行われているため要検討
    }

    //=============================================================================
    // アイテムドロップのループコルーチン
    //=============================================================================
    private IEnumerator<WaitForSeconds> Loop(float speed)
    {
        int count = 0;
        while (true)
        {
            count++;
            if (1000 < count)
            {
                Debug.LogError("C");
                break;
            }
            yield return new WaitForSeconds(speed);

            Drop();
        }
    }

    //=============================================================================
    // アイテムドロップ(単体)
    //=============================================================================
    public void Drop()
    {
        //_inventoryController.InsertRandomItem_StrageInventory(_inventoryController.TempoStrageInventory);
    }

    //=============================================================================
    // アイテムドロップ(複数)
    //=============================================================================
    public void Drop(int num)
    {
        /*for (int i = 0; i < num; i++)
        {
            _inventoryController.InsertRandomItem_StrageInventory(_inventoryController.TempoStrageInventory);
        }*/
    }

    //=============================================================================
    // アイテムドロップの再開
    //=============================================================================
    public void Restart()
    {
        if (_coroutine != null) return;

        _coroutine = Loop(_dropSpeed);

        StartCoroutine(_coroutine);
    }

    //=============================================================================
    // アイテムドロップの停止
    //=============================================================================
    public void Stop()
    {
        if (_coroutine == null) return;

        StopCoroutine(_coroutine);

        _coroutine = null;
    }
}
