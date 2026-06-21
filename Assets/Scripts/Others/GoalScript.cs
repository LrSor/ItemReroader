using UnityEngine;

public class GoalScript : MonoBehaviour
{
    [Header("ゴールの移動先")]
    [SerializeField] private Transform TargetPoint;

    [Header("ゴールの移動スピード")]
    public float movespeed { get => MoveSpeed; }
    [SerializeField] private float MoveSpeed = 0.01f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = transform.position;

        if (PlayerScript.instance.GetGameClear())
        {
            //移動
            pos.x -= MoveSpeed;

            if (transform.position.x  <= TargetPoint.position.x)
            {
                pos.x = TargetPoint.position.x;

                //ゲームクリア後の移動フラグを立てる
                PlayerScript.instance.SetGameClearMove(true); 
            }
        }

        transform.position = pos;
    }
}
