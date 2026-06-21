using UnityEngine;
using UnityEngine.SceneManagement;

public class betuScene : MonoBehaviour
{
    [Header("▼次のシーンの名前")]
    [SerializeField] public string NextSceneName;

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.G))
        {
            SceneManager.LoadScene(NextSceneName);
        }
    }
}
