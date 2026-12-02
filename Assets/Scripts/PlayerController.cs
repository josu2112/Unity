using UnityEngine;
using UnityEngine.InputSystem;

// Movimiento top-down (WASD o flechas) con animaciones en 4 direcciones, pasos y ataque con Espacio.
// Nombres de estados que debe tener el Animator:
//   Arriba:    Idle, Walk
//   Derecha:   Idle_Right, Walk_Right
//   Izquierda: Idle_Left,  Walk_Left
//   Abajo:     Idle_Down,  Walk_Down
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float speed = 3f;
    public float attackRange = 0.9f;
    public int attackDamage = 1;
    public float attackCooldown = 0.4f;
    public float stepInterval = 0.32f;   // segundos entre pasos a velocidad 3

    enum Dir { Up, Right, Left, Down }

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    Vector2 move;
    Dir facing = Dir.Down;
    float nextAttack;
    float stepTimer;
    string currentState = "";

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        if (sr != null) sr.flipX = false;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f)
                - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
        float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f)
                - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
        move = new Vector2(x, y).normalized;

        bool moving = move.sqrMagnitude > 0.01f;
        if (moving)
        {
            // En diagonal gana el eje horizontal.
            if (Mathf.Abs(move.x) >= Mathf.Abs(move.y))
                facing = move.x > 0f ? Dir.Right : Dir.Left;
            else
                facing = move.y > 0f ? Dir.Up : Dir.Down;

            // Sonido de pasos
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                SfxPlayer.Play(Snd.Step, 0.7f);
                stepTimer = stepInterval * (3f / Mathf.Max(0.1f, speed));
            }
        }
        else
        {
            stepTimer = 0f;
        }

        Play(StateName(moving));

        if (kb.spaceKey.wasPressedThisFrame && Time.time >= nextAttack)
        {
            nextAttack = Time.time + attackCooldown;
            Attack();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = move * speed;
    }

    string StateName(bool moving)
    {
        string baseName = moving ? "Walk" : "Idle";
        switch (facing)
        {
            case Dir.Right: return baseName + "_Right";
            case Dir.Left:  return baseName + "_Left";
            case Dir.Down:  return baseName + "_Down";
            default:        return baseName;   // arriba: "Idle" y "Walk"
        }
    }

    void Play(string state)
    {
        if (anim == null || state == currentState) return;
        currentState = state;
        anim.Play(state);
    }

    void Attack()
    {
        SfxPlayer.Play(Snd.Attack);
        foreach (var hit in Physics2D.OverlapCircleAll(transform.position, attackRange))
        {
            var enemy = hit.GetComponent<Enemy>();
            if (enemy != null) enemy.TakeDamage(attackDamage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
