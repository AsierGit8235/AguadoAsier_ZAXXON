using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public GameObject panelMuerte;
    public string escenaMenu = "Menu";
    public float esperaAntesDeVolver = 2.5f;

    public void Morir()
    {
        panelMuerte.SetActive(true);
        Time.timeScale = 0f;
        StartCoroutine(VolverAlMenu());
    }

    IEnumerator VolverAlMenu()
    {
        yield return new WaitForSecondsRealtime(esperaAntesDeVolver);
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }
}
