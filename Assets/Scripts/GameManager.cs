using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int totalLabels = 9;
    private int correctPlaced = 0;

    public Image progressBar;

    float startValue = 0.165f;
    float firstIncrease = 0.07f;
    float laterIncrease = 0.08f;

    public GameObject restartButton;
    public GameObject FadeScreenInstruction;
    public GameObject beeFinal;

    public AudioSource audioSource;
    public AudioClip correctSound;

    void Start()
    {
        progressBar.fillAmount = startValue;
        StartCoroutine(ShowInstruction());
    }

    public void CorrectDrop()
    {
        correctPlaced++;

        // 🔊 Play sound
        if (audioSource != null && correctSound != null)
        {
            audioSource.PlayOneShot(correctSound);
        }

        if (correctPlaced <= 3)
        {
            progressBar.fillAmount += firstIncrease;
        }
        else
        {
            progressBar.fillAmount += laterIncrease;
        }

        progressBar.fillAmount = Mathf.Clamp01(progressBar.fillAmount);

        if (correctPlaced >= totalLabels)
        {
            restartButton.SetActive(true);
        }

        if (correctPlaced == 9)
        {
            beeFinal.SetActive(true);
        }
    }

    IEnumerator ShowInstruction()
    {
        yield return new WaitForSeconds(3f);
        FadeScreenInstruction.SetActive(false);
    }
}