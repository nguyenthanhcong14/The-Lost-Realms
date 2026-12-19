using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class HomeBGM : MonoBehaviour
{
    [Header("Nhạc nền FMOD của Scene này")]
    [SerializeField] private EventReference bgmEvent;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool allowFadeOutOnExit = true;

    private EventInstance bgmInstance;

    private void Start()
    {
        if (playOnStart)
        {
            PlayBGM();
        }
    }

    public void PlayBGM()
    {
        if (bgmEvent.IsNull) return;

        // Tránh khởi tạo chồng nếu đang phát sẵn
        if (bgmInstance.isValid())
        {
            bgmInstance.getPlaybackState(out PLAYBACK_STATE state);
            if (state == PLAYBACK_STATE.PLAYING || state == PLAYBACK_STATE.STARTING)
            {
                return;
            }
        }

        bgmInstance = RuntimeManager.CreateInstance(bgmEvent);
        bgmInstance.start();
    }

    public void StopBGM()
    {
        if (!bgmInstance.isValid()) return;

        bgmInstance.stop(allowFadeOutOnExit ? FMOD.Studio.STOP_MODE.ALLOWFADEOUT : FMOD.Studio.STOP_MODE.IMMEDIATE);
        bgmInstance.release();
        bgmInstance.clearHandle();
    }

    private void OnDestroy()
    {
        // Tự động tắt & giải phóng nhạc nền khi chuyển sang Scene khác
        StopBGM();
    }
}
