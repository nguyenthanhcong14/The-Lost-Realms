using System.Collections;
using FMODUnity;
using UnityEngine;

public class SwordSlashDown2D : MonoBehaviour
{
    [Header("Aim theo chuột")]
    [SerializeField] private float aimOffset = 0f; // Chỉnh nếu mũi kiếm chưa khớp hướng trục X+

    [Header("Cú chém (offset tương đối so với hướng chuột)")]
    [SerializeField] private float startSlashOffset = 60f;
    [SerializeField] private float endSlashOffset = -75f;
    [SerializeField] private float slashDuration = 0.18f;
    [SerializeField] private int stepCount = 0;
    [SerializeField] private AnimationCurve swingCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Header("Âm thanh FMOD")]
    [SerializeField] private EventReference slashSound;

    private Camera mainCam;
    private Coroutine slashRoutine;
    private bool isSlashing;
    private float currentSlashOffset;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (Input.GetMouseButtonDown(0) && !isSlashing)
        {
            StartSlash();
        }

        UpdateAimAndRotation();
    }

    private void UpdateAimAndRotation()
    {
        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;

        if (Input.mousePosition.x < 0 || Input.mousePosition.x > Screen.width ||
            Input.mousePosition.y < 0 || Input.mousePosition.y > Screen.height)
        {
            return;
        }

        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector3 dir = mouseWorld - transform.position;
        float aimAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Không ghi đè localScale để giữ nguyên độ lớn chuẩn của kiếm
        transform.rotation = Quaternion.Euler(0f, 0f, aimAngle + aimOffset + currentSlashOffset);
    }

    public void StartSlash()
    {
        if (slashRoutine != null)
        {
            StopCoroutine(slashRoutine);
        }
        slashRoutine = StartCoroutine(SlashRoutine());
    }

    private IEnumerator SlashRoutine()
    {
        isSlashing = true;

        if (!slashSound.IsNull)
        {
            RuntimeManager.PlayOneShot(slashSound, transform.position);
        }

        float elapsed = 0f;
        while (elapsed < slashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / slashDuration);
            float curvedT = swingCurve.Evaluate(t);

            float offset = Mathf.Lerp(startSlashOffset, endSlashOffset, curvedT);
            if (stepCount > 0)
            {
                float stepSize = 1f / stepCount;
                float steppedT = Mathf.Floor(curvedT / stepSize) * stepSize;
                offset = Mathf.Lerp(startSlashOffset, endSlashOffset, steppedT);
            }

            currentSlashOffset = offset;
            yield return null;
        }

        // Trả về tư thế nghỉ theo hướng chuột
        currentSlashOffset = 0f;
        isSlashing = false;
        slashRoutine = null;
    }
}