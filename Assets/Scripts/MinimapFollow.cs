using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    [Header("Mục tiêu cần bám theo")]
    [SerializeField] private Transform playerTarget; // Kéo PlayerG vào đây

    void LateUpdate()
    {
        if (playerTarget == null) return;

        // Cập nhật tọa độ X, Y theo PlayerG, giữ nguyên Z của Camera (thường là -10)
        transform.position = new Vector3(
            playerTarget.position.x,
            playerTarget.position.y,
            transform.position.z
        );
    }
}