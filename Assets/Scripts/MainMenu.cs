using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Menú y flujo del juego: Iniciar juego (con la historia), Instrucciones, Créditos, Salir,
// pausa con Esc, pantalla de victoria y de fin del juego.
// Pon este script en un objeto vacío llamado "Menu" de la escena.
public class MainMenu : MonoBehaviour
{
    public static MainMenu Instance { get; private set; }
    public static bool IsOpen { get; private set; }
    static bool restarting;

    public string gameTitle = "Recycle or Died";
    public string subtitle = "Recicla o Muere de Hambre";

    [TextArea(3, 8)]
    public string[] storyPages = new string[]
    {
        "En el pueblo de Verdelomo la comida solo se paga con material reciclado: papel, botellas, latas y cartón.",
        "Pero una plaga de slimes y murciélagos contaminados invadió el campo y dejó basura por todas partes.",
        "Tú eres un pequeño conejo con hambre. Derrota a los enemigos, recoge lo que sueltan y llévalo a la máquina de reciclaje.",
        "Si reúnes suficientes monedas, el pueblo volverá a tener comida. ¡Recicla o muere de hambre!"
    };

    [TextArea(5, 12)]
    public string instructions =
        "Moverse: W, A, S, D o las flechas\n" +
        "Atacar: barra espaciadora\n" +
        "Reciclar en la máquina: E\n" +
        "Comprar botas: B\n" +
        "Comprar un corazón extra: V\n" +
        "Pausa: Esc\n\n" +
        "Objetivo: derrota enemigos, recoge papel, botellas, latas y cartón, y recíclalos en la máquina hasta juntar las monedas que pide el objetivo. Con las monedas puedes comprar mejoras.";

    [TextArea(3, 8)]
    public string victoryText = "¡Lo lograste! Reciclaste lo suficiente para alimentar a todo el pueblo. Reciclar salva el día.";

    [TextArea(3, 8)]
    public string gameOverText = "Te quedaste sin energía... Recuerda: el papel, las botellas, las latas y el cartón se reciclan. ¡Inténtalo de nuevo!";

    [TextArea(5, 12)]
    public string credits =
        "Desarrollado por:\nFelix Andres Vanegas Cala\n\n" +
        "Docente: Ing. Luz Karime Castellanos Joya\nUnidades Tecnológicas de Santander\n\n" +
        "Arte: Little Dreamyland - Free Pack, por Starmixu y Utaskuas\n" +
        "Hecho con Unity";

    enum Page { Main, Story, Instructions, Credits, Victory, GameOver }

    bool menuOpen = true;
    bool started;          // false = menú de inicio, true = menú de pausa
    Page page = Page.Main;
    int storyIndex;

