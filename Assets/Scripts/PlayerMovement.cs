using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public int currentSquare = 0;

    public float cellSize = 0.99f;
    public float moveDelay = 0.3f;
    public float snakeLadderSpeed = 3f;

    public bool isMoving = false;

    public Transform square1Position;
    public GameManager gameManager;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    public void MovePlayer(int steps)
    {
        if (isMoving || gameManager.gameOver)
        {
            return;
        }

        if (currentSquare + steps > 100)
        {
            Debug.Log(gameObject.name + " needs an exact roll.");
            gameManager.NextTurn();
            return;
        }

        StartCoroutine(MoveSteps(steps));
    }

    IEnumerator MoveSteps(int steps)
    {
        isMoving = true;

        for (int i = 0; i < steps; i++)
        {
            currentSquare++;
            transform.position = GetSquarePosition(currentSquare);

            yield return new WaitForSeconds(moveDelay);
        }

        int newSquare = CheckSnakeOrLadder();

        if (newSquare != currentSquare)
        {
            Debug.Log(
                gameObject.name + " moves from " +
                currentSquare + " to " + newSquare
            );

            currentSquare = newSquare;

            yield return StartCoroutine(
                MoveSnakeOrLadder(newSquare)
            );
        }

        gameManager.UpdatePlayerPositions();

        if (currentSquare == 100)
        {
            isMoving = false;
            gameManager.PlayerWon();
            yield break;
        }

        isMoving = false;
        gameManager.NextTurn();
    }

    int CheckSnakeOrLadder()
    {
        if (currentSquare == 4) return 25;
        if (currentSquare == 9) return 29;
        if (currentSquare == 13) return 46;
        if (currentSquare == 33) return 49;
        if (currentSquare == 42) return 63;
        if (currentSquare == 50) return 69;
        if (currentSquare == 62) return 81;
        if (currentSquare == 73) return 92;

        if (currentSquare == 27) return 5;
        if (currentSquare == 41) return 3;
        if (currentSquare == 43) return 18;
        if (currentSquare == 66) return 45;
        if (currentSquare == 76) return 56;
        if (currentSquare == 89) return 53;
        if (currentSquare == 99) return 58;

        return currentSquare;
    }

    Vector3 GetSquarePosition(int square)
    {
        int row = (square - 1) / 10;
        int column = (square - 1) % 10;

        if (row % 2 == 1)
        {
            column = 9 - column;
        }

        float x =
            square1Position.position.x + column * cellSize;

        float z =
            square1Position.position.z + row * cellSize;

        return new Vector3(
            x,
            square1Position.position.y,
            z
        );
    }

    IEnumerator MoveSnakeOrLadder(int targetSquare)
    {
        Vector3 targetPosition =
            GetSquarePosition(targetSquare);

        while (Vector3.Distance(
            transform.position,
            targetPosition
        ) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                snakeLadderSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPosition;
    }

    public Vector3 GetCurrentSquarePosition()
    {
        if (currentSquare == 0)
        {
            return startPosition;
        }

        return GetSquarePosition(currentSquare);
    }

    public void SetVisualPosition(Vector3 offset)
    {
        if (currentSquare == 0)
        {
            transform.position = startPosition;
            return;
        }

        transform.position =
            GetSquarePosition(currentSquare) + offset;
    }
}