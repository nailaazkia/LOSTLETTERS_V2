using UnityEngine;
using System;

public static class HintManager
{
    private const string FreeHintKey = "FreeHints";

    public static event Action<int> OnFreeHintsChanged;

    public static int GetFreeHints()
    {
        return PlayerPrefs.GetInt(FreeHintKey, 0);
    }

    public static void AddFreeHint(int amount)
    {
        if (amount <= 0) return;

        int currentHints = GetFreeHints();
        PlayerPrefs.SetInt(FreeHintKey, currentHints + amount);
        PlayerPrefs.Save();
        
        OnFreeHintsChanged?.Invoke(GetFreeHints());
        Debug.Log("Free Hint bertambah: " + amount + ". Total sekarang: " + GetFreeHints());
    }

    public static bool UseFreeHint()
    {
        int currentHints = GetFreeHints();
        if (currentHints > 0)
        {
            PlayerPrefs.SetInt(FreeHintKey, currentHints - 1);
            PlayerPrefs.Save();
            
            OnFreeHintsChanged?.Invoke(GetFreeHints());
            Debug.Log("Menggunakan 1 Free Hint. Sisa: " + GetFreeHints());
            return true;
        }

        return false;
    }

    public static void ResetFreeHints()
    {
        PlayerPrefs.SetInt(FreeHintKey, 0);
        PlayerPrefs.Save();
        OnFreeHintsChanged?.Invoke(0);
        Debug.Log("Semua Free Hint di-reset menjadi 0.");
    }
}
