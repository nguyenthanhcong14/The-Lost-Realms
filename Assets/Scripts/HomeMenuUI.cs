using UnityEngine;

using UnityEngine.SceneManagement;



public class HomeMenuUI : MonoBehaviour

{

[SerializeField] private string worldMapSceneName = "World Map";



public void OnPlayButtonClicked()

{

Time.timeScale = 1f;

SceneManager.LoadScene(worldMapSceneName);

}

}