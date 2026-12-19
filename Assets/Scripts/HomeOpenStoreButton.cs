using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class HomeOpenStoreButton : MonoBehaviour
{
    [SerializeField] private string storeSceneName = "Store";
    [SerializeField] private bool preventDoubleClick = true;

    private Button _button;
    private bool _isLoading;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OpenStore);
    }

    public void OpenStore()
    {
        if (preventDoubleClick && _isLoading) return;
        _isLoading = true;

        Time.timeScale = 1f;

        if (_button != null)
            _button.interactable = false;

        SceneManager.LoadScene(storeSceneName);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(OpenStore);
    }
}
