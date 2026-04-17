using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [Header("Audio")] // Tạo tiêu đề trong bảng Inspector
    public AudioClip playerDeathSound; // Biến chứa file âm thanh khi người chơi chết

    void Start()
    {
        // Lấy một tốc độ ngẫu nhiên từ 2 đến 5
        float speed = Random.Range(2f, 5f);
        // Đẩy thiên thạch rơi xuống dưới với tốc độ đã chọn
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * speed;
        // Tự hủy thiên thạch sau 7 giây để tránh làm nặng máy (khi nó bay khỏi màn hình)
        Destroy(gameObject, 7f);
    }

    void OnTriggerEnter2D(Collider2D other) // Hàm chạy khi thiên thạch chạm vào thứ gì đó
    {
        // Nếu vật chạm phải có Tag là "Player" 
        if (other.CompareTag("Player"))
        {
            // Nếu đã gán âm thanh thì phát âm thanh nổ tại vị trí tàu
            if (playerDeathSound != null)
            {
                AudioSource.PlayClipAtPoint(playerDeathSound, other.transform.position);
            }

            // Tìm script GameManager và gọi hàm GameOver để kết thúc trò chơi
            FindObjectOfType<GameManager>().GameOver();
            
            // Hủy tàu người chơi và hủy chính viên thiên thạch này
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}