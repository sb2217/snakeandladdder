using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public PlayerMovement[] players;

    public int currentPlayer = 0;
    public int numberOfPlayers = 2;

    public TMP_Text turnText;
    public TMP_Text winText;

    public GameObject restartButton;
    public GameObject rollButton;

    public bool gameOver = false;
    public float playerOffset = 0.18f;

    void Start()
    {
        numberOfPlayers = 2;
        currentPlayer = 0;
        gameOver = false;

        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] != null)
            {
                players[i].gameObject.SetActive(i < numberOfPlayers);
            }
        }

        winText.text = "";
        restartButton.SetActive(false);
        rollButton.SetActive(true);

        UpdateTurnText();
        UpdatePlayerPositions();
    }

    public PlayerMovement GetCurrentPlayer()
    {
        return players[currentPlayer];
    }

    public void NextTurn()
    {
        if (gameOver)
        {
            return;
        }

        UpdatePlayerPositions();

        currentPlayer++;

        if (currentPlayer >= numberOfPlayers)
        {
            currentPlayer = 0;
        }

        UpdateTurnText();
    }

    void UpdateTurnText()
    {
        turnText.text =
            "Player " + (currentPlayer + 1) + "'s Turn";
    }

    public void UpdatePlayerPositions()
    {
        for (int i = 0; i < numberOfPlayers; i++)
        {
            if (players[i] == null)
            {
                continue;
            }

            Vector3 offset = Vector3.zero;

            bool sameSquare =
                players[0].currentSquare > 0 &&
                players[0].currentSquare ==
                players[1].currentSquare;

            if (sameSquare)
            {
                if (i == 0)
                {
                    offset =
                        new Vector3(-playerOffset, 0, 0);
                }
                else
                {
                    offset =
                        new Vector3(playerOffset, 0, 0);
                }
            }

            players[i].SetVisualPosition(offset);
        }
    }

    public void PlayerWon()
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;

        UpdatePlayerPositions();

        winText.text =
            "PLAYER " + (currentPlayer + 1) + " WINS!";

        turnText.text = "";

        rollButton.SetActive(false);
        restartButton.SetActive(true);

        Debug.Log(
            "Player " + (currentPlayer + 1) + " Wins!"
        );
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Game");
    }
}