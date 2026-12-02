using UnityEngine;

// Pon este script en la Main Camera y arrastra al Player en "Target".
// La cámara sigue al jugador sin salirse del mapa (mapHalfSize = mitad del tamaño del mapa en unidades).
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smooth = 6f;
    public Vector2 mapHalfSize = new Vector2(30f, 18f);   // mapa de 60 x 36 unidades

    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        float halfH = cam != null ? cam.orthographicSize : 5f;
        float halfW = cam != null ? halfH * cam.aspect : 8.9f;

        float maxX = Mathf.Max(0f, mapHalfSize.x - halfW);
        float maxY = Mathf.Max(0f, mapHalfSize.y - halfH);

        float gx = Mathf.Clamp(target.position.x, -maxX, maxX);
        float gy = Mathf.Clamp(target.position.y, -maxY, maxY);

        Vector3 goal = new Vector3(gx, gy, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, goal, smooth * Time.deltaTime);
    }
}
