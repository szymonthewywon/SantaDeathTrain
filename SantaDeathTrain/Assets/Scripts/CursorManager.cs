using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public Texture2D tex;
    public Texture2D grabTex;
    private bool m1;
    
    private void Update()
    {
        if (m1)
        {
            Cursor.SetCursor(grabTex, new Vector2(100f, 100f), CursorMode.ForceSoftware);
        }
        else { Cursor.SetCursor(tex, new Vector2(100f, 100f), CursorMode.ForceSoftware); }

        if (Input.GetMouseButtonDown(0))
        {
            m1 = true;
        }
        else if (Input.GetMouseButtonUp(0)) 
        {
            m1 = false;
        }
    }
}
