using UnityEngine;
using UnityEngine.UI;

public class MapToggleController : MonoBehaviour
{
    [Header("Tham chiếu bản đồ & Camera")]
    [SerializeField] private GameObject miniMapContainer; // Object nhóm Minimap nhỏ (hoặc MinimapMask)
    [SerializeField] private GameObject bigMapPanel;      // Panel bản đồ mở rộng
    [SerializeField] private Camera minimapCamera;        // MinimapCamera đang render MinimapRT
    [SerializeField] private Button mapButton;            // Nút bấm trên HUD (nếu có)

    [Header("Thu phóng Camera theo chế độ")]
    [SerializeField] private float miniMapOrthoSize = 14f;
    [SerializeField] private float bigMapOrthoSize = 36f;

    [Header("Phím tắt")]
    [SerializeField] private KeyCode toggleKey = KeyCode.F;

    private bool isExpanded = false;

    void Start()
    {
        if (mapButton != null)
        {
            mapButton.onClick.AddListener(ToggleMap);
        }

        SetMapState(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleMap();
        }
    }

    public void ToggleMap()
    {
        SetMapState(!isExpanded);
    }

    public void SetMapState(bool expanded)
    {
        isExpanded = expanded;

        if (bigMapPanel != null)
        {
            bigMapPanel.SetActive(isExpanded);
        }

        // Nếu muốn ẩn khung tròn nhỏ khi đang mở map to thì bật dòng dưới;
        // nếu muốn giữ khung nhỏ ở góc thì có thể bỏ qua hoặc đổi tùy ý
        if (miniMapContainer != null)
        {
            miniMapContainer.SetActive(!isExpanded);
        }

        if (minimapCamera != null)
        {
            minimapCamera.orthographicSize = isExpanded ? bigMapOrthoSize : miniMapOrthoSize;
        }
    }
}