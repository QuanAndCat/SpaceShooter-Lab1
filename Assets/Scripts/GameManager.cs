using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement; // Thư viện chuyển cảnh

public class GameManager : MonoBehaviour
{
    public int score = 0; // Biến lưu trữ điểm số
    public TextMeshProUGUI scoreText; // Kéo Text hiển thị điểm vào đây
    private bool isGameOver = false; // Đánh dấu game đã kết thúc chưa

    void Start()
    {
        Time.timeScale = 1f; // Đảm bảo thời gian chạy bình thường 
        UpdateScoreUI(); // Cập nhật chữ hiển thị điểm ngay lúc đầu
    }

    public void AddScore(int points) // Hàm cộng điểm 
    {
        if (!isGameOver) // Chỉ cộng điểm nếu chưa thua
        {
            score += points;
            UpdateScoreUI();
        }
    }

    void UpdateScoreUI() // Hàm cập nhật chữ trên màn hình
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
    }

    public void GameOver() // Hàm xử lý khi thua
    {
        if (isGameOver) return; // Nếu đã thua rồi thì không chạy lại nữa
        isGameOver = true;
        // Sau 1 giây sẽ gọi hàm RestartGame 
        Invoke("RestartGame", 1f); 
    }

    void RestartGame()
    {
        // Chuyển sang màn hình kết thúc (EndScene)
        SceneManager.LoadScene("EndScene"); 
    }
}