using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] prefabsToSpawn; // Danh sách các mẫu (Prefab) muốn sinh ra 
    public float spawnRate = 1.2f; 
    public float xRange = 8f; // Độ rộng của vùng sinh ra theo chiều ngang

    void Start()
    {
        // Lặp đi lặp lại việc gọi hàm "SpawnObject" sau mỗi khoảng spawnRate giây
        InvokeRepeating("SpawnObject", 1f, spawnRate);
    }

    void SpawnObject()
    {
        // Nếu danh sách vật thể trống thì không làm gì cả
        if (prefabsToSpawn.Length == 0) return;

        // Chọn ngẫu nhiên một chỉ số từ mảng vật thể
        int randomIndex = Random.Range(0, prefabsToSpawn.Length);
        GameObject objectToSpawn = prefabsToSpawn[randomIndex];

        // Tính toán vị trí ngẫu nhiên trên trục X, cố định trục Y ở phía trên màn hình
        float randomX = Random.Range(-xRange, xRange);
        Vector3 spawnPos = new Vector3(randomX, 6f, 0);

        // Sinh ra vật thể tại vị trí ngẫu nhiên vừa tính
        Instantiate(objectToSpawn, spawnPos, Quaternion.identity);
    }
}