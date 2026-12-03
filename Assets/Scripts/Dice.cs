using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Dice : MonoBehaviour
{
    public Image diceImage;
    public Sprite[] diceSprites;
    public GameManager gameManager;

    public float rollAnimationTime = 0.7f;
    public float shuffleSpeed = 0.08f;

    public AudioSource audioSource;
    public AudioClip diceRollSound;

    private bool turnRunning = false;

    void Start()
    {
        if (diceImage != null && diceSprites.Length >= 6)
        {
            int startingFace = Random.Range(0, 6);
            diceImage.sprite = diceSprites[startingFace];
        }
    }

    public void RollDice()
    {
        if (gameManager == null || gameManager.gameOver || turnRunning)
        {
            return;
        }

        if (diceImage == null || diceSprites.Length < 6)
        {
            Debug.LogError("Assign Dice Image and all 6 Dice Sprites.");
            return;
        }

        StartCoroutine(PlayTurn());
    }

    IEnumerator PlayTurn()
    {
        turnRunning = true;

        if (audioSource != null && diceRollSound != null)
        {
            audioSource.PlayOneShot(diceRollSound);
        }

        float timer = 0f;

        while (timer < rollAnimationTime)
        {
            int randomFace = Random.Range(0, 6);
            diceImage.sprite = diceSprites[randomFace];

            yield return new WaitForSeconds(shuffleSpeed);
            timer += shuffleSpeed;
        }

        int diceNumber = Random.Range(1, 7);
        diceImage.sprite = diceSprites[diceNumber - 1];

        Debug.Log(
            "Player " + (gameManager.currentPlayer + 1) +
            " rolled: " + diceNumber
        );

        PlayerMovement player = gameManager.GetCurrentPlayer();
        player.MovePlayer(diceNumber);

        yield return null;

        while (player.isMoving)
        {
            yield return null;
        }

        turnRunning = false;
    }
}