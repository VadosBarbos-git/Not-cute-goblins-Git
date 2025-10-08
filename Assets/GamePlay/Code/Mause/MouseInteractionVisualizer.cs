 
using UnityEngine;
using Zenject;

public class MouseInteractionVisualizer : MonoBehaviour, IStartSystem
{
    private LineRenderer lineRenderer;
    [Inject]
    private void Construct(GameLiveRuner gameLive)
    {
        gameLive.RegisterYourself(this);
    }
    public void StartVoid()
    {
        lineRenderer = transform.GetComponent<LineRenderer>();
    }

    public void SetLineTrue() => lineRenderer.enabled = true;
    public void SetLineFalse() => lineRenderer.enabled = false;
    public void LineUpdate(Vector3 start, Vector3 end)
    {

        Vector3[] corners = GetScreenCorners(start, end);
        for (int i = 0; i < 4; i++)
        {
            lineRenderer.SetPosition(i, Camera.main.ScreenToWorldPoint(corners[i]));
        }
        lineRenderer.SetPosition(4, lineRenderer.GetPosition(0)); // Замыкаем линию

    }
    Vector3[] GetScreenCorners(Vector3 start, Vector3 end)
    {
        Vector3[] corners = new Vector3[4];

        corners[0] = new Vector3(start.x, start.y, Camera.main.nearClipPlane);
        corners[1] = new Vector3(start.x, end.y, Camera.main.nearClipPlane);
        corners[2] = new Vector3(end.x, end.y, Camera.main.nearClipPlane);
        corners[3] = new Vector3(end.x, start.y, Camera.main.nearClipPlane);

        return corners;
    }

}
