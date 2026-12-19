using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ExitButton : MonoBehaviour
{
    [SerializeField] private string homeSceneName = "Home";
    [SerializeField] private bool preventDoubleClick = true;

    private Button _button;
    private bool _isLoading;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(GoToHome);
    }

    public void GoToHome()
    {
        if (preventDoubleClick && _isLoading) return;
        _isLoading = true;

        // Đảm bảo thời gian không bị kẹt ở 0 nếu trước đó có mở popup/pause
        Time.timeScale = 1f;

        if (_button != null)
            _button.interactable = false;

        SceneManager.LoadScene(homeSceneName);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(GoToHome);
    }
}
