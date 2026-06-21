using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ItemBulletScript : MonoBehaviour
{
    [SerializeField] private ItemParameter _itemParameter;

    private float RotationZ = 0.0f;

    [Header("回転速度")]
    [SerializeField] private float RotationSpeed = 2.0f;

    [Header("エネミーオブジェクト")]
    [SerializeField] private GameObject EnemyObject;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnemyObject = GameObject.FindWithTag("ENEMY");
    }

    // Update is called once per frame
    void Update()
    {
        RotationZ += RotationSpeed;

        gameObject.transform.rotation = Quaternion.Euler(0.0f, 0.0f, RotationZ);

        Vector3 pos = transform.position;

        pos = Vector3.MoveTowards(
           pos,
           EnemyObject.transform.position,
           3.0f * Time.deltaTime);

        transform.position = pos;

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "ENEMY")
        {
            if (_itemParameter) other.gameObject.GetComponent<EnemyBeAttacked>()?.BeAttacked(_itemParameter);
            
            Destroy(gameObject);
        }
        else if(other.GetComponent<FireBallController>())
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
