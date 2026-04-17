using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float bulletSpeed = 12f; // Tốc độ bay của đạn
    
    [Header("Audio")]
    public AudioClip explosionSound; // Âm thanh khi đạn bắn trúng thiên thạch

    void Start()
    {
        // Đẩy viên đạn bay thẳng lên phía trước dựa theo hướng của nó
        GetComponent<Rigidbody2D>().linearVelocity = transform.up * bulletSpeed;
        // Đạn tự mất sau 2 giây nếu không trúng gì để tiết kiệm tài nguyên
        Destroy(gameObject, 2f); 
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Nếu đạn chạm trúng vật có Tag là "Enemy"
        if (other.CompareTag("Enemy"))
        {
            // Cộng 10 điểm thông qua GameManager
            FindObjectOfType<GameManager>().AddScore(10);
            
            // Phát âm thanh nổ thiên thạch
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);
            }

            // Xóa thiên thạch và xóa viên đạn
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}