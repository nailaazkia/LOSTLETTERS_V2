using UnityEngine;
using System;

public static class HeartManager
{
    private const string HeartKey = "PlayerHearts";
    private const string LastRegenTimeKey = "LastHeartRegenTime";
    public const int MaxHearts = 5;
    private const int RegenTimeSeconds = 25 * 60; // 25 menit

    public static event Action<int> OnHeartsChanged;
    public static event Action OnHeartEmpty;

    public static int GetHearts()
    {
        if (!PlayerPrefs.HasKey(HeartKey))
        {
            PlayerPrefs.SetInt(HeartKey, MaxHearts);
            PlayerPrefs.SetString(LastRegenTimeKey, DateTime.Now.ToString());
            PlayerPrefs.Save();
        }
        
        CheckForRegeneration();
        
        int currentHearts = PlayerPrefs.GetInt(HeartKey, MaxHearts);
        if (currentHearts > MaxHearts)
        {
            currentHearts = MaxHearts;
            PlayerPrefs.SetInt(HeartKey, currentHearts);
            PlayerPrefs.Save();
        }
        
        return currentHearts;
    }

    public static bool UseHeart()
    {
        int currentHearts = GetHearts();
        
        if (currentHearts > 0)
        {
            // Jika sebelumnya full, mulai hitung mundur dari SEKARANG
            if (currentHearts == MaxHearts)
            {
                PlayerPrefs.SetString(LastRegenTimeKey, DateTime.Now.ToString());
            }

            PlayerPrefs.SetInt(HeartKey, currentHearts - 1);
            PlayerPrefs.Save();
            
            OnHeartsChanged?.Invoke(GetHearts());
            Debug.Log("Menggunakan 1 hati. Sisa: " + GetHearts());
            return true;
        }

        Debug.Log("Hati tidak cukup!");
        OnHeartEmpty?.Invoke();
        return false;
    }

    public static void AddHearts(int amount)
    {
        if (amount <= 0) return;

        int currentHearts = GetHearts();
        int newHearts = Mathf.Min(currentHearts + amount, MaxHearts); // max 5
        
        PlayerPrefs.SetInt(HeartKey, newHearts);
        PlayerPrefs.Save();
        
        OnHeartsChanged?.Invoke(newHearts);
        Debug.Log("Menambahkan " + amount + " hati. Total: " + newHearts);
    }

    public static void ResetHearts()
    {
        PlayerPrefs.SetInt(HeartKey, MaxHearts);
        PlayerPrefs.SetString(LastRegenTimeKey, DateTime.Now.ToString());
        PlayerPrefs.Save();
        OnHeartsChanged?.Invoke(MaxHearts);
        Debug.Log("Semua hati di-reset menjadi " + MaxHearts);
    }

    public static int CheckForRegeneration()
    {
        int currentHearts = PlayerPrefs.GetInt(HeartKey, MaxHearts);
        if (currentHearts > MaxHearts)
        {
            currentHearts = MaxHearts;
            PlayerPrefs.SetInt(HeartKey, currentHearts);
            PlayerPrefs.Save();
        }
        
        if (currentHearts >= MaxHearts)
        {
            return 0; // Tidak butuh regenerasi
        }

        string lastRegenStr = PlayerPrefs.GetString(LastRegenTimeKey, DateTime.Now.ToString());
        DateTime lastRegenTime;
        if (!DateTime.TryParse(lastRegenStr, out lastRegenTime))
        {
            lastRegenTime = DateTime.Now;
        }

        TimeSpan timePassed = DateTime.Now - lastRegenTime;
        int secondsPassed = (int)timePassed.TotalSeconds;

        if (secondsPassed >= RegenTimeSeconds)
        {
            int heartsToAdd = secondsPassed / RegenTimeSeconds;
            int remainingSeconds = secondsPassed % RegenTimeSeconds;

            int newHearts = Mathf.Min(currentHearts + heartsToAdd, MaxHearts);
            PlayerPrefs.SetInt(HeartKey, newHearts);

            // Update waktu regenerasi dikurangi sisa detik yang belum jadi hati
            DateTime newRegenTime = DateTime.Now.AddSeconds(-remainingSeconds);
            PlayerPrefs.SetString(LastRegenTimeKey, newRegenTime.ToString());
            PlayerPrefs.Save();

            currentHearts = newHearts;
            OnHeartsChanged?.Invoke(currentHearts);
            
            if (currentHearts >= MaxHearts)
            {
                return 0;
            }
            
            return RegenTimeSeconds - remainingSeconds;
        }

        return RegenTimeSeconds - secondsPassed;
    }
}
