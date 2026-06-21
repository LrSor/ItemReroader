using UnityEngine;

public class EffectManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("Destroy", 1.0f);
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    private void Destroy()
    {
        Destroy(gameObject);
    }

}
