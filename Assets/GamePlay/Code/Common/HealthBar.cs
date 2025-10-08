using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer MainBar;
    public void ChangeHealthBar(float value)
    {
        Vector3 scale = MainBar.transform.localScale;
        scale.x = Mathf.Clamp(value, 0, 1);
        MainBar.transform.localScale = scale;
    }
}
