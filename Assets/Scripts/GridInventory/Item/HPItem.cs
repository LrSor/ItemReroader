using UnityEngine;

public class HPItem : MonoBehaviour
{
    [SerializeField] int num = 0;

    public int GetNum()
    {
        return num;
    }
    public void SetNum(int hp)
    {
        num = hp;
    }
}
