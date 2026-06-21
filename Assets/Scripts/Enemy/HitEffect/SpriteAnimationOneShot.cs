using UnityEngine;

public class SpriteAnimationOneShot : MonoBehaviour
{
    private void Destroy()
    {
        Destroy(gameObject);
    }
}
