using UnityEngine;
using TMPro;
using System.Collections;

public class HeartDisplay : MonoBehaviour
{
    public TextMeshProUGUI heartText; // Untuk teks "5" atau "5/5"
    public TextMeshProUGUI timerText; // Untuk teks countdown "24:59"

    void Awake()
    {
        if (heartText == null) heartText = GetComponent<TextMeshProUGUI>();
        if (heartText == null) heartText = GetComponentInChildren<TextMeshProUGUI>();

        // AUTO FIX: Hapus CoinDisplay jika tidak sengaja tertempel di UI Hati (biasanya karena hasil duplikasi)
        CoinDisplay wrongScript = GetComponent<CoinDisplay>();
        if (wrongScript != null)
        {
            Destroy(wrongScript);
        }
        
        if (heartText != null)
        {
            CoinDisplay wrongScript2 = heartText.GetComponent<CoinDisplay>();
            if (wrongScript2 != null)
            {
                Destroy(wrongScript2);
            }
        }
    }

    void Start()
    {
        UpdateHeartUI(HeartManager.GetHearts());
        StartCoroutine(UpdateTimerRoutine());
    }

    void OnEnable()
    {
        HeartManager.OnHeartsChanged += UpdateHeartUI;
        HeartManager.OnHeartEmpty += ShowEmptyWarning;
        UpdateHeartUI(HeartManager.GetHearts());
    }

    void OnDisable()
    {
        HeartManager.OnHeartsChanged -= UpdateHeartUI;
        HeartManager.OnHeartEmpty -= ShowEmptyWarning;
    }

    private void ShowEmptyWarning()
    {
        StartCoroutine(AnimateWarningText());
    }

    private IEnumerator AnimateWarningText()
    {
        // Buat objek teks baru untuk peringatan
        GameObject textObj = new GameObject("HeartWarningText");
        textObj.transform.SetParent(transform, false);
        
        TextMeshProUGUI warningText = textObj.AddComponent<TextMeshProUGUI>();
        warningText.text = "Hati tidak cukup!";
        warningText.color = Color.red;
        warningText.fontSize = heartText != null ? heartText.fontSize * 0.7f : 24f;
        warningText.fontStyle = FontStyles.Bold;
        warningText.alignment = TextAlignmentOptions.Center;

        RectTransform rt = warningText.rectTransform;
        // Posisikan sedikit di bawah teks hati utama dan geser ke kiri (-90) agar tidak menabrak timer
        rt.anchoredPosition = new Vector2(-90f, -45f);
        
        float duration = 1.5f;
        float elapsed = 0f;
        Vector2 startPos = rt.anchoredPosition;
        // Gerak turun sedikit
        Vector2 endPos = startPos + new Vector2(0, -35f);
        Color startColor = warningText.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // unscaled supaya tetap jalan saat pause
            float t = elapsed / duration;
            
            rt.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            warningText.color = Color.Lerp(startColor, endColor, t);
            
            yield return null;
        }

        Destroy(textObj);
    }

    private void UpdateHeartUI(int currentHearts)
    {
        if (heartText != null)
        {
            heartText.text = currentHearts.ToString() + "/" + HeartManager.MaxHearts;
        }
        
        if (timerText != null)
        {
            bool needsTimer = currentHearts < HeartManager.MaxHearts;
            timerText.gameObject.SetActive(needsTimer);
            if (needsTimer)
            {
                UpdateTimerText(HeartManager.CheckForRegeneration());
            }
        }
    }

    private void UpdateTimerText(int secondsRemaining)
    {
        if (timerText != null)
        {
            int minutes = secondsRemaining / 60;
            int seconds = secondsRemaining % 60;
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    private IEnumerator UpdateTimerRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(1f); // Update setiap 1 detik
        while (true)
        {
            int currentHearts = HeartManager.GetHearts();
            
            if (currentHearts < HeartManager.MaxHearts)
            {
                int secondsRemaining = HeartManager.CheckForRegeneration();
                if (timerText != null)
                {
                    if (!timerText.gameObject.activeSelf) timerText.gameObject.SetActive(true);
                    UpdateTimerText(secondsRemaining);
                }
            }
            else
            {
                if (timerText != null && timerText.gameObject.activeSelf)
                {
                    timerText.gameObject.SetActive(false);
                }
            }
            
            yield return wait;
        }
    }
}
