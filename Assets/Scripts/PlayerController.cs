using UnityEngine;
using UnityEngine.InputSystem; // Thư viện Input mới của Unity

public class PlayerController : MonoBehaviour
{
    public float speed = 7f; // Tốc độ di chuyển của tàu
    public GameObject bulletPrefab; // Mẫu viên đạn để sinh ra khi bắn
    public Transform firePoint; // Vị trí nòng súng trên đầu tàu

    [Header("Audio")]
    public AudioClip shootSound; // Âm thanh khi bắn đạn

    void Update()
    {
        // Kiểm tra xem bàn phím có đang kết nối không
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        // 1. Logic Di chuyển
        float moveX = 0, moveY = 0;
        // Kiểm tra các phím A, D hoặc Mũi tên trái/phải để di chuyển ngang
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveX = -1;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveX = 1;
        // Kiểm tra các phím W, S hoặc Mũi tên lên/xuống để di chuyển dọc
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) moveY = 1;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) moveY = -1;

        // Tính toán hướng di chuyển và chuẩn hóa (normalized) để tốc độ chéo không bị nhanh hơn
        Vector3 direction = new Vector3(moveX, moveY, 0).normalized;
        // Cập nhật vị trí tàu theo thời gian thực
        transform.position += direction * speed * Time.deltaTime;

        // 2. Logic Bắn đạn
        if (keyboard.spaceKey.wasPressedThisFrame) // Nếu nhấn phím Space 
        {
            // Sinh ra viên đạn tại vị trí nòng súng
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            
            // Phát âm thanh bắn
            if (shootSound != null)
            {
                AudioSource.PlayClipAtPoint(shootSound, transform.position);
            }
        }
    }
}