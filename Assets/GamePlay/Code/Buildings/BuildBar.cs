using UnityEngine;

public class BuildBar : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer MainBar;
    public void ChangeBuildBar(float value)
    {
        Vector3 scale = MainBar.transform.localScale;
        scale.x = Mathf.Clamp(value, 0, 1);
        MainBar.transform.localScale = scale;
    }
}
