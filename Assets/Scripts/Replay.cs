using UnityEngine;
using UnityEngine.SceneManagement; 

public class Replay : MonoBehaviour
{
    // Hàm gắn vào nút "Replay" ở màn EndScene
    public void ReplayGame() 
    {
        // Tải lại màn chơi chính để bắt đầu lại từ đầu
        SceneManager.LoadScene("MainGame");
    }
}