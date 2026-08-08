using UnityEngine;

public class Goal : MonoBehaviour
{
    public bool isPlayer1Goal;
    public ScoreManager scoreManager;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Ball")
        {
            if (isPlayer1Goal)
            {
                scoreManager.Player2Score();

            }
            else
            {
                scoreManager.Player1Score();
            }

        }
    }
}
