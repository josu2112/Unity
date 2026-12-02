using System.Collections;
using UnityEngine;

// Enemigo que persigue al jugador, recibe daño y suelta un objeto al morir.
// Sirve para el slime y para el murciélago: solo cambian los valores en el Inspector.
[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    public int health = 3;
    public float speed = 1.5f;
    public float detectRange = 5f;
    public int contactDamage = 1;
    public GameObject[] drops;   // prefabs de papel, botella, lata, cartón...

    Rigidbody2D rb;
    Transform player;
    SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void Start()
    {
        var p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;
        Vector2 dir = player.position - transform.position;
        if (dir.magnitude < detectRange)
        {
            rb.linearVelocity = dir.normalized * speed;
            if (sr != null && Mathf.Abs(dir.x) > 0.05f) sr.flipX = dir.x < 0f;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void TakeDamage(int dmg)
    {
        health -= dmg;
        StartCoroutine(Flash());
        if (health <= 0)
        {
            SfxPlayer.Play(Snd.EnemyDie);
            Die();
        }
        else
        {
            SfxPlayer.Play(Snd.Hit);
        }
    }

    void Die()
    {
        if (drops != null && drops.Length > 0)
        {
            var drop = drops[Random.Range(0, drops.Length)];
            if (drop != null) Instantiate(drop, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    IEnumerator Flash()
    {
        if (sr == null) yield break;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
    }

    void OnCollisionStay2D(Collision2D c)
    {
        var stats = c.collider.GetComponent<PlayerStats>();
        if (stats != null) stats.TakeDamage(contactDamage);
    }
}
