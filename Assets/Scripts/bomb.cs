using UnityEngine;

public class bomb : MonoBehaviour
{
    public float fallSpeed = 7f;
    public int scorePenalty = 0;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);

        if (transform.position.y < -6f)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        if (other.GetComponent<catcher>() != null)
        {
            if (GameManager.Instance != null)
            {
                if (scorePenalty > 0)
                    GameManager.Instance.AddScore(-scorePenalty);
                GameManager.Instance.LoseLife(1);
            }
            Destroy(gameObject);
        }
    }
}