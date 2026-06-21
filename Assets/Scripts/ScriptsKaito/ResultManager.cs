using TMPro;
using UnityEngine;

public class ResultManager : MonoBehaviour
{
    SceneController scene_controller;

    [Header("テキストオブジェクト")]
    [SerializeField] private GameObject TextObject;

    private TextMeshProUGUI m_TextMeshPro;

    [Header("▼次のシーンの名前")]
    [SerializeField] private string NextSceneName;

    [Header("プレイヤー勝利")]
    [SerializeField] private GameObject PlayerWin;

    [Header("プレイヤー敗北")]
    [SerializeField] private GameObject PlayerLose;

    [Header("ゲームクリアBGM")]
    [SerializeField] private GameObject GameClaerBGM;

    [Header("ゲームオーバーBGM")]
    [SerializeField] private GameObject GameverBGM;

    [Header("バックグラウンドコントローラー")]
    [SerializeField] private BackGroundController backGroundController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scene_controller = GetComponent<SceneController>();

        //m_TextMeshPro = TextObject.GetComponent<TextMeshProUGUI>();

        if(PlayerScript.instance.GetGameClear())
        {
            //m_TextMeshPro.text = "GameClear";
          
           
        }
        else
        {
            //m_TextMeshPro.text = "GameOver";
            

            
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //シーン遷移
            scene_controller.SceneChange(NextSceneName);
        }

        if (PlayerScript.instance.GetGameClear())
        {
            PlayerWin.gameObject.SetActive(true);
            PlayerLose.gameObject.SetActive(false);

            GameClaerBGM.gameObject.SetActive(true);
            GameverBGM.gameObject.SetActive(false);


            backGroundController.SetUseLoseBack(false);
            backGroundController.SetUseWinBack(true);
        }
        else
        {
            PlayerWin.gameObject.SetActive(false);
            PlayerLose.gameObject.SetActive(true);

            GameClaerBGM.gameObject.SetActive(false);
            GameverBGM.gameObject.SetActive(true);

            backGroundController.SetUseLoseBack(true);
            backGroundController.SetUseWinBack(false);
        }

    }
}
