//=============================================================================
//
//  アイテムのパラメーター [ItemParameter.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月23日
//														 更新日　6月07日
//=============================================================================
using System.Collections.Generic;
using UnityEngine;


//UnityEditorでのみ動作
#if UNITY_EDITOR
using System;
using System.Linq;
#endif


/// <summary>
/// アイテムのパラメーター
/// </summary>
[CreateAssetMenu(fileName = "ItemParameter", menuName = "Scriptable Objects/ItemParameter")]
public class ItemParameter : ScriptableObject
{
    /// <summary>
    /// ノックバックの強さ
    /// </summary>
    public float KnockBackForce { get => _knockbackForce * _knockBackCoefficient; }
    [Header("ノックバックの強さ"), SerializeField, Min(0.0f)] private float _knockbackForce = 1.0f;


    /// <summary>
    /// ノックバックの係数
    /// </summary>
    public float KnockBackCoefficient { get => _knockBackCoefficient; }
    private float _knockBackCoefficient = 1.0f;


    /// <summary>
    /// ノックバックの係数を加算する
    /// </summary>
    /// <param name="coefficient">加算する値</param>
    public void AddKnockBackCoefficient(float coefficient)
    {
        _knockBackCoefficient += coefficient;
    }


    /// <summary>
    /// スタン値
    /// </summary>
    public float StanValue { get => _stanValue * _stanValueCoefficient; }
    [Header("スタン値"), SerializeField] private float _stanValue = 1.0f;


    /// <summary>
    /// スタン値の係数
    /// </summary>
    public float StanValueCoefficient { get => _stanValueCoefficient; }
    private float _stanValueCoefficient = 1.0f;

    
    /// <summary>
    /// スタン値の係数を加算する
    /// </summary>
    /// <param name="coefficient">加算する値</param>
    public void AddStanValueCoefficient(float coefficient)
    {
        _stanValueCoefficient += coefficient;
    }


    /// <summary>
    /// アイテムの重さ
    /// </summary>
    public int Weight { get => _weight - _reduceWeight; }
    [Header("アイテムの重さ"), SerializeField] private int _weight = 0;


    /// <summary>
    /// アイテムの重さを軽くする値
    /// </summary>
    public int ReduceWeight { get => _reduceWeight; }
    private int _reduceWeight = 0;


    /// <summary>
    /// アイテムの重さを軽くする
    /// </summary>
    public void AddReduceWeight() { ++_reduceWeight; }


    /// <summary>
    /// アイテムのバフ
    /// </summary>
    public List<RewardBase> ItemBuffs { get => _itemBuffs; }
    [Header("アイテムのバフ"), SerializeReference] private List<RewardBase> _itemBuffs = new();


    /// <summary>
    /// アイテムの効果
    /// </summary>
    public List<ItemEffect> ItemEffects { get => _itemEffects; }
    [Header("アイテムの効果"), SerializeReference] private List<ItemEffect> _itemEffects = new();


    /// <summary>
    /// ゲームプレイ中に変化した値を初期値に戻す
    /// </summary>
    [ContextMenu("ResetValue")]
    public void ResetValue()
    {
        //各係数をリセットする
        _knockBackCoefficient = 1.0f;
        _stanValueCoefficient = 1.0f;
        _reduceWeight = 0;


        //アイテムの効果で変化した値も初期化する
        foreach(var effect in _itemEffects)
        {
            effect.Reset();
        }


        //バフをすべて有効化する
        foreach(var buff in _itemBuffs)
        {
            buff.ResetEnabled();
        }
    }


    //UnityEditorでのみ動作
#if UNITY_EDITOR


    /// <summary>
    /// アイテムの効果を追加する
    /// </summary>
    public void AddEffect(Type itemEffect)
    {
        //itemEffectがItemEffectの継承先クラスかどうかを調べる
        //もし継承先ではなかったら何もせず終了
        if(!itemEffect.IsSubclassOf(typeof(ItemEffect)))
        {
            Debug.Log("これはアイテムの効果ではありません");
            return;
        }


        //itemEffectのインスタンスが既に追加されているかどうかを調べる
        //追加されていたら何もせず終了
        if (_itemEffects.Any(x => itemEffect == x.GetType()))
        {
            Debug.Log("同じ効果が既に追加されています");
            return;
        }


        //アイテムの効果を追加
        _itemEffects.Add((ItemEffect)Activator.CreateInstance(itemEffect));
    }
#endif 
}