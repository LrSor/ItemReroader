using UnityEngine;

public class FollowOnlyX : MonoBehaviour
{
    [SerializeField] GameObject _target;

    private void Awake()
    {
        if (transform.parent == _target.transform)
        {
            Vector3 position = transform.position;
            transform.SetParent(null);
            transform.localPosition = position;
        }
    }


    // Update is called once per frame
    void Update()
    {
        Vector3 newPosition = transform.position;
        newPosition.x = _target.transform.position.x;
        transform.position = newPosition;
    }
}
