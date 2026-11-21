using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    public NaveSalud Player;
    public TMP_Text vidasTexto;
    public TMP_Text escudoTexto;

    void Update()
    {
        if (Player == null) return;

        vidasTexto.text = "Vidas: " + Player.vidas;

        int porcentaje = Mathf.RoundToInt(Player.escudo / Player.escudoMax * 100f);
        escudoTexto.text = "Escudo: " + porcentaje + "%";
    }
}
