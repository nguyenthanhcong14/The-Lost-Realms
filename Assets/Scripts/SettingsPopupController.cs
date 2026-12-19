using UnityEngine;

using UnityEngine.UI;



public class SettingsPopupController : MonoBehaviour

{

[Header("Popup & Nút bấm")]

[SerializeField] private GameObject settingsPopup; // Kéo object SettingsPopup vào đây

[SerializeField] private Button openSettingsButton; // Nút bánh răng trên HUD_Main

[SerializeField] private Button closeSettingsButton; // Nút X / Resume trong SettingsPopup

[SerializeField] private Button exitToDefeatButton; // Nút Exit trong SettingsPopup



[Header("Liên kết Defeat")]

[SerializeField] private DefeatController defeatController; // Kéo object chứa DefeatController vào đây



[Header("Tùy chọn tạm dừng game")]

[SerializeField] private bool pauseGameWhenOpen = true;



private void Awake()

{

if (openSettingsButton != null)

{

openSettingsButton.onClick.AddListener(OpenSettings);

}



if (closeSettingsButton != null)

{

closeSettingsButton.onClick.AddListener(CloseSettings);

}



if (exitToDefeatButton != null)

{

exitToDefeatButton.onClick.AddListener(ExitAsDefeat);

}

}



private void Start()

{

if (settingsPopup != null)

{

settingsPopup.SetActive(false);

}

}



public void OpenSettings()

{

if (settingsPopup != null)

{

settingsPopup.SetActive(true);

}



if (pauseGameWhenOpen)

{

Time.timeScale = 0f;

}

}



public void CloseSettings()

{

if (settingsPopup != null)

{

settingsPopup.SetActive(false);

}



if (pauseGameWhenOpen)

{

Time.timeScale = 1f;

}

}



public void ExitAsDefeat()

{

if (settingsPopup != null)

{

settingsPopup.SetActive(false);

}



DefeatController targetDefeat = defeatController != null

? defeatController

: FindAnyObjectByType<DefeatController>();



if (targetDefeat != null)

{

targetDefeat.TriggerDefeat();

}

else

{

Time.timeScale = 1f;

}

}

}