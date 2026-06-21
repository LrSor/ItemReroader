using TMPro;
using UnityEngine;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class GameManager : MonoBehaviour
{
    SceneController scene_controller;

    [Header("▼次のシーンの名前")]
    [SerializeField] public string NextSceneName;

    [Header("▼タイトルシーンの名前")]
    [SerializeField] private string TitleSceneName;



    [Header("ポーズオブジェクト")]
    [SerializeField] private GameObject PauseObject;

    private bool Pause = false; 

    private TextMeshProUGUI m_TextMeshPro;

    private bool SceneChange = false;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        scene_controller = GetComponent<SceneController>();

     
    }

    

    // Update is called once per frame
    void Update()
    {
       

        if (Input.GetKeyUp(KeyCode.P))
        {
            Pause = true;
            
            PauseObject.SetActive(true);
        }

        if(Pause)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }

        

       

    

        if (!SceneChange)
        {

            if (PlayerScript.instance.GetSceneChange())
            {
                if(PlayerScript.instance.GetDead())
                {
                    //シーン遷移
                    scene_controller.SceneChange("ResultScene");

                    SceneChange = true;
                }
                else
                {
                    //シーン遷移
                    scene_controller.SceneChange(NextSceneName);

                    SceneChange = true;

                }

            }



        }
    }

    public void TitleBack()
    {
        if (!SceneChange)
        {
            //シーン遷移
            scene_controller.SceneChange(TitleSceneName);

            Pause = false;

            SceneChange = true;
        }
    }

    public void RestartGame()
    {
        Pause = false;

        PauseObject.SetActive(false);
    }


    // scene切り替え時
    private void InitNextScene(string nextname)
    {
        ItemGrid itemGrid;
        switch (nextname)
        {
            case "TitleSceneName":
                break;

            case "ResultScene":
                break;

            case "Uesugi_TestScene02":
                //itemGrid = GameObject.Find("mainInventory").GetComponent<ItemGrid>();
                //itemGrid.Init();
                break;

            default:
                break;
        }
    }
}
