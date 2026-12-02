using UnityEngine;

// Pon este script en el Player. Limita su movimiento a la zona jugable del mapa
// (el bosque del borde queda como decoración, el conejo no lo atraviesa).
public class MapBounds : MonoBehaviour
{
    public Vector2 min = new Vector2(-25f, -12.5f);
    public Vector2 max = new Vector2(25f, 13f);

    void LateUpdate()
    {
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, min.x, max.x);
        p.y = Mathf.Clamp(p.y, min.y, max.y);
        transform.position = p;
    }
}
