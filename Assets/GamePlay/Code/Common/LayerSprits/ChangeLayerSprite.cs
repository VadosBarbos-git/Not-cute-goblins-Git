
using Unity.Burst;
using UnityEngine;

public class ChangeLayerSprite : MonoBehaviour
{
    public bool PosInYOrZ = true;
    public bool ImWalkingObject = false;
    public Transform transformCurent;
    private SpriteRenderer sprite;
    public float modPosYZ = 0;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        if (transformCurent == null)
            transformCurent = transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (PosInYOrZ)
        {
            if (ImWalkingObject)
                sprite.sortingOrder = (int)-((transform.position.y - 0.1 + modPosYZ) * 10);
            else
                sprite.sortingOrder = (int)-((transform.position.y + modPosYZ) * 10);

        }
        else
        {
            if (ImWalkingObject)
                sprite.sortingOrder = (int)-((transform.position.z - 0.1 + modPosYZ) * 10);
            else
                sprite.sortingOrder = (int)-((transform.position.z + modPosYZ) * 10);
        }
    }
}
