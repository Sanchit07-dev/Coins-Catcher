using UnityEngine;

public class lifePickup : MonoBehaviour
{
    public float fallSpeed = 4f;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        if (transform.position.y < -6f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;
        if (other.GetComponent<catcher>() == null) return;
        if (GameManager.Instance != null) GameManager.Instance.AddLife();
        Destroy(gameObject);
    }
}
