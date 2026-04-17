using UnityEngine;

public class Giude : MonoBehaviour
{
    [SerializeField] private GameObject GuidePanel; 

    void Start()
    {
        // Khi mới vào Menu, ẩn bảng hướng dẫn đi
        GuidePanel.SetActive(false);
    }

    public void Open() // Hàm gắn vào nút "Guide"
    {
        GuidePanel.SetActive(true); // Hiện bảng lên
    }

    public void Close() // Hàm gắn vào nút "Close" bên trong bảng
    {
        GuidePanel.SetActive(false); // Ẩn bảng đi
    }
}