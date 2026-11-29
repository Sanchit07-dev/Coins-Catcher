using UnityEngine;

public class nukeBomb : MonoBehaviour
{
    public float fallSpeed = 5f;
    bool detonated;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        if (transform.position.y < -6f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryDetonate(other);
    }

    // Stay and collision callbacks cover overlap-at-spawn and collider setup variations.
    void OnTriggerStay2D(Collider2D other)
    {
        TryDetonate(other);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryDetonate(collision.collider);
    }

    void TryDetonate(Collider2D other)
    {
        if (detonated) return;

        // The catcher may be on the collider itself or one of its parents.
        if (other.GetComponentInParent<catcher>() == null) return;

        GameManager manager = GameManager.Instance;
        if (manager == null) manager = FindObjectOfType<GameManager>();
        if (manager == null || manager.isGameOver) return;

        detonated = true;
        manager.NukeHit();
        Destroy(gameObject);
    }
}
