using UnityEngine;

// Hace aparecer enemigos nuevos cada cierto tiempo, para que el juego no se quede sin enemigos.
// Pon este script en un objeto vacío llamado "EnemySpawner" y arrastra los prefabs de los enemigos.
public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public int maxAlive = 8;
    public float interval = 6f;
    public Vector2 areaMin = new Vector2(-24f, -12f);
    public Vector2 areaMax = new Vector2(24f, 12f);
    public float minDistanceFromPlayer = 8f;

    Transform player;
    float nextSpawn;

    void Start()
    {
        var p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
        nextSpawn = Time.time + interval;
    }

    void Update()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;
        if (Time.time < nextSpawn) return;
        nextSpawn = Time.time + interval;

        if (FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length >= maxAlive) return;

        for (int i = 0; i < 20; i++)
        {
            Vector2 pos = new Vector2(Random.Range(areaMin.x, areaMax.x), Random.Range(areaMin.y, areaMax.y));
            if (player == null || Vector2.Distance(pos, player.position) >= minDistanceFromPlayer)
            {
                GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
                if (prefab != null) Instantiate(prefab, pos, Quaternion.identity);
                return;
            }
        }
    }
}
