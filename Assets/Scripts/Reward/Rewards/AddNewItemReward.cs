//=============================================================================
//
//  新しいアイテムを追加する報酬クラス [AddNewItemReward.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月20日
//														 更新日　7月09日
//=============================================================================


/// <summary>
/// アイテムを追加する報酬
/// </summary>
public class AddNewItemReward : PlayerBuffRewardBase
{
    //追加するアイテム
    private ItemData _addItemData;

   
    /// <summary>
    /// 効果の内容
    /// </summary>
    /// <param name="itemParameter">効果を与えるアイテム</param>
    public override void Effect(ItemParameter itemParameter)
    {
        //出現するアイテムを追加する
        FindAnyObjectByType<RewardManager>()?.AddItem(_addItemData);


        //アイテムのレシピを表示する
        FindAnyObjectByType<ItemRecipeProtection>()?.AddItem(_addItemData);
    }


    /// <summary>
    /// 追加するアイテムを設定する
    /// </summary>
    /// <param name="itemData"></param>
    public void SetItemData(ItemData itemData)
    {
        _addItemData = itemData;
        _icon = itemData.itemIcon;
    }


    /// <summary>
    /// 効果の説明
    /// </summary>
    public override string EffectExplanation { get => "アイテムを追加する"; }
}
