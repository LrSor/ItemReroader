//=============================================================================
//
//  アイテムのパラメーターのエディタ拡張 [ItemParameterEditor.cs]
//                                                       作成者　上杉　直輝
//                                                       作成日　5月25日
//														 更新日　5月25日
//=============================================================================
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;


/// <summary>
/// アイテムのパラメーターのエディタ拡張
/// </summary>
[CustomEditor(typeof(ItemParameter))]
public class ItemParameterEditor : Editor
{
    //現在選択されているItemEffect継承先クラスのインデックス
    private int _popupIndex = 0;


    /// <summary>
    /// GUI描画関数
    /// </summary>
    public override void OnInspectorGUI()
    {
        //既存のGUIを描画する
        base.OnInspectorGUI();


        //スペースを空ける
        GUILayout.Space(50);


        //ItemEffectの継承先のクラスのみを配列で取得する
        var types = TypeCache.GetTypesDerivedFrom<ItemEffect>().Where(x => !x.IsAbstract && !x.IsInterface).ToList();

        
        //ItemEffectの継承先が1つもなかったら終了
        if (types.Count == 0) return;


        //対象のインスタンスをItemParameterにキャストして格納する
        ItemParameter itemParameter = (ItemParameter)target;


        //ItemEffectsのリストから消す要素をまとめるList
        List<ItemEffect> removeList = new();


        //既に追加されているEffectをtypesから削除する
        foreach (var effect in itemParameter.ItemEffects)
        {
            //ItemEffectのType格納用変数
            Type effectType = null;


            //Typeを取得できるかtryする
            effectType = effect?.GetType();


            //取得できなかったら終了
            if (effectType == null)
            {
                //取得できない要素は削除リストに追加
                removeList.Add(effect);

                break;
            }

            //同じ型があるかどうか
            if (types.Contains(effectType))
            {
                //同じだったら削除
                types.Remove(effectType);
            }
        }


        //削除リストの内容をItemEffectsから削除していく
        foreach (var effect in removeList)
        {
            itemParameter.ItemEffects.Remove(effect);
        }
        

        //ItemEffectの継承先のクラスの名前を格納する配列
        //サイズはItemEffectの継承先のクラスの要素数分
        string[] typeNames = new string[types.Count];


        //ItemEffectの継承先のクラスの名前typeNamesに格納する
        for (int i = 0; i < types.Count; i++) 
        {
            //タイプを取得
            var type = types[i];


            //インスペクターに表示される記法にして継承先クラスの名前を格納する
            typeNames[i] = ObjectNames.NicifyVariableName(type.Name);
        }


        //継承先クラスのドロップダウンを表示する
        _popupIndex = EditorGUILayout.Popup("追加する属性", _popupIndex, typeNames);


        //ボタンが押されたら選択されている継承先クラスを追加する
        if(GUILayout.Button("AddItemEffect"))
        {
            //継承先クラスを追加する
            itemParameter.AddEffect(types[_popupIndex]);
        }
    }
}
