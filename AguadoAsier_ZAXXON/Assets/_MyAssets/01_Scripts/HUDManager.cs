using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [SerializeField] Slider shieldSlider;
    [SerializeField] Image[] lifeImages;
    [SerializeField] TMP_Text scoreText;

    [SerializeField] GameObject GOMenu;
    [SerializeField] Button GO_retry;

    public void UpdateSlider(float shield)
    {
        if (shieldSlider != null)
        {
            shieldSlider.value = shield;
        }
        else
        {
            Debug.LogError("PON EL SLIDER CARAJO!");
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GOMenu.SetActive(false);
    }

    // Update is called once per frame
   public void ShowGO()
    {
        GOMenu.SetActive(true);
        GO_retry.Select();
    }

}
