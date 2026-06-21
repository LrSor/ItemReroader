using UnityEngine;
using UnityEngine.UI;
using static MuzzleScript;

public class ItemRecipe : MonoBehaviour
{
    [Header("インベントリコントローラー")]
    [SerializeField] private InventoryController inventoryController;

    [Header("レシピUI")]
    [SerializeField] private Image Recipe;

    [Header("素材アイテムUI")]
    [SerializeField] private Image[] MainMaterialItemUI = new Image[6];

    [Header("合成結果UI")]
    [SerializeField] private Image[] SynthesisResultUI = new Image[3];

    [Header("演算子UI")]
    [SerializeField] private Image[] OperatorUI = new Image[6];

    [Header("素材アイテムテクスチャ")]
    [SerializeField] private Sprite[] MaterialItemTexture = new Sprite[5];

    [Header("合成先アイテムテクスチャ")]
    [SerializeField] private Sprite[] SynthesisItemTexture = new Sprite[8];

    [Header("二段階合成先アイテムテクスチャ")]
    [SerializeField] private Sprite[] MoreSynthesisItemTexture = new Sprite[4];

    [Header("?テクスチャ")]
    [SerializeField] private Sprite QuestionTexture;

    [Header("透明テクスチャ")]
    [SerializeField] private Sprite TransparentTexture;

    //初めて合成したかしてないかのフラグ
    private static bool[] SynthesisFlag = new bool[12];
    //0 槍
    //1 ダガー
    //2 手裏剣
    //3 斧
    //4 葉切包丁
    //5 エクスカリバー
    //6 棍棒
    //7 鞭
    //8 人形
    //9 弓
    //10 笛
    //11 王冠

    public static ItemRecipe instance;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        //else
        //{
        //    Destroy(this.gameObject);
        //}
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Recipe.gameObject.SetActive(false);

        //for (int i = 0; i < 12; i++)
        //{
        //    SynthesisFlag[i] = false;
        //}

