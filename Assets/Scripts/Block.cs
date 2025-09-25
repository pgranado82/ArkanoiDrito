using UnityEngine;

public class Block : MonoBehaviour
{
    public AudioClip breakSound;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            if (breakSound != null)
            {
                GameManager.Instance.PlaySFX(breakSound);
            }


            Destroy(gameObject);
            GameManager.Instance.BlockDestroyed();
        }
    }
}
