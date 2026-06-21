using UnityEditor;
using UnityEngine;

public class CursorScript : MonoBehaviour
{
    [Header("パーのカーソル")]
    [SerializeField] private Texture2D CursorP;

    [Header("グーのカーソル")]
    [SerializeField] private Texture2D CursorG;


    private bool Grab = false;  //掴んでいるかどうか

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.SetCursor(CursorP, Vector2.zero, CursorMode.Auto);

        Grab = false;
    }

    // Update is called once per frame
    void Update()
    {
        //カーソルの変更
        if (Grab)
        {
            Cursor.SetCursor(CursorG, Vector2.zero, CursorMode.Auto);

        }
        else
        {
            Cursor.SetCursor(CursorP, Vector2.zero, CursorMode.Auto);
        }
    }

    public void SetGrab(bool value)
    {
        Grab = value;
    }
}
