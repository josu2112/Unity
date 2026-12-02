using UnityEngine;

// Objeto reciclable en el suelo. Necesita un Collider2D con "Is Trigger" activado.
public class Pickup : MonoBehaviour
{
    public string itemType = "paper";   // "paper", "bottle", "can" o "carton"

    void OnTriggerEnter2D(Collider2D other)
    {
        var stats = other.GetComponent<PlayerStats>();
        if (stats == null) return;
        stats.AddItem(itemType);
        SfxPlayer.Play(Snd.Pickup);
        Destroy(gameObject);
    }
}
