
using UnityEngine;

public class ResumeButton : MonoBehaviour
{
    public void Resume()
    {
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager
            .UnloadSceneAsync("UI Setting");
    }
}
