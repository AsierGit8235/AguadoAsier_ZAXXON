using UnityEngine;
using UnityEngine.InputSystem;

public class NaveSalud : MonoBehaviour
{
    [Header("Vidas")]
    public int vidasMax = 3;
    public int vidas;

    [Header("Escudo")]
    public float escudoMax = 100f;
    public float escudo;
    public float danoEscudo = 35f;

    [Header("Invulnerabilidad tras golpe")]
    public float tiempoInvulnerable = 1.5f;
    float finInvulnerable;

    bool muerto;
    public GameManager gameManager;

    void Start()
    {
        vidas = vidasMax;
        escudo = escudoMax;
    }

    void Update()
    {
        // Solo para pruebas: pulsa H para simular un golpe
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
            RecibirGolpe();
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Toco: " + other.name + " | tag: " + other.tag);
        if (!other.CompareTag("Enemy1")) return;

        Destroy(other.gameObject);
        RecibirGolpe();

        Debug.Log("Toco: " + other.name + " | tag: " + other.tag);
        if (!other.CompareTag("Enemy2")) return;

        Destroy(other.gameObject);
        RecibirGolpe();
    }

    public void RecibirGolpe()
    {
        if (muerto) return;
        if (Time.time < finInvulnerable) return;

        finInvulnerable = Time.time + tiempoInvulnerable;

        if (escudo > 0f)
        {
            escudo = Mathf.Max(0f, escudo - danoEscudo);
            Debug.Log("Escudo: " + escudo);
            return;
        }

        vidas--;
        Debug.Log("Vidas: " + vidas);

        if (vidas <= 0)
        {
            muerto = true;
            Debug.Log("HAS MUERTO");
            gameManager.Morir();
        }
    }
}
