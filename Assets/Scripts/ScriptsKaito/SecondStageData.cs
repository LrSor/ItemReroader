using UnityEngine;

public class SecondStageData : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SceneData.Instance.referer = "SecondStageScene";

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
