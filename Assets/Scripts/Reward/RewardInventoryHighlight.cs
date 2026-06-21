using UnityEngine;
/* =======================================
   このスクリプトをつけるのはsecenに1つ
 ======================================= */


public class RewardInventoryHighlight : MonoBehaviour
{
    [SerializeField] RectTransform highlightPrefab;
    [SerializeField] GameObject highlightFile;

    RectTransform[] highlightPrefabs;
    [SerializeField] int maxWidth, maxHeight;

    ItemData oldItemData;
    int oldCom;

    public void Init()
    {
        highlightPrefabs = new RectTransform[maxWidth * maxHeight];

        for (int i = 0; i < highlightPrefabs.Length; i++)
        {
            GameObject CreatePrefab = Instantiate(highlightPrefab.gameObject);
            CreatePrefab.name = "h_" + i.ToString();

            highlightPrefabs[i] = CreatePrefab.GetComponent<RectTransform>();

            CreatePrefab.GetComponent<UnityEngine.UI.Image>().enabled = false;

            highlightPrefabs[i].SetParent(highlightFile.transform);
        }
    }

    /*
     * オンオフ
     */
    public void Show(bool b)
    {
        foreach (var prefab in highlightPrefabs)
        {
            prefab.gameObject.GetComponent<UnityEngine.UI.Image>().enabled = b;
        }
    }

    public void Show(bool b, int num)
    {
        for (int i = 0; i < num; i++)
        {
            highlightPrefabs[i].gameObject.GetComponent<UnityEngine.UI.Image>().enabled = b;
        }
    }

    /*
     * サイズ変更
     */
    public void SetSize(InventoryItem targetItem)
    {
        /*Vector2 size = new Vector2();
        size.x = targetItem.WIDTH * ItemGrid.tileSizeWidth;
        size.y = targetItem.HEIGHT * ItemGrid.tileSizeHeight;
        highlightPrefab.sizeDelta = size;*/

        int count = 0;
        for (int x = 0; x < targetItem.WIDTH; x++)
        {
            for (int y = 0; y < targetItem.HEIGHT; y++)
            {
                if (targetItem.CheckCompositionPosi(x, y))
                {
                    highlightPrefabs[count].localPosition = new Vector2(x * ItemGrid.tileSizeWidth, -y * ItemGrid.tileSizeHeight);
                    count++;
                }
            }
        }
    }

    /*
     * ポジション変更
     */
    public void SetPosition(RewardItemGrid targetGrid, InventoryItem targetItem, int posX, int posY)
    {
        if (oldItemData != targetItem.itemData)
        {
            Show(false, oldCom);
            Show(true, targetItem.COMPOSITION);
        }

        int count = 0;
        for (int y = 0; y < targetItem.HEIGHT; y++)
        {
            for (int x = 0; x < targetItem.WIDTH; x++)
            {
                bool check = true;
                foreach (var reposi in targetItem.REMOVEPOSI)
                {
                    if (reposi.x == x && reposi.y == y)
                    {
                        check = false;
                        //Debug.Log(x + " " + y);
                        break;
                    }
                }
                if (!check) continue;

                Vector2 pos = targetGrid.CalculatePositionOnGrid(
                    targetItem,
                    posX,
                    posY);

                highlightPrefabs[count].localPosition =
                    new Vector3(
                        (x * 100) /*+ (50) */+ (pos.x) - (targetItem.WIDTH / 2 * 100) + ((float)(targetItem.WIDTH + 1) % 2) * 50,
                        (-y * 100) /*- (50) */+ (pos.y) + (targetItem.HEIGHT / 2 * 100) - ((float)(targetItem.HEIGHT + 1) % 2) * 50, 0);
                count++;
            }
        }

        oldItemData = targetItem.itemData;
        oldCom = targetItem.COMPOSITION;
    }


    /*
     * targetGridの子になる
     */
    public void SetParent(ItemGrid targetGrid)
    {
        if (targetGrid == null) { return; }
        highlightFile.transform.SetParent(targetGrid.GetComponent<RectTransform>());
        highlightFile.transform.SetAsLastSibling();
    }
}