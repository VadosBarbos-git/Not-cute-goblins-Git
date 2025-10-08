
using Unity.Cinemachine;
using UnityEngine;
using Zenject;

public class CameraMove : MonoBehaviour, IUpdateSystem, IStartSystem
{
    [Range(5, 8f)]
    public float SpeedWASD = 7f;
    public float SpeedWheel = 72f;

    public float SpeedZoom = 10;
    public Vector2 normalOrtograficSize = new Vector2(7, 10);
    public Vector2 MaxMovePos = new Vector2(-11, 11);
    private Vector3 lastMousePosition;
    private CinemachineCamera camera;

    [Inject]
    private void Construct(GameLiveRuner gameLive)
    {
        gameLive.RegisterYourself(this);

    }
    public void StartVoid()
    {
        camera = transform.GetComponent<CinemachineCamera>();
    }
    public void UpdateVoid()
    {
        Vector2 direction = inputAxis();
        Vector2 targetpos = (Vector2)transform.position + direction;

        float sizeCamera = camera.Lens.OrthographicSize;

        wheelMouse(sizeCamera);
        zoom();

        if (lastMousePosition == Vector3.zero)
        {
            moveLerp(targetpos, sizeCamera);
        }
    }
    private void wheelMouse(float size)
    {
        if (Input.GetMouseButtonDown(2)) // 2 = колесико мыши
        {
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(2)) // Пока зажато колесико
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            transform.position -= new Vector3(delta.x, delta.y, 0) * SpeedWheel;
            lastMousePosition = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(2))
        {
            lastMousePosition = Vector3.zero;
        }
    }
    private void moveLerp(Vector2 targetpos, float size)
    {
        float minmovPos = MaxMovePos.x + (size / 2) + (size / 10);
        float maxmovPos = MaxMovePos.y - (size / 2) - (size / 10);
        float modSpeed = SpeedWASD + ((SpeedWASD + 1) * (size - normalOrtograficSize.x) / (normalOrtograficSize.y - normalOrtograficSize.x));
        Vector3 pos = Vector3.Lerp(transform.position, targetpos, modSpeed * Time.deltaTime);
        pos = new Vector3(Mathf.Clamp(pos.x, minmovPos, maxmovPos), Mathf.Clamp(pos.y, minmovPos, maxmovPos), transform.position.z);
        transform.position = pos;
    }
    private void zoom()
    {
        float curent = camera.Lens.OrthographicSize;
        float target = Mathf.Clamp(curent - Input.GetAxis("Mouse ScrollWheel") * SpeedZoom, normalOrtograficSize.x, normalOrtograficSize.y);
        float val = 0;
        camera.Lens.OrthographicSize = Mathf.SmoothDamp(curent, target, ref val, 2 * Time.deltaTime);
    }
    private Vector2 inputAxis()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        return new Vector2(horizontal, vertical).normalized;
    }


}
