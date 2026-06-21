using System;
using UnityEngine;

public class EnemyCorrectPosition : MonoBehaviour
{
    [SerializeField] private GameObject _limitLine;

    [SerializeField] private GameObject _startPosition;

    public bool IsStartPosition { get => transform.position.x >= _startPosition.transform.position.x; }
    public bool IsLimitedPosition { get => transform.position.x <= _limitLine.transform.position.x; }


    private Action _onArrivedLimitLine;


    /// <summary>
    /// 遅延更新処理
    /// </summary>
    void LateUpdate()
    {
        if(transform.position.x <= _limitLine.transform.position.x)
        {
            transform.position = _limitLine.transform.position;

            if (_onArrivedLimitLine != null) _onArrivedLimitLine(); 
        }
    }
}