    PlayerController player;
    RecyclingMachine[] machines;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        machines = FindObjectsByType<RecyclingMachine>(FindObjectsSortMode.None);
        if (restarting)
        {
            restarting = false;
            started = true;
            SetMenu(false, Page.Main);
        }
        else
        {
            SetMenu(true, Page.Main);
        }
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        IsOpen = false;
        if (Instance == this) Instance = null;
    }

    void SetMenu(bool open, Page p)
    {
        menuOpen = open;
        IsOpen = open;
        page = p;
        Time.timeScale = open ? 0f : 1f;
        if (player != null) player.enabled = !open;
        if (machines != null)
        {
            foreach (var m in machines)
                if (m != null) m.enabled = !open;
        }
    }

    public static void ShowVictory()
    {
        if (Instance == null || Instance.page == Page.Victory) return;
        SfxPlayer.Play(Snd.Win);
        Instance.SetMenu(true, Page.Victory);
    }

    public static void ShowGameOver()
    {
        if (Instance == null || Instance.page == Page.GameOver) return;
        SfxPlayer.Play(Snd.Lose);
        Instance.SetMenu(true, Page.GameOver);
    }

    void StartGame()
    {
        started = true;
        SetMenu(false, Page.Main);
    }

    void Restart()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning("Agrega la escena a File > Build Profiles > Scene List para poder reiniciar.");
            return;
        }
        restarting = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;

        if (!started)
        {
            if (page == Page.Instructions || page == Page.Credits) page = Page.Main;
            return;
        }

        if (!menuOpen) SetMenu(true, Page.Main);
        else if (page == Page.Main) SetMenu(false, Page.Main);
        else if (page == Page.Instructions || page == Page.Credits) page = Page.Main;
    }

    bool Button(float cx, float y, float w, float h, string label, GUIStyle style)
    {
        if (GUI.Button(new Rect(cx - w / 2f, y, w, h), label, style))
        {
            SfxPlayer.Play(Snd.Click);
            return true;
        }
        return false;
    }

    void OnGUI()
    {
        if (!menuOpen) return;
        GUI.depth = -100;

        float k = Mathf.Max(0.5f, Screen.height / 720f);

        GUI.color = new Color(0.05f, 0.12f, 0.07f, 0.95f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        // El título "late" suavemente (animación de interfaz)
        float pulse = 1f + 0.05f * Mathf.Sin(Time.unscaledTime * 2.2f);
        var title = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(54 * k * pulse), fontStyle = FontStyle.Bold };
        title.normal.textColor = new Color(0.69f, 0.85f, 0.40f);
        var sub = new GUIStyle(title) { fontSize = (int)(26 * k), fontStyle = FontStyle.Normal };
        sub.normal.textColor = Color.white;
        var btn = new GUIStyle(GUI.skin.button) { fontSize = (int)(28 * k), fontStyle = FontStyle.Bold };
        var body = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, fontSize = (int)(26 * k), wordWrap = true };
        body.normal.textColor = Color.white;
        var small = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(20 * k) };
        small.normal.textColor = Color.white;

        float cx = Screen.width / 2f;
        float bw = 340f * k, bh = 64f * k, gap = 20f * k;

        string heading = subtitle;
        if (page == Page.Victory) heading = "¡Victoria!";
        else if (page == Page.GameOver) heading = "Fin del juego";
        GUI.Label(new Rect(0, 50 * k, Screen.width, 80 * k), gameTitle, title);
        GUI.Label(new Rect(0, 130 * k, Screen.width, 40 * k), heading, sub);

        float y = 250f * k;

        switch (page)
        {
            case Page.Main:
                if (Button(cx, y, bw, bh, started ? "Continuar" : "Iniciar juego", btn))
                {
                    if (started) SetMenu(false, Page.Main);
                    else if (storyPages != null && storyPages.Length > 0) { storyIndex = 0; page = Page.Story; }
                    else StartGame();
                }
                y += bh + gap;
                if (Button(cx, y, bw, bh, "Instrucciones", btn)) page = Page.Instructions;
                y += bh + gap;
                if (Button(cx, y, bw, bh, "Créditos", btn)) page = Page.Credits;
                y += bh + gap;
                if (Button(cx, y, bw, bh, "Salir", btn)) Quit();
                y += bh + gap;
                GUI.Label(new Rect(cx - bw / 2f, y, bw, 28 * k), "Volumen", small);
                AudioListener.volume = GUI.HorizontalSlider(new Rect(cx - bw / 2f, y + 32 * k, bw, 20 * k), AudioListener.volume, 0f, 1f);
                break;

            case Page.Story:
                GUI.Label(new Rect(cx - 420 * k, 230 * k, 840 * k, 250 * k), storyPages[storyIndex], body);
                GUI.Label(new Rect(cx - bw / 2f, 480 * k, bw, 28 * k), (storyIndex + 1) + " / " + storyPages.Length, small);
                bool last = storyIndex >= storyPages.Length - 1;
                if (Button(cx, 520 * k, bw, bh, last ? "¡A jugar!" : "Siguiente", btn))
                {
                    if (last) StartGame();
                    else storyIndex++;
                }
                if (!last && Button(cx, 520 * k + bh + gap, bw, bh * 0.8f, "Saltar", btn)) StartGame();
                break;

            case Page.Instructions:
                GUI.Label(new Rect(cx - 420 * k, 220 * k, 840 * k, 340 * k), instructions, body);
                if (Button(cx, 590 * k, bw, bh, "Volver", btn)) page = Page.Main;
                break;

            case Page.Credits:
                GUI.Label(new Rect(cx - 420 * k, 220 * k, 840 * k, 340 * k), credits, body);
                if (Button(cx, 590 * k, bw, bh, "Volver", btn)) page = Page.Main;
                break;

            case Page.Victory:
                GUI.Label(new Rect(cx - 420 * k, 230 * k, 840 * k, 250 * k), victoryText, body);
                if (Button(cx, 440 * k, bw, bh, "Jugar de nuevo", btn)) Restart();
                if (Button(cx, 440 * k + bh + gap, bw, bh, "Salir", btn)) Quit();
                break;

            case Page.GameOver:
                GUI.Label(new Rect(cx - 420 * k, 230 * k, 840 * k, 250 * k), gameOverText, body);
                if (Button(cx, 440 * k, bw, bh, "Reintentar", btn)) Restart();
                if (Button(cx, 440 * k + bh + gap, bw, bh, "Salir", btn)) Quit();
                break;
        }
    }
}
