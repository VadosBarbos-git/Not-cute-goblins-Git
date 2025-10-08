using UnityEngine;

public class CloseScene : MonoBehaviour
{
    public OpenStartPanel panel;
    
    public void Close()
    {
        panel.LoadSameScene();
    }
}
