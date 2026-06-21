using System.Collections.Generic;
using UnityEngine;

/*===============================
 * 1アイテムに1つ付ける
 ===============================*/

/*
 * I01
 * I02
 * I03
 * 
 * M_I01_I02
 */

public class InventoryItem : MonoBehaviour
{
    public ItemData itemData;
    public List<GameObject> MultiItem;
    public List<Vector2Int> MultiItem_diff;
    ItemGrid nowGrid;

    // 回転対策 //変更_ver6
    public int HEIGHT
    {
        get
        {
            if (rotated == false)
            {
                return itemData.height;
            }
            return itemData.width;
        }
    }
    public int WIDTH
    {
        get
        {
            if (rotated == false)
            {
                return itemData.width;
            }
            return itemData.height;
        }
    }
    public List<Vector2Int> REMOVEPOSI
    {
        get
        {
            List<Vector2Int> removePosition = new();

            switch ((int)GetComponent<RectTransform>().eulerAngles.z)
            {
                case 0:
                    removePosition = itemData.RemovePosition;
                    break;

                case 270:
                    removePosition = RotateRemovePosition(1);
                    break;

                case 180:
                    removePosition = RotateRemovePosition(2);
                    break;

                case 90:
                    removePosition = RotateRemovePosition(3);
                    break;

                default:
                    break;
            }

            return removePosition;
        }
    }
    private List<Vector2Int> RotateRemovePosition(int num)
    {
        List<Vector2Int> removePosi = new(itemData.RemovePosition);
        Vector2Int Size = new(itemData.width, itemData.height);

        // 回数分
        for (int i = 0; i < num; i++)
        {
            int count = 0;
            List<Vector2Int> newremovePosi = new();
            // 時計回り
            for (int x = 0; x < Size.x; x++)
            {
                for (int y = 0; y < Size.y; y++)
                {
                    foreach (var posi in removePosi)
                        if (posi == new Vector2Int(x, y))
                        {
                            newremovePosi.Add(new Vector2Int((Size.y - 1) - y, x));
                            count++;
                            break;
                        }
                    if (count == removePosi.Count) break;
                }
                if (count == removePosi.Count) break;
            }

            removePosi = new(newremovePosi);
            Size = new(Size.y, Size.x);
        }

        return removePosi;
    }

    public int COMPOSITION
    {
        get
        {
            return (itemData.width * itemData.height) - itemData.RemovePosition.Count;
        }
    }
    public bool CheckCompositionPosi(int x, int y)
    {
        foreach (var reposi in itemData.RemovePosition)
        {
            if (reposi.x == x && reposi.y == y) return false;
        }

        return true;
    }

    // 専有してるブロックの起点
    public int onGridPositionX;
    public int onGridPositionY;

    public bool rotated = false;

    // バフデバフ
    bool fire = false;
    bool slotLock = false;

    float timer = 0;
    bool checkAnimator = false; // エフェクト削除

    bool canUse = false;


    private void FixedUpdate()
    {
        // 時間計測
        if (fire || slotLock) timer += Time.deltaTime;

        if (fire)
        {
            // 5秒燃える
            if (timer < 5)
            {
                GetComponent<UnityEngine.UI.Image>().color = new Color32(255, 255, 255, (byte)((5.0f - timer) * 45));
            }
            // 5秒経ったら削除
            else
            {
                // プレイヤーの足止め
                Debug.Log("炎解除");

                GameObject child = transform.GetChild(0).gameObject;
                child.GetComponent<Animator>().SetBool("end", true);
                checkAnimator = true;
            }
        }

        if (slotLock)
        {
            // 解除
            if (5 < timer)
            {
                timer = 0;
                GameObject child = transform.GetChild(0).gameObject;
                child.GetComponent<Animator>().SetBool("end", true);
                checkAnimator = true;
            }
        }

        if (checkAnimator)
        {
            if (fire)
            {
                fire = false;

                GameObject child = transform.GetChild(0).gameObject;
                if (child.GetComponent<Animator>().GetBool("destoroy"))
                {
                    Destroy(child);
                    checkAnimator = false;
                }
                if (nowGrid) nowGrid.CleanGridReference(this);
                Destroy(gameObject);
            }
            else if (slotLock)
            {
                Debug.Log("ロック解除");

                //ロック解除アニメーションが終わったら削除      //追加（カイト）
                if ( 1.1f < timer)
                {
                    slotLock = false;
                    GameObject child = transform.GetChild(0).gameObject;
                    if (child.GetComponent<Animator>().GetBool("end"))
                    {
                        Destroy(child);
                        checkAnimator = false;
                    }
                }

               
            }
        }
    }

    // ItemData設定
    internal void Set(ItemData itemData)
    {
        this.itemData = itemData;

        GetComponent<UnityEngine.UI.Image>().sprite = itemData.itemIcon;

        Vector2 size = new();
        size.x = itemData.width * ItemGrid.tileSizeWidth;
        size.y = itemData.height * ItemGrid.tileSizeHeight;
        GetComponent<RectTransform>().sizeDelta = size;

        SetMultiItem(this.gameObject);
    }

    // 回転制御
    internal void Rotate()
    {
        // 変更_ver3
        RectTransform thisrect = this.GetComponent<RectTransform>();

        thisrect.rotation = Quaternion.Euler(0, 0, (int)thisrect.eulerAngles.z - 90);

        rotated = !rotated;
    }

    internal void SetMultiItem(GameObject ObjectItem)
    {
        MultiItem.Add(ObjectItem);
    }
    internal List<GameObject> GetMultiItem()
    {
        return MultiItem;
    }

    internal void SetDiff(Vector2Int diff)
    {
        MultiItem_diff.Add(diff);
    }
    internal List<Vector2Int> GetDiff()
    {
        return MultiItem_diff;
    }

    internal void SetCanUse(bool n)
    {
        canUse = n;
    }
    internal bool GetCanUse()
    {
        return canUse;
    }

    // 着火
    internal bool GetFire()
    {
        return fire;
    }
    internal void SetFire(bool n)
    {
        fire = n;
    }
    // アイテムロック
    internal bool GetSlotLock()
    {
        return slotLock;
    }
    internal void SetSlotLock(bool n)
    {
        slotLock = n;
    }

    internal void SetNowGrid(ItemGrid n)
    {
        nowGrid = n;
    }


}
