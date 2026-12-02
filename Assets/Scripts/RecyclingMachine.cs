using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Máquina de reciclaje:
//   E = reciclar todo a monedas (con un dato educativo)
//   B = comprar botas (más velocidad)
//   V = comprar un corazón extra (más vida)
// Necesita un Collider2D con "Is Trigger" activado.
public class RecyclingMachine : MonoBehaviour
{
    [Header("Valor de cada objeto")]
    public int paperValue = 1;
    public int cartonValue = 2;
    public int bottleValue = 2;
    public int canValue = 3;

    [Header("Mejoras")]
    public int bootsCost = 5;
    public float speedBonus = 0.5f;
    public int maxBoots = 3;
    public int heartCost = 8;
    public int maxHearts = 3;

    PlayerStats stats;
    PlayerController controller;
    int bootsBought;
    int heartsBought;

    const string TipPaper = "el papel debe reciclarse limpio y seco, separado de los residuos orgánicos.";
    const string TipBottle = "el vidrio se puede reciclar muchas veces sin perder calidad.";
    const string TipCan = "las latas de aluminio se pueden reciclar una y otra vez sin perder calidad.";
    const string TipCarton = "el cartón limpio y seco se recicla mejor; si está grasoso, ya no sirve.";
    const string TipGeneral = "reciclar ahorra energía y materias primas y reduce la basura.";

    void OnTriggerEnter2D(Collider2D other)
    {
        var s = other.GetComponent<PlayerStats>();
        if (s == null) return;
        stats = s;
        controller = other.GetComponent<PlayerController>();
        stats.Say("Máquina: E = reciclar, B = botas (" + bootsCost + " monedas), V = corazón extra (" + heartCost + " monedas)");
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (stats != null && other.GetComponent<PlayerStats>() == stats)
        {
            stats = null;
            controller = null;
        }
    }

    void Update()
    {
        if (stats == null || Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame) Recycle();
        if (Keyboard.current.bKey.wasPressedThisFrame) BuyBoots();
        if (Keyboard.current.vKey.wasPressedThisFrame) BuyHeart();
    }

    void Recycle()
    {
        int gain = stats.papers * paperValue + stats.cartons * cartonValue
                 + stats.bottles * bottleValue + stats.cans * canValue;
        if (gain == 0)
        {
            stats.Say("No tienes nada para reciclar");
            SfxPlayer.Play(Snd.Click);
            return;
        }

        var tips = new List<string>();
        if (stats.papers > 0) tips.Add(TipPaper);
        if (stats.bottles > 0) tips.Add(TipBottle);
        if (stats.cans > 0) tips.Add(TipCan);
        if (stats.cartons > 0) tips.Add(TipCarton);
        if (tips.Count == 0) tips.Add(TipGeneral);

        stats.coins += gain;
        stats.totalEarned += gain;
        stats.papers = 0;
        stats.bottles = 0;
        stats.cans = 0;
        stats.cartons = 0;

        SfxPlayer.Play(Snd.Recycle);
        stats.Say("Reciclaste: +" + gain + " monedas. Dato: " + tips[Random.Range(0, tips.Count)]);

        if (stats.totalEarned >= stats.goalCoins) MainMenu.ShowVictory();
    }

    void BuyBoots()
    {
        if (bootsBought >= maxBoots)
        {
            stats.Say("Las botas ya están al máximo");
            return;
        }
        if (stats.coins < bootsCost || controller == null)
        {
            stats.Say("Te faltan monedas");
            SfxPlayer.Play(Snd.Click);
            return;
        }
        stats.coins -= bootsCost;
        controller.speed += speedBonus;
        bootsBought++;
        SfxPlayer.Play(Snd.Buy);
        stats.Say("Compraste botas: más velocidad (" + bootsBought + "/" + maxBoots + ")");
    }

    void BuyHeart()
    {
        if (heartsBought >= maxHearts)
        {
            stats.Say("Los corazones extra ya están al máximo");
            return;
        }
        if (stats.coins < heartCost)
        {
            stats.Say("Te faltan monedas");
            SfxPlayer.Play(Snd.Click);
            return;
        }
        stats.coins -= heartCost;
        stats.AddMaxHealth(1);
        heartsBought++;
        SfxPlayer.Play(Snd.Buy);
        stats.Say("Compraste un corazón extra (" + heartsBought + "/" + maxHearts + ")");
    }
}
