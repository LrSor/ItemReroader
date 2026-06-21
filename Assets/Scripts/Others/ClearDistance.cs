using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class ClearDistance : MonoBehaviour
{
    [Header("クリア距離")]
    [SerializeField] private float Distance = 100;
    public float CurrentDistance { get => Distance; }

    [Header("プレイヤーアイコン")]
    [SerializeField] private Image PlayerIcon;

    [Header("エンドポイント")]
    [SerializeField] private RectTransform EndPoint;

    private float UIWidth;         //UIの幅

    private float EverySecondDistance;  //1秒ごとに進む距離

    private float span = 1f;
    private float currentTime = 0f;

    TextMeshProUGUI textMeshPro;

    PlayerScript _playerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textMeshPro = GetComponent<TextMeshProUGUI>();
        _playerScript = FindAnyObjectByType<PlayerScript>();

        //UIの幅を計算
        UIWidth = (PlayerIcon.rectTransform.anchoredPosition.x * -1) - (EndPoint.anchoredPosition.x * -1);

        //毎フレームごとに進む距離を計算
        EverySecondDistance = (UIWidth / Distance);
    }

    // Update is called once per frame
    void Update()
    {
        //距離の表示
        textMeshPro.text = "残り" + Distance.ToString("F0") + "m";

        if(TutorialDisplay.instance != null)
        {
            if(!TutorialDisplay.instance.GetTutoorialStop() || CountDownText.instance.GetGameStart())
            {
                //クリアしていないなら
                if (!PlayerScript.instance.GetGameClear())
                {
                    Distance -= _playerScript.GetPlayerSpeed();
                }

                if (!PlayerScript.instance.GetDead())
                {
                    //逃げ切ったらクリア
                    if (Distance < 0)
                    {
                        Distance = 0;
                        PlayerScript.instance.SetGameClear();
                    }
                }
            }
        }
        else
        {
            //クリアしていないなら
            if (!PlayerScript.instance.GetGameClear())
            {
                Distance -= _playerScript.GetPlayerSpeed();
            }

            if (!PlayerScript.instance.GetDead())
            {
                //逃げ切ったらクリア
                if (Distance < 0)
                {
                    Distance = 0;
                    PlayerScript.instance.SetGameClear();
                }
            }

        }

        //カウントダウンが終わったらプレイヤーアイコンを進める
        if (CountDownText.instance.GetGameStart())
        {
            Vector2 pos = PlayerIcon.rectTransform.anchoredPosition;
            pos.x += EverySecondDistance  * _playerScript.GetPlayerSpeed();

            //エンドポイントを超えないようにする
            if (pos.x > EndPoint.anchoredPosition.x)
            {
                pos.x = EndPoint.anchoredPosition.x;
            }

            PlayerIcon.rectTransform.anchoredPosition = pos;



        }
         


    }

   
}
