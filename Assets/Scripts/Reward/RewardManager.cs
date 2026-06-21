//=============================================================================
//
//  報酬管理コンポーネント [RewardManager.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月7日
//														 更新日　6月9日
//=============================================================================
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 報酬管理コンポーネント
/// </summary>
public class RewardManager : MonoBehaviour
{
    //RewardController管理用変数
    [Header("報酬のインスタンス"),SerializeField] private List<RewardController> _rewards = new();


    //追加するアイテムの一覧
    [Header("追加するアイテムの一覧"),SerializeField] private ItemDataList _addItemData;


    //報酬シーンのインベントリコントローラー
    [Header("インベントリコントローラー"),SerializeField] private RewardInventoryController _inventoryController;


    //HPを追加する報酬
    [Header("HPを追加する報酬"),SerializeField] private RewardBase _addHPReward;


    //全てのアイテムので共通の報酬
    [Header("全てのアイテムで共通の報酬"), SerializeField] private List<RewardBase> _defaultRewards = new();


    //アイテムのテーブル一覧
    private Dictionary<ItemData, List<RewardBase>> _itemRewardsTable = new();
    
    
    //現在選択されているアイテム
    private ItemData _currentItemData;


    //進化していないアイテムの報酬のテーブル
    private List<RewardBase> _defaultRewardsTable = new();
   

    //追加されたアイテムのデータ
    static private List<ItemData> _addItems;


    //インベントリーの中身を引き継ぐかのフラグ
    private bool _isTakeOver = false;


    //追加するアイテム
    private ItemData _addItem = null;


    /// <summary>
    /// スタート処理
    /// </summary>
    private void Start()
    {
        //インベントリーのコントローラーがなかったら終了
        if (!_inventoryController)
        {
            enabled = false;
            return;
        }


        //インベントリーからアイテムを取得する
        var gridItem = _inventoryController.mainItemGrid.InventoryItems;


        //アイテムがなかったら終了
        if (gridItem == null)
        {
            enabled = false;
            return;
        }


        //追加化可能なアイテムのデータを手に入れる
        _addItems ??= new(_addItemData.ItemData);


        //インベントリーのアイテムからバフのテーブルを作成する
        foreach (var iteminfo in gridItem)
        {
            //アイテムがなかったら次に進む
            if (iteminfo == null) continue;


            //進化していないアイテムだったら次に進む
            if (!iteminfo.itemData.throwItem) continue;


            //既に作成されていたら次に進む
            if (_itemRewardsTable.ContainsKey(iteminfo?.itemData)) continue;


            //_buffTableに追加する
            CreateBuffTable(iteminfo.itemData);
        }


        //進化していないアイテムの報酬のテーブルを作成する
        for (int i = 0; i < _rewards.Count; i++)
        {
            _defaultRewardsTable.Add(_addHPReward);
        }
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        //報酬が選択されたかを確認する
        foreach(var reward in _rewards)
        {
            //報酬が選択されたら終了
            if(reward.IsSelected)
            {
                //全ての報酬を停止する
                foreach(var reward2 in _rewards)
                {
                    reward2.Uninit();
                }


                //InventoryProtectionコンポーネントを取得する
                var inventoryProtection = GameObject.FindAnyObjectByType<InventoryProtection>();


                //InventoryProtectionコンポーネントが存在したら処理を行う
                if (inventoryProtection)
                {
                    //インベントリーを引き継がなかったらリセット
                    if (!_isTakeOver)
                    {
                        //インベントリーをリセット
                        inventoryProtection.ClearInventoryItem();
                    }


                    //アイテムを追加する
                    if (_addItem)
                    {
                        inventoryProtection.SetRandomItemList_I(_addItem);

                        _addItems.Remove(_addItem);
                    }
                }


                //SceneContorollerコンポーネントの取得
                var sceneController = GetComponent<SceneController>();


                //シーン遷移                
                if (SceneData.Instance.referer == "TutorialScene")
                {
                    sceneController?.SceneChange("SecondStageScene");
                }
                else if (SceneData.Instance.referer == "SecondStageScene")
                {
                    sceneController?.SceneChange("ThirdStageScene");
                }
                else if (SceneData.Instance.referer == "ThirdStageScene")
                {
                    sceneController?.SceneChange("FourthStageScene");
                }
                else if (SceneData.Instance.referer == "FourthStageScene")
                {
                    sceneController?.SceneChange("LastStageScene");
                }


                //コンポーネントを無効化する
                enabled = false;
                return;
            }
        }


        //インベントリーから現在選択されているアイテムを取得する
        var itemData = _inventoryController.GetSelectedItem()?.itemData;


        //選択されているアイテムが変わったら報酬の内容を変化させる
        if (itemData != null && itemData != _currentItemData)
        {
            //選択されているアイテムを更新する
            _currentItemData = itemData;


            //報酬をセットする
            SetReward();
        }
    }


