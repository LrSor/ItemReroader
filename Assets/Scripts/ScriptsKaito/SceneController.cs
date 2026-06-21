using UnityEngine;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [Header("▼フェードのキャンバス")]
    [SerializeField] private GameObject FadeCanvas;

    [Header("▼フェードのディレイ(フェードの時間×100)")]
    [SerializeField] private int FadeDelay;

    FadeManager fade_manager;

    void Start()
    {
        if (!FadeManager.isFadeInstance)
        {
            Instantiate(FadeCanvas, new Vector3(0, 0, 0), Quaternion.identity);
        }

        Invoke("FindFadeObject", 0.02f);//起動時用にCanvasの召喚をちょっと待つ
    }

    void FindFadeObject()
    {
        FadeCanvas = GameObject.FindGameObjectWithTag("FADE");//FsdeCanvasをみつける

        FadeCanvas.GetComponent<FadeManager>().fadeIn();//フェードインフラグを立てる
    }

    //シーン遷移
    public async void SceneChange(string sceneName)
    {
        FadeCanvas.GetComponent<FadeManager>().fadeOut();//フェードアウトフラグを立てる
        await Task.Delay(FadeDelay);//暗転するまで待つ
        SceneManager.LoadScene(sceneName);//シーンチェンジ
    }
}
