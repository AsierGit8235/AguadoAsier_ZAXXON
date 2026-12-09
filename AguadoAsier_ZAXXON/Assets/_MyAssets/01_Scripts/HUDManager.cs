using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    private const string HighScoreKey = "HighScore";

    [SerializeField] Slider shieldSlider;
    [SerializeField] Image[] lifeImages;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text highScoreText;

    [SerializeField] GameObject GOMenu;
    [SerializeField] Button GO_retry;

    private int currentScore;
    private int highScore;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        UpdateScoreUI(0);

        if (GOMenu != null)
            GOMenu.SetActive(false);
    }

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

    public void UpdateLives(int currentLives)
    {
        if (lifeImages == null) return;

        for (int i = 0; i < lifeImages.Length; i++)
        {
            if (lifeImages[i] != null)
                lifeImages[i].gameObject.SetActive(i < currentLives);
        }
    }

    public void AddScore(int points)
    {
        currentScore += points;
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }
        UpdateScoreUI(currentScore);
    }

    private void UpdateScoreUI(int score)
    {
        if (scoreText != null)
            scoreText.text = $"Puntos: {score}";

        if (highScoreText != null)
            highScoreText.text = $"Récord: {highScore}";
    }

    // Update is called once per frame
    public void ShowGO()
    {
        GOMenu.SetActive(true);
        GO_retry.Select();
    }

}
