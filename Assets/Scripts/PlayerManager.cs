using UnityEngine;
using TMPro;

public class PlayerManager : MonoBehaviour
{

    public static bool gameOver, isGameStarted;
    public GameObject gameOverPanel;
    public GameObject startingText;
    public TextMeshProUGUI coinsText;
    public static int numberOfCoins;

    void Start()
    {
        numberOfCoins = 0;
        gameOver = false;
        Time.timeScale = 1;
        isGameStarted = false;
    }

    void Update()
    {
        if (gameOver)
        {
            Time.timeScale = 0;
            gameOverPanel.SetActive(true);
        }

        coinsText.text = "Coins: " + numberOfCoins;

        if (SwipeManager.tap && !isGameStarted )
        {
            SoundManager.Instance.PlaySound("MainTheme");
        }
        if(SwipeManager.tap)
        {
            isGameStarted = true;
            Destroy(startingText);
        }
    }
}
