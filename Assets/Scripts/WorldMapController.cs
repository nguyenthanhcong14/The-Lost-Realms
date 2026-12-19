using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldMapController : MonoBehaviour
{
    [Header("Tên các Scene")]
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private string homeSceneName = "Home";

    // Gọi hàm này ở sự kiện OnClick() của nút địa điểm trên World Map
    public void EnterGameScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    // (Tùy chọn) Gọi hàm này nếu muốn lưu tên địa điểm đang chọn rồi mới vào Game
    public void EnterStage(string stageName)
    {
        PlayerPrefs.SetString("SelectedStage", stageName);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    // (Tùy chọn) Nút quay lại Home từ World Map
    public void BackToHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(homeSceneName);
    }
}