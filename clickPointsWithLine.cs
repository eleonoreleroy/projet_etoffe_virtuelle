using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ClickPointsWithLine : MonoBehaviour
{
    public GameObject pointPrefab;
    public Camera mainCamera;
    public LineRenderer lineRenderer;
    public float spawnDistance = 10f;
    public float scrollSpeed = 5f;

    private List<Vector3> points = new List<Vector3>();

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (lineRenderer == null) Debug.LogError("LineRenderer not assigned!");
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        if (Mouse.current == null) return;
        Vector2 scroll = Mouse.current.scroll.ReadValue();
        spawnDistance += scroll.y * scrollSpeed;
        spawnDistance = Mathf.Clamp(spawnDistance, 1f, 100f);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay((Vector3)mousePos);
            Vector3 spawnPos = ray.origin + ray.direction * spawnDistance;
            AddPoint(spawnPos);
        }

#else
        spawnDistance += Input.mouseScrollDelta.y * scrollSpeed;
        spawnDistance = Mathf.Clamp(spawnDistance, 1f, 100f);

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            Vector3 spawnPos = ray.origin + ray.direction * spawnDistance;
            AddPoint(spawnPos);
        }
#endif
    }

    void AddPoint(Vector3 position)
    {
        // 1️⃣ Instancie la sphère
        Instantiate(pointPrefab, position, Quaternion.identity);

        // 2️⃣ Ajoute à la liste des points
        points.Add(position);

        // 3️⃣ Met à jour la ligne
        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPositions(points.ToArray());
    }
}

