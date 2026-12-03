using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    public static int selectedPlayers = 2;

    public AudioSource audioSource;
    public AudioClip buttonClickSound;

    public void Select2Players()
    {
        selectedPlayers = 2;
        StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {
        if (audioSource != null && buttonClickSound != null)
        {
            audioSource.PlayOneShot(buttonClickSound);
            yield return new WaitForSeconds(0.2f);
        }

        SceneManager.LoadScene("Game");
    }
}