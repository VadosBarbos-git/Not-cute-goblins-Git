using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer), typeof(CapsuleCollider2D), typeof(Rigidbody2D))]

public class Borders : MonoBehaviour
{
    public int circleSegments = 10;
    public int OrderLayerLiner = -30;
    private LineRenderer lineRenderer;
    private CapsuleCollider2D capsule;
    private Rigidbody2D rigidbody;
    private List<Collider2D> Colliders = new();
    public bool TrigerWithOtherBorders => Colliders.Count > 0;

    void OnEnable()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        capsule = GetComponent<CapsuleCollider2D>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.sortingOrder = OrderLayerLiner;
        rigidbody.bodyType = RigidbodyType2D.Kinematic;
        rigidbody.freezeRotation = true;
        capsule.isTrigger = true;
        DrawCapsule();
        StartCoroutine(Drow());
    }
    public void SetOrderLayer(int order)
    {
        lineRenderer.sortingOrder = order;
    }
    void OnDestroy()
    {
        StopAllCoroutines();
    }
    IEnumerator Drow()
    {
        lineRenderer.enabled = false;
        while (true)
        {

            if (SketchTower.Instance != null && SketchTower.Instance.BuildBlockMouse)
            {
                lineRenderer.enabled = true;
            }
            else
            {
                lineRenderer.enabled = false;
            }


            yield return null;
            yield return null;
        }
    }
    void DrawCapsule()
    {
        float radius = capsule.size.y / 2f; // Только вертикальные Capsule поддерживаются тут
        float width = capsule.size.x;
        float height = capsule.size.y - 2 * radius;
        Vector3 offset = capsule.offset;

        Vector3[] points = new Vector3[(circleSegments + 1) * 2 + 2];

        int i = 0;

        // Верхняя полукруглая часть
        for (int seg = 0; seg <= circleSegments; seg++)
        {
            float angle = Mathf.PI * (seg / (float)circleSegments);
            float x = Mathf.Cos(angle) * width / 2;
            float y = Mathf.Sin(angle) * radius + height / 2;
            points[i++] = new Vector3(x, y, 0) + offset;
        }

        // Нижняя полукруглая часть
        for (int seg = 0; seg <= circleSegments; seg++)
        {
            float angle = Mathf.PI * (seg / (float)circleSegments);
            float x = Mathf.Cos(angle) * width / 2;
            float y = -Mathf.Sin(angle) * radius - height / 2;
            points[i++] = new Vector3(x, y, 0) + offset;
        }

        // Замыкаем линию
        points[i++] = points[0];

        lineRenderer.positionCount = i;
        lineRenderer.loop = true;
        lineRenderer.useWorldSpace = false;
        lineRenderer.SetPositions(points);

        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.yellow;
        lineRenderer.endColor = Color.yellow;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Borders>() != null)
            Colliders.Add(collision);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Borders>() != null)
        {
            int index = Colliders.IndexOf(collision);
            Colliders.RemoveAt(index);
        }
    }


}
