using System.Diagnostics.Contracts;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class healthandpointsmanager : MonoBehaviour
{
    public GameObject deathScreen;

    public TMP_Text taunts;

    public TMP_Text pointsDisplay;
    public trashcan trashcan;

    public wave trashSuckedBackIn;
    private int lastTrashCount = 0;

    public UnityEngine.UI.Image healthBarImage;
    public int healthPoints = 12;
    public int maxHealth = 12;

    void Start()
    {
        Time.timeScale = 1;
    }

    void Update()
    {
        pointsDisplay.text = "" + trashcan.trashDestroyed;

        if (trashSuckedBackIn.trashDestroyedCount > lastTrashCount)
        {
            healthPoints -= (trashSuckedBackIn.trashDestroyedCount - lastTrashCount);
            lastTrashCount = trashSuckedBackIn.trashDestroyedCount;
        }

        healthBarImage.fillAmount = (float)healthPoints / (float)maxHealth;

        if (healthPoints == 0)
        {
            Time.timeScale = 0;
            deathScreen.SetActive(true);
        }

        if (trashcan.trashDestroyed <= 10)
        {
            taunts.text = "you stink like a fish, like a... a.. Surströmming!";
        }

        else if (trashcan.trashDestroyed <= 20)
        {
            taunts.text = "you're battered as well as when a kid batters a fish";
        }

        else if (trashcan.trashDestroyed <= 30)
        {
            taunts.text = "sashimi grade sashimi thats sashimi";
        }

        else
        {
            taunts.text = "fintastic four finned fish";
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
