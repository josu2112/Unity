using UnityEngine;

// Vida, inventario (papel, botellas, latas y cartón), monedas, objetivo y HUD con iconos.
public class PlayerStats : MonoBehaviour
{
    public int maxHealth = 5;
    public int health;
    public int papers;
    public int bottles;
    public int cans;
    public int cartons;
    public int coins;
    public int totalEarned;     // monedas ganadas reciclando (no baja al comprar)
    public int goalCoins = 30;  // objetivo para ganar

    [Header("Iconos del HUD (arrastra los PNG; si quedan vacíos se muestra texto)")]
    public Texture2D heartFull;
    public Texture2D heartEmpty;
    public Texture2D coinIcon;
    public Texture2D paperIcon;
    public Texture2D bottleIcon;
    public Texture2D canIcon;
    public Texture2D cartonIcon;

    string message = "";
    float messageUntil;
    float lastHurt = -10f;
    float hurtFlashUntil;
    float coinPopUntil;
    int lastCoins;
    Vector3 startPos;

    void Awake()
    {
        health = maxHealth;
        startPos = transform.position;
    }

    void Update()
    {
        if (coins > lastCoins) coinPopUntil = Time.time + 0.5f;
        lastCoins = coins;
    }

    public void AddItem(string type)
    {
        string nombre = type;
        switch (type)
        {
            case "paper":  papers++;  nombre = "papel";   break;
            case "bottle": bottles++; nombre = "botella"; break;
            case "can":    cans++;    nombre = "lata";    break;
            case "carton": cartons++; nombre = "cartón";  break;
        }
        Say("Recogiste: " + nombre);
    }

    public void AddMaxHealth(int amount)
    {
        maxHealth += amount;
        health = maxHealth;
    }

    public void TakeDamage(int dmg)
    {
        if (health <= 0 || Time.time - lastHurt < 1f) return;
        lastHurt = Time.time;
        health -= dmg;
        hurtFlashUntil = Time.time + 0.2f;
        SfxPlayer.Play(Snd.Hurt);
        if (health <= 0)
        {
            health = 0;
            if (MainMenu.Instance != null)
            {
                MainMenu.ShowGameOver();
            }
            else
            {
                health = maxHealth;
                transform.position = startPos;
                Say("Te quedaste sin vida, vuelves al inicio");
            }
        }
    }

    public void Say(string text)
    {
        message = text;
        messageUntil = Time.time + 4f;
    }

    // Texto con sombra negra para que se lea sobre cualquier fondo
    static void Shadow(Rect r, string text, GUIStyle style)
    {
        Color original = style.normal.textColor;
        style.normal.textColor = Color.black;
        GUI.Label(new Rect(r.x + 2f, r.y + 2f, r.width, r.height), text, style);
        style.normal.textColor = original;
        GUI.Label(r, text, style);
    }

    // Dibuja un icono con su cantidad y devuelve la x donde termina
    float DrawItem(float x, float y, Texture2D tex, int count, string label, GUIStyle style, float icon, float pad, float k)
    {
        string text;
        float w;
        if (tex != null)
        {
            GUI.DrawTexture(new Rect(x, y, icon, icon), tex, ScaleMode.ScaleToFit);
            x += icon + pad * 0.5f;
            text = "x" + count;
            w = 56f * k;
        }
        else
        {
            text = label + ": " + count;
            w = 150f * k;
        }
        Shadow(new Rect(x, y, w, icon), text, style);
        return x + w + pad;
    }

    void OnGUI()
    {
        if (MainMenu.IsOpen) return;

        float k = Mathf.Max(0.6f, Screen.height / 720f);
        float icon = 34f * k;
        float pad = 8f * k;
        float x0 = 16f * k;
        float y = 12f * k;

        var style = new GUIStyle(GUI.skin.label) { fontSize = (int)(24f * k), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        style.normal.textColor = Color.white;

        // Parpadeo rojo al recibir daño
        if (Time.time < hurtFlashUntil)
        {
            GUI.color = new Color(1f, 0f, 0f, 0.3f * Mathf.Clamp01((hurtFlashUntil - Time.time) / 0.2f));
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        // Fila 1: corazones (llenos y vacíos)
        if (heartFull != null && heartEmpty != null)
        {
            for (int i = 0; i < maxHealth; i++)
            {
                Texture2D tex = i < health ? heartFull : heartEmpty;
                GUI.DrawTexture(new Rect(x0 + i * (icon + pad * 0.4f), y, icon, icon), tex, ScaleMode.ScaleToFit);
            }
        }
        else
        {
            Shadow(new Rect(x0, y, 300f * k, icon), "Vida: " + health + "/" + maxHealth, style);
        }
        y += icon + pad;

        // Fila 2: moneda y cantidad (se agrandan y se ponen amarillas cuando suben)
        float t = Mathf.Clamp01((coinPopUntil - Time.time) / 0.5f);
        var coinStyle = new GUIStyle(style) { fontSize = (int)(26f * k * (1f + 0.4f * t)) };
        coinStyle.normal.textColor = Color.Lerp(Color.white, new Color(1f, 0.85f, 0.2f), t);
        if (coinIcon != null)
        {
            float cs = icon * (1f + 0.35f * t);
            GUI.DrawTexture(new Rect(x0 + (icon - cs) / 2f, y + (icon - cs) / 2f, cs, cs), coinIcon, ScaleMode.ScaleToFit);
            Shadow(new Rect(x0 + icon + pad, y, 300f * k, icon), "x " + coins, coinStyle);
        }
        else
        {
            Shadow(new Rect(x0, y, 300f * k, icon), "Monedas: " + coins, coinStyle);
        }
        y += icon + pad;

        // Fila 3: objetos que lleva el jugador
        float x = x0;
        x = DrawItem(x, y, paperIcon, papers, "Papel", style, icon, pad, k);
        x = DrawItem(x, y, bottleIcon, bottles, "Botellas", style, icon, pad, k);
        x = DrawItem(x, y, canIcon, cans, "Latas", style, icon, pad, k);
        DrawItem(x, y, cartonIcon, cartons, "Cartón", style, icon, pad, k);
        y += icon + pad;

        // Fila 4: objetivo con barra de progreso
        Shadow(new Rect(x0, y, 130f * k, icon), "Objetivo", style);
        float barW = 240f * k, barH = 18f * k;
        Rect bar = new Rect(x0 + 130f * k, y + (icon - barH) / 2f, barW, barH);
        float frac = goalCoins > 0 ? Mathf.Clamp01((float)totalEarned / goalCoins) : 0f;
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(new Rect(bar.x - 2f, bar.y - 2f, bar.width + 4f, bar.height + 4f), Texture2D.whiteTexture);
        GUI.color = new Color(0.55f, 0.85f, 0.30f, 1f);
        GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * frac, bar.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        Shadow(new Rect(bar.xMax + pad, y, 140f * k, icon), Mathf.Min(totalEarned, goalCoins) + "/" + goalCoins, style);
        y += icon + pad;

        // Mensajes (datos educativos, avisos de la máquina)
        if (Time.time < messageUntil)
        {
            var msgStyle = new GUIStyle(style) { wordWrap = true, fontSize = (int)(22f * k), alignment = TextAnchor.UpperLeft };
            msgStyle.normal.textColor = Color.white;
            Shadow(new Rect(x0, y, Screen.width - 2f * x0, 90f * k), message, msgStyle);
        }
    }
}