        //for (int i = 0; i < 3; i++)
        //{
        //    SynthesisResultUI[i].sprite = QuestionTexture;
        //}
        //SynthesisFlag[7] = true;
    }

    // Update is called once per frame
    void Update()
    {
        InventoryItem selectedItem = inventoryController.GetSelectedItem();
        
        //アイテムを持っているなら表示
        if (selectedItem != null)
        {
            //ハートと最終進化アイテムでなければレシピ表示
            if (selectedItem.itemData.name == "I00" || selectedItem.itemData.name == "M03" || selectedItem.itemData.name == "M06"
                || selectedItem.itemData.name == "M11" || selectedItem.itemData.name == "M12" || selectedItem.itemData.name == "M10"
                || selectedItem.itemData.name == "M07" || selectedItem.itemData.name == "M04" || selectedItem.itemData.name == "M05"
                || selectedItem.itemData.name == "M08" || selectedItem.itemData.name == "M09")
            {
                Recipe.gameObject.SetActive(false);
            }
            else
            {
                Recipe.gameObject.SetActive(true);
            }
                


            //石
            if (selectedItem.itemData.name == "I01")
            {
                //素材アイテム表示
                MainMaterialItemUI[0].sprite = MaterialItemTexture[0];
                MainMaterialItemUI[1].sprite = MaterialItemTexture[1];

                MainMaterialItemUI[2].sprite = MaterialItemTexture[0];
                MainMaterialItemUI[3].sprite = MaterialItemTexture[1];

                MainMaterialItemUI[4].sprite = MaterialItemTexture[0];
                MainMaterialItemUI[5].sprite = MaterialItemTexture[2];

                //演算子表示
                for(int i = 0; i < 6; i++)
                {
                    OperatorUI[i].gameObject.SetActive(true);
                }

                //合成結果表示
                for (int i = 0; i < 3; i++)
                {
                    SynthesisResultUI[i].gameObject.SetActive(true);
                }

                //合成したことがあるなら表示
                //槍
                if (SynthesisFlag[0])
                {
                    SynthesisResultUI[0].sprite = SynthesisItemTexture[0];
                }
                else
                {
                    SynthesisResultUI[0].sprite = QuestionTexture;
                }

                //L字
                if (SynthesisFlag[1])
                {
                    SynthesisResultUI[1].sprite = SynthesisItemTexture[1];
                }
                else
                {
                    SynthesisResultUI[1].sprite = QuestionTexture;
                }

                //手裏槍
                if (SynthesisFlag[2])
                {
                    SynthesisResultUI[2].sprite = SynthesisItemTexture[2];
                }
                else
                {
                    SynthesisResultUI[2].sprite = QuestionTexture;
                }

                //Z字アイテム追加したなら
                if(ItemRecipeProtection.instance.GetAddItemFlagZ())
                {
                    MainMaterialItemUI[6].sprite = MaterialItemTexture[0];
                    MainMaterialItemUI[7].sprite = MaterialItemTexture[4];

                    OperatorUI[6].gameObject.SetActive(true);
                    OperatorUI[7].gameObject.SetActive(true);

                    //弓
                    if (SynthesisFlag[9])
                    {
                        SynthesisResultUI[3].sprite = SynthesisItemTexture[7];
                    }
                    else
                    {
                        SynthesisResultUI[3].sprite = QuestionTexture;
                    }
                }
                else
                {
                    MainMaterialItemUI[6].sprite = TransparentTexture;
                    MainMaterialItemUI[7].sprite = TransparentTexture;

                    OperatorUI[6].gameObject.SetActive(false);
                    OperatorUI[7].gameObject.SetActive(false);

                    SynthesisResultUI[3].sprite = TransparentTexture;
                }
            }

            //木
            if (selectedItem.itemData.name == "I02")
            {
                //素材アイテム表示
                MainMaterialItemUI[0].sprite = MaterialItemTexture[1];
                MainMaterialItemUI[1].sprite = MaterialItemTexture[0];

                MainMaterialItemUI[2].sprite = MaterialItemTexture[1];
                MainMaterialItemUI[3].sprite = MaterialItemTexture[0];

                MainMaterialItemUI[4].sprite = MaterialItemTexture[1];
                MainMaterialItemUI[5].sprite = MaterialItemTexture[2];

                //演算子表示
                for (int i = 0; i < 6; i++)
                {
                    OperatorUI[i].gameObject.SetActive(true);
                }

                //合成結果表示
                for (int i = 0; i < 3; i++)
                {
                    SynthesisResultUI[i].gameObject.SetActive(true);
                }

                //合成したことがあるなら表示
                //槍
                if (SynthesisFlag[0])
                {
                    SynthesisResultUI[0].sprite = SynthesisItemTexture[0];
                }
                else
                {
                    SynthesisResultUI[0].sprite = QuestionTexture;
                }

                //L字
                if (SynthesisFlag[1])
                {
                    SynthesisResultUI[1].sprite = SynthesisItemTexture[1];
                }
                else
                {
                    SynthesisResultUI[1].sprite = QuestionTexture;
                }

                //斧
                if (SynthesisFlag[3])
                {
                    SynthesisResultUI[2].sprite = SynthesisItemTexture[3];
                }
                else
                {
                    SynthesisResultUI[2].sprite = QuestionTexture;
                }

                //L字アイテム追加したなら
                if (ItemRecipeProtection.instance.GetAddItemFlagL())
                {
                    MainMaterialItemUI[6].sprite = MaterialItemTexture[1];
                    MainMaterialItemUI[7].sprite = MaterialItemTexture[3];

                    OperatorUI[6].gameObject.SetActive(true);
                    OperatorUI[7].gameObject.SetActive(true);

                    //鞭
                    if (SynthesisFlag[7])
                    {
                        SynthesisResultUI[3].sprite = SynthesisItemTexture[5];
                    }
                    else
                    {
                        SynthesisResultUI[3].sprite = QuestionTexture;
                    }
                }
                else
                {
                    MainMaterialItemUI[6].sprite = TransparentTexture;
                    MainMaterialItemUI[7].sprite = TransparentTexture;

                    OperatorUI[6].gameObject.SetActive(false);
                    OperatorUI[7].gameObject.SetActive(false);

                    SynthesisResultUI[3].sprite = TransparentTexture;
                }
            }

            //パイプ(T字)
            if (selectedItem.itemData.name == "I03")
            {
                //素材アイテム表示
                MainMaterialItemUI[0].sprite = MaterialItemTexture[2];
                MainMaterialItemUI[1].sprite = MaterialItemTexture[0];

                MainMaterialItemUI[2].sprite = MaterialItemTexture[2];
                MainMaterialItemUI[3].sprite = MaterialItemTexture[1];

                MainMaterialItemUI[4].sprite = TransparentTexture;
                MainMaterialItemUI[5].sprite = TransparentTexture;

                //演算子表示
                for (int i = 0; i < 6; i++)
                {
                    if(i < 4)
                    {
                        OperatorUI[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        OperatorUI[i].gameObject.SetActive(false);
                    }

                }

                //合成結果表示
                for (int i = 0; i < 3; i++)
                {
                    SynthesisResultUI[i].gameObject.SetActive(true);

                }

                //合成したことがあるなら表示
                //手裏槍
                if (SynthesisFlag[2])
                {
                    SynthesisResultUI[0].sprite = SynthesisItemTexture[2];
                }
                else
                {
                    SynthesisResultUI[0].sprite = QuestionTexture;
                }

                //斧
                if (SynthesisFlag[3])
                {
                    SynthesisResultUI[1].sprite = SynthesisItemTexture[3];
                }
                else
                {
                    SynthesisResultUI[1].sprite = QuestionTexture;
                }

               

                //L字アイテム追加したなら
                if (ItemRecipeProtection.instance.GetAddItemFlagL())
                {
                    MainMaterialItemUI[4].sprite = MaterialItemTexture[2];
                    MainMaterialItemUI[5].sprite = MaterialItemTexture[3];

                    OperatorUI[4].gameObject.SetActive(true);
                    OperatorUI[5].gameObject.SetActive(true);

               

                    MainMaterialItemUI[6].sprite = TransparentTexture;
                    MainMaterialItemUI[7].sprite = TransparentTexture;

                    OperatorUI[6].gameObject.SetActive(false);
                    OperatorUI[7].gameObject.SetActive(false);

                    SynthesisResultUI[3].sprite = TransparentTexture;

                    //棍棒
                    if (SynthesisFlag[6])
                    {
                        SynthesisResultUI[2].sprite = SynthesisItemTexture[4];
                    }
                    else
                    {
                        SynthesisResultUI[2].sprite = QuestionTexture;
                    }
                }
                else
                {
                    MainMaterialItemUI[6].sprite = TransparentTexture;
                    MainMaterialItemUI[7].sprite = TransparentTexture;

                    OperatorUI[6].gameObject.SetActive(false);
                    OperatorUI[7].gameObject.SetActive(false);

                    SynthesisResultUI[2].sprite = TransparentTexture;
                    SynthesisResultUI[3].sprite = TransparentTexture;
                }
            }

            //L字
            if (selectedItem.itemData.name == "I04")
            {
                //素材アイテム表示
                MainMaterialItemUI[0].sprite = MaterialItemTexture[3];
                MainMaterialItemUI[1].sprite = MaterialItemTexture[2];

                MainMaterialItemUI[2].sprite = MaterialItemTexture[3];
                MainMaterialItemUI[3].sprite = MaterialItemTexture[1];

                MainMaterialItemUI[4].sprite = MaterialItemTexture[3];

                //Z字アイテム追加したなら表示
                if (ItemRecipeProtection.instance.GetAddItemFlagZ())
                {
                    MainMaterialItemUI[5].sprite = MaterialItemTexture[4];
                }
                else
                {
                    MainMaterialItemUI[5].sprite = QuestionTexture;
                }


                //演算子表示
                for (int i = 0; i < 6; i++)
                {
                    OperatorUI[i].gameObject.SetActive(true);
                }


                //合成結果表示
                for (int i = 0; i < 3; i++)
                {
                    SynthesisResultUI[i].gameObject.SetActive(true);

                }

                //合成したことがあるなら表示
                //棍棒
                if (SynthesisFlag[6])
                {
                    SynthesisResultUI[0].sprite = SynthesisItemTexture[4];
                }
                else
                {
                    SynthesisResultUI[0].sprite = QuestionTexture;
                }

                //鞭
                if (SynthesisFlag[7])
                {
                    SynthesisResultUI[1].sprite = SynthesisItemTexture[5];
                }
                else
                {
                    SynthesisResultUI[1].sprite = QuestionTexture;
                }

                //人形
                if (SynthesisFlag[8])
                {
                    SynthesisResultUI[2].sprite = SynthesisItemTexture[6];
                }
                else
                {
                    SynthesisResultUI[2].sprite = QuestionTexture;
                }

                MainMaterialItemUI[6].sprite = TransparentTexture;
                MainMaterialItemUI[7].sprite = TransparentTexture;

                OperatorUI[6].gameObject.SetActive(false);
                OperatorUI[7].gameObject.SetActive(false);

                SynthesisResultUI[3].sprite = TransparentTexture;
            }

            //Z字
            if (selectedItem.itemData.name == "I05")
            {
                //素材アイテム表示
                MainMaterialItemUI[0].sprite = MaterialItemTexture[4];
                MainMaterialItemUI[1].sprite = MaterialItemTexture[0];

                MainMaterialItemUI[2].sprite = MaterialItemTexture[4];

                if (ItemRecipeProtection.instance.GetAddItemFlagL())
                {
                    MainMaterialItemUI[3].sprite = MaterialItemTexture[3];
                }
                else
                {
                    MainMaterialItemUI[3].sprite = QuestionTexture;
                }

                MainMaterialItemUI[4].sprite = TransparentTexture;
                MainMaterialItemUI[5].sprite = TransparentTexture;

                //演算子表示
                for (int i = 0; i < 6; i++)
                {
                    if(i < 4)
                    {
                        OperatorUI[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        OperatorUI[i].gameObject.SetActive(false);

                    }
                    

                }

                //合成結果表示
                for (int i = 0; i < 3; i++)
                {
                    if (i < 2)
                    {
                        SynthesisResultUI[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        SynthesisResultUI[i].gameObject.SetActive(false);

                    }
                        
                }

                //合成したことがあるなら表示

                //弓
                if (SynthesisFlag[9])
                {
                    SynthesisResultUI[0].sprite = SynthesisItemTexture[7];
                }
                else
                {
                    SynthesisResultUI[0].sprite = QuestionTexture;
                }

                //人形
                if (SynthesisFlag[8])
                {
                    SynthesisResultUI[1].sprite = SynthesisItemTexture[6];
                }
                else
                {
                    SynthesisResultUI[1].sprite = QuestionTexture;
                }


                


                MainMaterialItemUI[6].sprite = TransparentTexture;
                MainMaterialItemUI[7].sprite = TransparentTexture;

                OperatorUI[6].gameObject.SetActive(false);
                OperatorUI[7].gameObject.SetActive(false);

                SynthesisResultUI[3].sprite = TransparentTexture;
            }

            //槍
            if (selectedItem.itemData.name == "M01")
            {
                //素材アイテム表示
                MainMaterialItemUI[0].sprite = SynthesisItemTexture[0];
                MainMaterialItemUI[1].sprite = QuestionTexture;

                MainMaterialItemUI[2].sprite = TransparentTexture;
                MainMaterialItemUI[3].sprite = TransparentTexture;

                MainMaterialItemUI[4].sprite = TransparentTexture;
                MainMaterialItemUI[5].sprite = TransparentTexture;

              

                //演算子表示
                for (int i = 0; i < 6; i++)
                {
                    if (i < 2)
                    {
                        OperatorUI[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        OperatorUI[i].gameObject.SetActive(false);
                    }

                }

                //合成結果表示
                for (int i = 0; i < 3; i++)
                {
                    if (i < 1)
                    {
                        SynthesisResultUI[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        SynthesisResultUI[i].gameObject.SetActive(false);
                    }

                }

                //合成したことがあるなら表示

                //L字
                if (SynthesisFlag[1])
                {
                    MainMaterialItemUI[1].sprite = SynthesisItemTexture[1];
                } 
                else
                {
                    MainMaterialItemUI[1].sprite = QuestionTexture;
                }

                //葉切包丁
                if (SynthesisFlag[4])
                {
                    SynthesisResultUI[0].sprite = MoreSynthesisItemTexture[0];
                }
                else
                {
                    SynthesisResultUI[0].sprite = QuestionTexture;
                }

               

                MainMaterialItemUI[6].sprite = TransparentTexture;
                MainMaterialItemUI[7].sprite = TransparentTexture;

                OperatorUI[6].gameObject.SetActive(false);
                OperatorUI[7].gameObject.SetActive(false);

                SynthesisResultUI[3].sprite = TransparentTexture;
            }

            //ダガー
            if (selectedItem.itemData.name == "M02")
            {
                //素材アイテム表示
                MainMaterialItemUI[0].sprite = SynthesisItemTexture[1];
                MainMaterialItemUI[1].sprite = QuestionTexture;

                MainMaterialItemUI[2].sprite = TransparentTexture;
                MainMaterialItemUI[3].sprite = TransparentTexture;

                MainMaterialItemUI[4].sprite = TransparentTexture;
                MainMaterialItemUI[5].sprite = TransparentTexture;

                //演算子表示
                for (int i = 0; i < 6; i++)
                {
                    if (i < 2)
                    {
                        OperatorUI[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        OperatorUI[i].gameObject.SetActive(false);
                    }

                }

                //合成結果表示
                for (int i = 0; i < 3; i++)
                {
                    if (i < 1)
                    {
                        SynthesisResultUI[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        SynthesisResultUI[i].gameObject.SetActive(false);
                    }

                }

                //合成したことがあるなら表示
                //槍
                if (SynthesisFlag[0])
                {
                    MainMaterialItemUI[1].sprite = SynthesisItemTexture[0];
                }
                else
                {
                    MainMaterialItemUI[1].sprite = QuestionTexture;
                }

                //葉切包丁
                if (SynthesisFlag[4])
                {
                    SynthesisResultUI[0].sprite = MoreSynthesisItemTexture[0];
                }
                else
                {
                    SynthesisResultUI[0].sprite = QuestionTexture;
                }

                //鞭
                //if(SynthesisFlag[7])
                //{
                //    MainMaterialItemUI[3].sprite = SynthesisItemTexture[5];
                //}
                //else
                //{
                //    MainMaterialItemUI[3].sprite = QuestionTexture;
                //}

                ////笛
                //if (SynthesisFlag[10])
                //{
                //    SynthesisResultUI[1].sprite = MoreSynthesisItemTexture[2];
                //}
                //else
                //{
                //    SynthesisResultUI[1].sprite = QuestionTexture;
                //}

                SynthesisResultUI[1].sprite = QuestionTexture;
                SynthesisResultUI[2].sprite = TransparentTexture;

                MainMaterialItemUI[6].sprite = TransparentTexture;
                MainMaterialItemUI[7].sprite = TransparentTexture;

                OperatorUI[6].gameObject.SetActive(false);
                OperatorUI[7].gameObject.SetActive(false);

                SynthesisResultUI[3].sprite = TransparentTexture;
            }

           
                //手裏槍
            //if (selectedItem.itemData.name == "M04")
            //{
            //    //素材アイテム表示
            //    MainMaterialItemUI[0].sprite = SynthesisItemTexture[2];
            //    MainMaterialItemUI[1].sprite = QuestionTexture;

            //    MainMaterialItemUI[2].sprite = SynthesisItemTexture[2];
            //    MainMaterialItemUI[3].sprite = QuestionTexture;

            //    MainMaterialItemUI[4].sprite = TransparentTexture;
            //    MainMaterialItemUI[5].sprite = TransparentTexture;

            //    //演算子表示
            //    for (int i = 0; i < 6; i++)
            //    {
            //        if (i < 4)
            //        {
            //            OperatorUI[i].gameObject.SetActive(true);
            //        }
            //        else
            //        {
            //            OperatorUI[i].gameObject.SetActive(false);
            //        }

            //    }

            //    //合成結果表示
            //    for (int i = 0; i < 3; i++)
            //    {
            //        if (i < 2)
            //        {
            //            SynthesisResultUI[i].gameObject.SetActive(true);
            //        }
            //        else
            //        {
            //            SynthesisResultUI[i].gameObject.SetActive(false);
            //        }

            //    }

            //    //合成したことがあるなら表示
            //    //斧
            //    if (SynthesisFlag[3])
            //    {
            //        MainMaterialItemUI[1].sprite = SynthesisItemTexture[3];
            //    }
            //    else
            //    {
            //        MainMaterialItemUI[1].sprite = QuestionTexture;
            //    }

            //    //エクスカリバー
            //    if (SynthesisFlag[5])
            //    {
            //        SynthesisResultUI[0].sprite = MoreSynthesisItemTexture[1];
            //    }
            //    else
            //    {
            //        SynthesisResultUI[0].sprite = QuestionTexture;
            //    }

            //    //人形
            //    if (SynthesisFlag[8])
            //    {
            //        MainMaterialItemUI[1].sprite = SynthesisItemTexture[6];
            //    }
            //    else
            //    {
            //        MainMaterialItemUI[1].sprite = QuestionTexture;
            //    }

            //    //王冠
            //    if (SynthesisFlag[11])
            //    {
            //        SynthesisResultUI[1].sprite = MoreSynthesisItemTexture[3];
            //    }
            //    else
            //    {
            //        SynthesisResultUI[1].sprite = QuestionTexture;
            //    }


            //    SynthesisResultUI[1].sprite = QuestionTexture;
            //    SynthesisResultUI[2].sprite = QuestionTexture;

            //    MainMaterialItemUI[6].sprite = TransparentTexture;
            //    MainMaterialItemUI[7].sprite = TransparentTexture;

            //    OperatorUI[6].gameObject.SetActive(false);
            //    OperatorUI[7].gameObject.SetActive(false);

            //    SynthesisResultUI[3].sprite = TransparentTexture;
            //}

            //斧
            //if (selectedItem.itemData.name == "M05")
            //{
            //    //素材アイテム表示
            //    MainMaterialItemUI[0].sprite = SynthesisItemTexture[3];
            //    MainMaterialItemUI[1].sprite = QuestionTexture;

            //    MainMaterialItemUI[2].sprite = TransparentTexture;
            //    MainMaterialItemUI[3].sprite = TransparentTexture;

            //    MainMaterialItemUI[4].sprite = TransparentTexture;
            //    MainMaterialItemUI[5].sprite = TransparentTexture;

            //    //演算子表示
            //    for (int i = 0; i < 6; i++)
            //    {
            //        if (i < 2)
            //        {
            //            OperatorUI[i].gameObject.SetActive(true);
            //        }
            //        else
            //        {
            //            OperatorUI[i].gameObject.SetActive(false);
            //        }

            //    }

            //    //合成結果表示
            //    for (int i = 0; i < 3; i++)
            //    {
            //        if (i < 1)
            //        {
            //            SynthesisResultUI[i].gameObject.SetActive(true);
            //        }
            //        else
            //        {
            //            SynthesisResultUI[i].gameObject.SetActive(false);
            //        }

            //    }

            //    //合成したことがあるなら表示

            //    //手裏槍
            //    if (SynthesisFlag[2])
            //    {
            //        MainMaterialItemUI[1].sprite = SynthesisItemTexture[2];
            //    }
            //    else
            //    {
            //        MainMaterialItemUI[1].sprite = QuestionTexture;
            //    }

            //    //エクスカリバー
            //    if (SynthesisFlag[5])
            //    {
            //        SynthesisResultUI[0].sprite = MoreSynthesisItemTexture[1];
            //    }
            //    else
            //    {
            //        SynthesisResultUI[0].sprite = QuestionTexture;
            //    }

            //    SynthesisResultUI[1].sprite = QuestionTexture;
            //    SynthesisResultUI[2].sprite = QuestionTexture;

            //    MainMaterialItemUI[6].sprite = TransparentTexture;
            //    MainMaterialItemUI[7].sprite = TransparentTexture;

            //    OperatorUI[6].gameObject.SetActive(false);
            //    OperatorUI[7].gameObject.SetActive(false);

            //    SynthesisResultUI[3].sprite = TransparentTexture;
            //}

            //鞭
            //if (selectedItem.itemData.name == "M08")
            //{
            //    //素材アイテム表示
            //    MainMaterialItemUI[0].sprite = SynthesisItemTexture[5];
            //    MainMaterialItemUI[1].sprite = QuestionTexture;

            //    MainMaterialItemUI[2].sprite = TransparentTexture;
            //    MainMaterialItemUI[3].sprite = TransparentTexture;

            //    MainMaterialItemUI[4].sprite = TransparentTexture;
            //    MainMaterialItemUI[5].sprite = TransparentTexture;

            //    //演算子表示
            //    for (int i = 0; i < 6; i++)
            //    {
            //        if (i < 2)
            //        {
            //            OperatorUI[i].gameObject.SetActive(true);
            //        }
            //        else
            //        {
            //            OperatorUI[i].gameObject.SetActive(false);
            //        }

            //    }

            //    //合成結果表示
            //    for (int i = 0; i < 3; i++)
            //    {
            //        if (i < 1)
            //        {
            //            SynthesisResultUI[i].gameObject.SetActive(true);
            //        }
            //        else
            //        {
            //            SynthesisResultUI[i].gameObject.SetActive(false);
            //        }

            //    }

            //    //合成したことがあるなら表示

            //    //ダガー
            //    if (SynthesisFlag[1])
            //    {
            //        MainMaterialItemUI[1].sprite = SynthesisItemTexture[1];
            //    }
            //    else
            //    {
            //        MainMaterialItemUI[1].sprite = QuestionTexture;
            //    }

            //    //笛
            //    if (SynthesisFlag[10])
            //    {
            //        SynthesisResultUI[0].sprite = MoreSynthesisItemTexture[2];
            //    }
            //    else
            //    {
            //        SynthesisResultUI[0].sprite = QuestionTexture;
            //    }

            //    SynthesisResultUI[1].sprite = QuestionTexture;
            //    SynthesisResultUI[2].sprite = QuestionTexture;

            //    MainMaterialItemUI[6].sprite = TransparentTexture;
            //    MainMaterialItemUI[7].sprite = TransparentTexture;

            //    OperatorUI[6].gameObject.SetActive(false);
            //    OperatorUI[7].gameObject.SetActive(false);

            //    SynthesisResultUI[3].sprite = TransparentTexture;
            //}

            ////人形
            //if (selectedItem.itemData.name == "M09")
            //{
            //    //素材アイテム表示
            //    MainMaterialItemUI[0].sprite = SynthesisItemTexture[6];
            //    MainMaterialItemUI[1].sprite = QuestionTexture;

            //    MainMaterialItemUI[2].sprite = TransparentTexture;
            //    MainMaterialItemUI[3].sprite = TransparentTexture;

            //    MainMaterialItemUI[4].sprite = TransparentTexture;
            //    MainMaterialItemUI[5].sprite = TransparentTexture;

            //    //演算子表示
            //    for (int i = 0; i < 6; i++)
            //    {
            //        if (i < 2)
            //        {
            //            OperatorUI[i].gameObject.SetActive(true);
            //        }
            //        else
            //        {
            //            OperatorUI[i].gameObject.SetActive(false);
            //        }

            //    }

            //    //合成結果表示
            //    for (int i = 0; i < 3; i++)
            //    {
            //        if (i < 1)
            //        {
            //            SynthesisResultUI[i].gameObject.SetActive(true);
            //        }
            //        else
            //        {
            //            SynthesisResultUI[i].gameObject.SetActive(false);
            //        }

            //    }

            //    //合成したことがあるなら表示

            //    //手裏槍
            //    if (SynthesisFlag[2])
            //    {
            //        MainMaterialItemUI[1].sprite = SynthesisItemTexture[2];
            //    }
            //    else
            //    {
            //        MainMaterialItemUI[1].sprite = QuestionTexture;
            //    }

            //    //王冠
            //    if (SynthesisFlag[11])
            //    {
            //        SynthesisResultUI[0].sprite = MoreSynthesisItemTexture[3];
            //    }
            //    else
            //    {
            //        SynthesisResultUI[0].sprite = QuestionTexture;
            //    }

            //    SynthesisResultUI[1].sprite = QuestionTexture;
            //    SynthesisResultUI[2].sprite = QuestionTexture;

            //    MainMaterialItemUI[6].sprite = TransparentTexture;
            //    MainMaterialItemUI[7].sprite = TransparentTexture;

            //    OperatorUI[6].gameObject.SetActive(false);
            //    OperatorUI[7].gameObject.SetActive(false);

            //    SynthesisResultUI[3].sprite = TransparentTexture;
            //}

        }
        else
        {
            Recipe.gameObject.SetActive(false);
        }

    }

    //セッター
    public void SetSynthesisFlag(int num)
    {
        SynthesisFlag[num] = true;
    }
}
