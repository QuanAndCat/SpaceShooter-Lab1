using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuManager : MonoBehaviour
{
    public void PlayGame() // Gắn vào nút START
    {
        // Chuyển đến màn chơi chính
        SceneManager.LoadScene("MainGame"); 
    }

    public void QuitGame() // Gắn vào nút QUIT
    {
        Debug.Log("Đã thoát game!");
        Application.Quit(); 
    }
}