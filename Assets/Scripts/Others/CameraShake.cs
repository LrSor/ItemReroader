using DG.Tweening;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("メインカメラ")]
    [SerializeField] private Transform Cam;

    [Header("揺らすUI")]
    [SerializeField] private Transform[] ShakeObj = new Transform[4];

    [Header("「X」「Y」「Z」軸それぞれの位置を揺らす強度")]
    [SerializeField] private Vector3 positionStrength;

    [Header("「X」「Y」「Z」軸それぞれの角度を揺らす強度")]
    [SerializeField] private Vector3 rotationStrength;

    [Header("揺らす時間")]
    [SerializeField] private float shakeDuration = 0.3f;

    public static CameraShake instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        //else
        //{
        //    Destroy(this.gameObject);
        //}
    }

    private void Update()
    {
        //if (Input.GetMouseButtonDown(1))
        //    CameraShaker();

    }

    public void CameraShaker()
    {
        Cam.DOComplete();
        Cam.DOShakePosition(shakeDuration, positionStrength);
        Cam.DOShakeRotation(shakeDuration, rotationStrength).OnComplete(() => {
            //シェイク終わり
            Debug.Log("ShakeEnd");
        });


        for (int i = 0; i < ShakeObj.Length; i++)
        {
            ShakeObj[i].DOComplete();
            ShakeObj[i].DOShakePosition(shakeDuration, positionStrength);
            ShakeObj[i].DOShakeRotation(shakeDuration, rotationStrength);
        }

    }
}
