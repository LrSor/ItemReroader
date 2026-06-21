using UnityEngine;

public class EnemyHitFromAttack : MonoBehaviour
{
    [SerializeField] private GameObject _targetPosition;


    public void Hit()
    {
        GetComponent<EnemyDown>()?.Down(_targetPosition.transform.position);
    }
}
