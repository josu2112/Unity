using UnityEngine;
using UnityEngine.Audio;

public enum Snd { Step, Attack, Hit, EnemyDie, Pickup, Recycle, Buy, Click, Hurt, Win, Lose }

// Reproductor de efectos de sonido. Pon este script en un objeto vacío llamado "SfxPlayer"
// y arrastra los clips de la carpeta Audio a cada campo. Los demás scripts lo usan con
// SfxPlayer.Play(Snd.Attack), etc. Si falta un clip, simplemente no suena.
public class SfxPlayer : MonoBehaviour
{
    public static SfxPlayer Instance { get; private set; }

    [Header("Mezclador (opcional)")]
    public AudioMixerGroup outputGroup;

    [Range(0f, 1f)] public float volume = 0.8f;

    [Header("Clips")]
    public AudioClip step;
    public AudioClip attack;
    public AudioClip hit;
    public AudioClip enemyDie;
    public AudioClip pickup;
    public AudioClip recycle;
    public AudioClip buy;
    public AudioClip click;
    public AudioClip hurt;
    public AudioClip win;
    public AudioClip lose;

    AudioSource src;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.outputAudioMixerGroup = outputGroup;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static void Play(Snd s, float volumeScale = 1f)
    {
        if (Instance == null || Instance.src == null) return;
        AudioClip clip = Instance.GetClip(s);
        if (clip != null) Instance.src.PlayOneShot(clip, Instance.volume * volumeScale);
    }

    AudioClip GetClip(Snd s)
    {
        switch (s)
        {
            case Snd.Step: return step;
            case Snd.Attack: return attack;
            case Snd.Hit: return hit;
            case Snd.EnemyDie: return enemyDie;
            case Snd.Pickup: return pickup;
            case Snd.Recycle: return recycle;
            case Snd.Buy: return buy;
            case Snd.Click: return click;
            case Snd.Hurt: return hurt;
            case Snd.Win: return win;
            case Snd.Lose: return lose;
        }
        return null;
    }
}
