using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class DailyLoginManager : MonoBehaviour
{
    [Header("Pengaturan UI Daily Login")]
    public GameObject loginPopup;          // Masukkan objek pop-up / panel alas di sini
    public Button openPopupButton;         // Tombol logo (ikon kalender yang floating)
    public Button closePopupButton;        // Tombol X atau tutup pop-up

    [Header("Tombol Hadiah (Hari 1 - 7)")]
    public Button[] dailyButtons;          // Masukkan ke-7 tombol hari dari UI
    public GameObject[] checkmarks;        // (Opsional) Ikon centang untuk hari yang sudah diklaim

    [Header("Efek Melayang (Floating)")]
    public RectTransform iconTransform;    // Masukkan RectTransform ikon kalender di sini
    public float floatSpeed = 2.0f;        // Kecepatan melayang naik-turun
    public float floatAmplitude = 6.0f;    // Jarak melayang naik-turun (pixel)
    public float swaySpeed = 1.5f;         // Kecepatan kemiringan berayun
    public float swayAngle = 5.0f;         // Sudut kemiringan berayun (derajat)
    private Vector2 initialIconPos;

    // Variabel internal
    private int currentStreak = 0;         // Hari ke-berapa pemain berada
    private string lastLoginDateStr = "";

    private void Start()
    {
        // 1. Inisialisasi posisi melayang
        if (iconTransform == null && openPopupButton != null)
        {
            iconTransform = openPopupButton.GetComponent<RectTransform>();
        }
        
        if (iconTransform != null)
        {
            initialIconPos = iconTransform.anchoredPosition;
        }

        // 2. Tutup popup pada saat mulai game
        if (loginPopup != null) loginPopup.SetActive(false);

        // 3. Pasang aksi pada tombol
        if (openPopupButton != null)
            openPopupButton.onClick.AddListener(BukaPopup);

        if (closePopupButton != null)
        {
            closePopupButton.onClick.AddListener(TutupPopup);
        }
        else if (loginPopup != null)
        {
            CreateCloseButton();
        }

        for (int i = 0; i < dailyButtons.Length; i++)
        {
            int indexHari = i; // Penting untuk closure
            if (dailyButtons[i] != null)
            {
                dailyButtons[i].onClick.AddListener(() => ClaimReward(indexHari));
            }
        }

        // 4. Hitung tanggal dan streak pemain hari ini
        HitungLogin();
    }

    private void CreateCloseButton()
    {
        // Membuat GameObject tombol
        GameObject btnObj = new GameObject("Btn_CloseAuto");
        btnObj.transform.SetParent(loginPopup.transform, false);

        // Menambahkan komponen Image (warna merah tua seperti surat)
        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.85f, 0.25f, 0.25f, 1f); // Merah

        // Mengatur posisi RectTransform (Pojok Kanan Atas)
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(1, 1);
        rt.sizeDelta = new Vector2(40, 40);
        rt.anchoredPosition = new Vector2(15, 15); // Sedikit keluar dari ujung alas

        // Menambahkan teks "X"
        GameObject textObj = new GameObject("Text_X");
        textObj.transform.SetParent(btnObj.transform, false);
        
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = "X";
        tmp.fontSize = 24;
        tmp.color = Color.white;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        
        RectTransform textRt = tmp.rectTransform;
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;

        // Menambahkan komponen Button dan Event
        closePopupButton = btnObj.AddComponent<Button>();
        closePopupButton.onClick.AddListener(TutupPopup);
    }

    private void Update()
    {
        // Animasi floating kalender
        if (iconTransform != null && !loginPopup.activeSelf)
        {
            float time = Time.unscaledTime;
            
            // 1. Melayang naik-turun yang sangat lembut (Sine wave Y offset)
            float newY = initialIconPos.y + Mathf.Sin(time * floatSpeed) * floatAmplitude;
            iconTransform.anchoredPosition = new Vector2(initialIconPos.x, newY);

            // 2. Ayunan kemiringan kiri-kanan seperti tertiup angin lembut (Sine wave Z rotation)
            float zRot = Mathf.Sin(time * swaySpeed) * swayAngle;
            iconTransform.localRotation = Quaternion.Euler(0, 0, zRot);

            // 3. Efek denyut ukuran sangat halus (Sine wave Scale pulse)
            float scalePulse = 1.0f + Mathf.Sin(time * floatSpeed * 0.8f) * 0.04f;
            iconTransform.localScale = new Vector3(scalePulse, scalePulse, 1f);
        }
    }

    private void HitungLogin()
    {
        currentStreak = PlayerPrefs.GetInt("DailyLogin_Streak", 0);
        lastLoginDateStr = PlayerPrefs.GetString("DailyLogin_LastDate", "");

        DateTime lastLoginDate;
        bool isDateValid = DateTime.TryParse(lastLoginDateStr, out lastLoginDate);

        if (isDateValid)
        {
            TimeSpan timePassed = DateTime.Now.Date - lastLoginDate.Date;

            if (timePassed.Days == 1)
            {
                // Hari berikutnya, streak berlanjut
                PlayerPrefs.SetInt("DailyLogin_IsRewardClaimedToday", 0);
            }
            else if (timePassed.Days > 1)
            {
                // Terlewat lebih dari 1 hari, kembali ke hari 1
                currentStreak = 0;
                PlayerPrefs.SetInt("DailyLogin_Streak", currentStreak);
                PlayerPrefs.SetInt("DailyLogin_IsRewardClaimedToday", 0);
            }
            // Jika timePassed.Days == 0, berarti masih di hari yang sama (sudah claim atau belum)
        }
        else
        {
            // Pemain baru pertama kali main
            currentStreak = 0;
            PlayerPrefs.SetInt("DailyLogin_Streak", currentStreak);
            PlayerPrefs.SetInt("DailyLogin_IsRewardClaimedToday", 0);
        }

        PlayerPrefs.Save();
    }

    public void BukaPopup()
    {
        if (loginPopup != null)
        {
            loginPopup.SetActive(true);
            UpdateUI(); // Perbarui tampilan tombol saat pop-up dibuka
        }
    }

    public void TutupPopup()
    {
        if (loginPopup != null) loginPopup.SetActive(false);
    }

    private void UpdateUI()
    {
        bool isClaimedToday = PlayerPrefs.GetInt("DailyLogin_IsRewardClaimedToday", 0) == 1;

        for (int i = 0; i < dailyButtons.Length; i++)
        {
            if (dailyButtons[i] == null) continue;

            if (i < currentStreak)
            {
                // Hari-hari sebelumnya (Sudah diklaim)
                dailyButtons[i].interactable = false;
                if (checkmarks.Length > i && checkmarks[i] != null) checkmarks[i].SetActive(true);
            }
            else if (i == currentStreak)
            {
                // Hari ini (Bisa diklaim jika belum)
                dailyButtons[i].interactable = !isClaimedToday;
                if (checkmarks.Length > i && checkmarks[i] != null) checkmarks[i].SetActive(isClaimedToday);
            }
            else
            {
                // Hari-hari yang akan datang (Belum bisa diklaim)
                dailyButtons[i].interactable = false;
                if (checkmarks.Length > i && checkmarks[i] != null) checkmarks[i].SetActive(false);
            }
        }
    }

    private void ClaimReward(int dayIndex)
    {
        Debug.Log("Mencoba klaim hari ke-" + (dayIndex + 1));
        bool isClaimedToday = PlayerPrefs.GetInt("DailyLogin_IsRewardClaimedToday", 0) == 1;

        Debug.Log("Status: currentStreak=" + currentStreak + ", isClaimedToday=" + isClaimedToday);

        if (dayIndex == currentStreak && !isClaimedToday)
        {
            // Berikan reward sesuai dengan harinya
            switch (dayIndex)
            {
                case 0: // Day 1
                    CoinManager.AddCoins(1000);
                    break;
                case 1: // Day 2
                    HeartManager.AddHearts(2);
                    break;
                case 2: // Day 3
                    HintManager.AddFreeHint(1);
                    break;
                case 3: // Day 4
                    CoinManager.AddCoins(500);
                    break;
                case 4: // Day 5
                    HeartManager.AddHearts(1);
                    break;
                case 5: // Day 6
                    HintManager.AddFreeHint(2);
                    break;
                case 6: // Day 7
                    HeartManager.AddHearts(2);
                    break;
            }

            Debug.Log("BERHASIL mendapatkan reward hari ke-" + (dayIndex + 1));

            // Perbarui data pemain
            PlayerPrefs.SetInt("DailyLogin_IsRewardClaimedToday", 1);
            PlayerPrefs.SetString("DailyLogin_LastDate", DateTime.Now.Date.ToString());
            
            // Tambah streak. Jika sudah hari ke-7, kembalikan ke 0 untuk besok
            currentStreak++;
            if (currentStreak >= 7) currentStreak = 0;
            
            PlayerPrefs.SetInt("DailyLogin_Streak", currentStreak);
            PlayerPrefs.Save();

            // Perbarui tampilan tombol
            UpdateUI();
        }
        else
        {
            Debug.LogWarning("GAGAL KLAIM: Reward belum bisa diklaim atau sudah diambil hari ini! (Harusnya hari ke-" + (currentStreak+1) + ")");
        }
    }

    [ContextMenu("Reset Data Login (Untuk Testing)")]
    public void ResetLoginData()
    {
        PlayerPrefs.DeleteKey("DailyLogin_Streak");
        PlayerPrefs.DeleteKey("DailyLogin_LastDate");
        PlayerPrefs.DeleteKey("DailyLogin_IsRewardClaimedToday");
        PlayerPrefs.Save();
        
        HitungLogin();
        UpdateUI();
        Debug.Log("Data Daily Login berhasil direset ke Hari 1!");
    }
}
