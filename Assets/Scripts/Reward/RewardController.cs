//=============================================================================
//
//  報酬制御用コンポーネント [RewardController.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月7日
//														 更新日　6月9日
//=============================================================================
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


/// <summary>
/// 報酬制御用コンポーネント
/// </summary>
public class RewardController : MonoBehaviour
{
    //スケールアップ・スケールダウンにかかる時間
    [SerializeField] private float _changingTime = 1.0f;


    //スケールアップの時に最小スケールからどのくらいスケールアップするか
    [SerializeField] private float _scaleMultiplier = 1.5f;


    //レイアウトのゲームオブジェクト
    [Header("レイアウト関係")]
    [SerializeField] private GameObject _frame = null;
    [SerializeField] private GameObject _icon = null;
    [SerializeField] private GameObject _text = null;


    //対象のアイテム
    private ItemParameter _targetItem;


    //報酬
    private RewardBase _reward;


    //最小スケール
    private Vector3 _minScale;


    //Tween管理用変数
    private Tween _tween = null;


    /// <summary>
    /// 選択されているかどうか
    /// </summary>
    public bool IsSelected { get => _isSelected; }
    private bool _isSelected = false;


    /// <summary>
    /// 起動時処理
    /// </summary>
    private void Awake()
    {
        //最小のスケールを設定する(初期のスケール)
        _minScale = transform.localScale;
    }


    /// <summary>
    /// スケールアップ
    /// </summary>
    public void ScaleUp()
    {
        //_tweenが存在していたら_tweenをキルする
        if (_tween != null) _tween.Kill();
        

        //スケールを最小のスケールに倍率をかけたにするTweenを作成して開始する
        _tween = transform.DOScale(_minScale * _scaleMultiplier, _changingTime);


        //報酬のフレームが存在したらActiveをtrueにする
        _frame?.SetActive(true);
    }


    /// <summary>
    /// スケールダウン
    /// </summary>
    public void ScaleDown()
    {
        //_tweenが存在していたら_tweenをキルする
        if (_tween != null) _tween.Kill();


        //スケールを最小のスケールに倍率をかけたにするTweenを作成して開始する
        _tween = transform.DOScale(_minScale, _changingTime);

        
        //報酬のフレームが存在したらActiveをfalseにする
        _frame?.SetActive(false);
    }


    /// <summary>
    /// 選択された時の処理
    /// </summary>
    public void SelectReward()
    {
        //既に選択されていたら終了
        if (_isSelected) return;


        //報酬がなかったら終了
        if (!_reward) return;


        //報酬の効果を発動する
        _reward.Effect(_targetItem);


        //選択フラグを立てる
        _isSelected = true;
    }
    

    /// <summary>
    /// 報酬をセットする
    /// </summary>
    /// <param name="reward"></param>
    public void SetReward(RewardBase reward, ItemParameter itemParameter)
    {
        Image image = _icon.GetComponent<Image>();

        if (!reward)
        {
            _reward = null;

            image.sprite = null;

            _text?.GetComponent<TextMeshProUGUI>()?.SetText("");

            return;
        }

        //対象のアイテムを設定する
        _targetItem = itemParameter;


        //報酬をセットする
        _reward = reward;


        //レイアウトの設定を行う
        if (image)
        {
            //アイコンを設定する
            image.sprite = _reward.Icon;


            //RectTransformを取得する
            RectTransform rect = image.GetComponent<RectTransform>();


            //取得出来たら画像のサイズを補正する
            if (rect)
            {
                //画像の比率を求める
                float ratio = (float)_reward.Icon.texture.width / _reward.Icon.texture.height;


                //x方向のサイズを補正する
                rect.sizeDelta = new Vector2(ratio * rect.sizeDelta.y, rect.sizeDelta.y);
            }
        }


        //テキストを設定する
        _text?.GetComponent<TextMeshProUGUI>()?.SetText(_reward?.EffectExplanation);
    }


    /// <summary>
    /// 報酬の機能を停止させる
    /// </summary>
    public void Uninit()
    {
        //イベントを受け付けないようにする
        GetComponent<EventTrigger>().enabled = false;
    }
}
