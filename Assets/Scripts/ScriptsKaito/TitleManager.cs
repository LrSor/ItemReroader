using UnityEngine;

public class TitleManager : MonoBehaviour
{
    SceneController scene_controller;

    [Header("▼次のシーンの名前")]
    [SerializeField] private string NextSceneName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scene_controller = GetComponent<SceneController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //シーン遷移
            scene_controller.SceneChange(NextSceneName);
        }
    }
}
