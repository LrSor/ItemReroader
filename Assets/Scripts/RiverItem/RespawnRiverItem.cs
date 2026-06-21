using UnityEngine;
using UnityEngine.Audio;

public class RespawnRiverItem : MonoBehaviour
{
    [SerializeField] GameObject prItemImage;
    [SerializeField] int speed;

    [Header("アイテムを取る効果音")]
    [SerializeField] private AudioClip PickUpSound;
    AudioSource audioSource;

    InventoryProtection Protection;
    RectTransform rectTransform;
    float timer;
    int max;

    void Start()
    {
        Protection = GameObject.Find("DontDestroyProtection").GetComponent<InventoryProtection>();
        rectTransform = GetComponent<RectTransform>();
        audioSource = GetComponent<AudioSource>();
        timer = 0;
        max = Protection.GetRandomItemList_I().Count;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (1 < timer / 2)
        {
            GameObject instantObject = Instantiate(prItemImage);

            RectTransform prRect = instantObject.GetComponent<RectTransform>();
            prRect.SetParent(rectTransform);
            prRect.localPosition = new();

            MoveReverItem moveReverItem = instantObject.GetComponent<MoveReverItem>();
            moveReverItem.speed = speed;
            moveReverItem.SetImage(Protection.GetRandomItemList_I()[Random.Range(0, max)]);
            moveReverItem.SetRespawnRiverItem(this);

            timer = 0;
        }
    }

    public void SoundPickUp()
    {
        audioSource.PlayOneShot(PickUpSound);
    }
}
