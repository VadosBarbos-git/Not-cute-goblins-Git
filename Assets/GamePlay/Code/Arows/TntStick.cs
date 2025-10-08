using UnityEngine;

public class TntStick : Ammunition
{
    public float rotationSpeed = 10;
    protected override void rotation()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }
}