    /// <summary>
    /// アイテムのバフのテーブル作成
    /// </summary>
    /// <param name="item"> バフのテーブルを作成したいアイテム</param>
    private void CreateBuffTable(ItemData item)
    {
        //そのアイテムのバフの一覧を取得する
        var buffTableAll = new List<RewardBase>(item.ItemParameter.ItemBuffs);
        List<RewardBase> buffTable = new();


        //共通の報酬を追加する
        foreach (var reward in _defaultRewards)
        {
            buffTableAll.Add(reward);
        }


        //有効でないバフを削除する
        buffTableAll.RemoveAll((x) => !x.Enabled);


        //追加できるアイテムがあったらアイテムを追加する報酬を追加する
        if (_addItems?.Count > 0)
        {
            //報酬の作成
            AddNewItemReward addNewItem = new();
            addNewItem.SetItemData(_addItems[Random.Range(0, _addItems.Count)]);


            //報酬の追加
            buffTableAll.Add(addNewItem); 
        }


        //報酬の数分のバフテーブルを作成する
        for (int i = 0; i < _rewards.Count; i++)
        {
            //バフをバフテーブルにセットする
            if (buffTableAll.Count > 0)
            {
                //バフをセットする
                int rd = Random.Range(0, buffTableAll.Count);
                buffTable.Add(buffTableAll[rd]);


                ////追加したバフを削除する(同じバフの設定は許可しない)
                buffTableAll.Remove(buffTableAll[rd]);
            }
            else
            {
                //バフの内容がなかったらnullを入れる
                buffTable.Add(null);
            }
        }


        //各アイテムの報酬のテーブル管理用コンテナに追加する
        _itemRewardsTable.Add(item, buffTable);
    }


    /// <summary>
    /// 報酬をセットする
    /// </summary>
    private void SetReward()
    {
        //セットする報酬のテーブル
        List<RewardBase> rewardTable;


        //選択されているアイテムのバフテーブルがなかったら終了
        if (!_itemRewardsTable.ContainsKey(_currentItemData))
        {
            //何もない用のバフテーブル
            rewardTable = _defaultRewardsTable;
        }
        else
        {
            //選択されているアイテムのバフテーブルを取得
            rewardTable = _itemRewardsTable[_currentItemData];
        }
        

        //インデックス
        int index = 0;


        //報酬の数分報酬の内容をセットする
        foreach(var reward in _rewards)
        {
            //報酬をセットする
            reward.SetReward(rewardTable[index], _currentItemData.ItemParameter);


            //インデックスを一つ進める
            index++;
        }
    }


    /// <summary>
    /// 鞄の中身を引き継ぐ
    /// </summary>
    public void TakeOverInventory() { _isTakeOver = true; }


    /// <summary>
    /// アイテムを追加する
    /// </summary>
    /// <param name="item">追加するアイテム</param>
    public void AddItem(ItemData item) { _addItem = item; }


    /// <summary>
    /// 追加するアイテムをリセットする
    /// </summary>
    public static void ResetAddItems()
    {
        if (_addItems != null)
            _addItems.Clear();

        _addItems = null;
    }
}
