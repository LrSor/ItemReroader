using UnityEngine;

public class TargetPoint : MonoBehaviour
{
    private void Awake()
    {
        if(transform.parent)
        {
            transform.SetParent(null);
            gameObject.SetActive(false);
        }
    }
}
