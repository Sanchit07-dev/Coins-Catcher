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
        if (IsCatcher(other)) HitCatcher();
    }

    // Stay and collision callbacks cover overlap-at-spawn and collider setup variations.
    void OnTriggerStay2D(Collider2D other)
    {
        if (IsCatcher(other)) HitCatcher();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsCatcher(collision.collider)) HitCatcher();
    }

    bool IsCatcher(Collider2D other)
    {
        if (other.GetComponentInParent<catcher>() != null) return true;

        // The active scene's catcher component may still carry its old class name.
        // The Player tag provides a stable fallback for that serialized object.
        return other.CompareTag("Player") || other.transform.root.CompareTag("Player");
    }

    public void HitCatcher()
    {
        if (detonated) return;

        GameManager manager = GameManager.Instance;
        if (manager == null) manager = FindAnyObjectByType<GameManager>();
        if (manager == null || manager.isGameOver) return;

        detonated = true;
        manager.NukeHit();
        Destroy(gameObject);
    }
}
