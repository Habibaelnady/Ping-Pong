using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public GameObject Ball;
    private float player1Score;
    private float player2Score;
    public TMP_Text player1ScoreText;
    public TMP_Text player2ScoreText;
    public TMP_Text winningPlayerScoreText;
    public Button restartGamebtn;
    public int maxScore  = 5;
    private ball ballScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballScript = Ball.GetComponent<ball>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void ResetBall()
    {
        Ball.transform.position = Vector2.zero;
        ballScript.LaunchBall();
    }
    public void Player1Score()
    {
        player1Score++;
        player1ScoreText.text = player1Score.ToString();
        CheckWinner();
        Debug.Log("player1");
        ResetBall();
    }
    public void Player2Score()
    {
        player2Score++;
        player2ScoreText.text = player2Score.ToString();
        CheckWinner();
        Debug.Log("player2");
        ResetBall();
    }
    void CheckWinner()
    {
        if(maxScore == player1Score)
        {   
            Debug.Log("Player 1 wins!");
            Ball.SetActive(false);
            winningPlayerScoreText.text = "Player 1 wins!";
            winningPlayerScoreText.gameObject.SetActive(true);
            restartGamebtn.gameObject.SetActive(true);
        }
        else if(maxScore == player2Score)
        {
            Debug.Log("Player 2 wins!");
            Ball.SetActive(false);
            winningPlayerScoreText.text = "Player 2 wins!";
            winningPlayerScoreText.gameObject.SetActive(true);
            restartGamebtn.gameObject.SetActive(true);
        }
    }
}
