//=============================================================================
//
//  報酬ScriptableObject基底クラス [Rewardbase.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　6月7日
//														 更新日　6月7日
//=============================================================================
using UnityEngine;


/// <summary>
/// 報酬ScriptableObject基底クラス
/// </summary>
public abstract class RewardBase : ScriptableObject
{
    /// <summary>
    /// 効果のアイコン
    /// </summary>
    public Sprite Icon { get => _icon; }
    [Header("効果のアイコン"), SerializeField] protected Sprite _icon;


    /// <summary>
    /// 効果の説明
    /// </summary>
    public virtual string EffectExplanation { get; }


    /// <summary>
    /// 報酬が有効かどうか
    /// </summary>
    public bool Enabled { get => _enabled; }
    protected bool _enabled = true;


    /// <summary>
    /// 報酬を有効化する
    /// </summary>
    public void ResetEnabled(){ _enabled = true; }


    /// <summary>
    /// 効果の中身
    /// </summary>
    public virtual void Effect(ItemParameter itemParameter) { }
}


/// <summary>
/// アイテム強化の報酬
/// </summary>
public abstract class ItemBuffRewardBase : RewardBase { }


/// <summary>
/// プレイヤー強化の報酬
/// </summary>
public abstract class PlayerBuffRewardBase : RewardBase { }


/// <summary>
/// フィールド限定で強化する報酬
/// </summary>
public abstract class FieldBuffRewardBase : RewardBase { }