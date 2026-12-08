using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager DLplayer;
    [Header("Dữ liệu người chơi")]
    public int highScore;
    public int coins;

    public SocreManager scoreManager;

    private const string HIGH_SCORE_KEY = "HighScore";
    private const string COINS_KEY = "Coins";
    // Start is called before the first frame update

    private void Awake()
    {
        if (DLplayer == null)
        {
            DLplayer = this;
            DontDestroyOnLoad(gameObject);
            LoadData();
        }
        else
        {
            GameObject.Destroy(gameObject);
        }
    }
    public void LoadData()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
        coins = PlayerPrefs.GetInt(COINS_KEY, 0);
    }
    public void SaveData()
    {
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.SetInt(COINS_KEY, coins);
        PlayerPrefs.Save();
    }
    public void CapNhatHighScore(int diemHienTai)
    {
        if(diemHienTai > highScore)
        {
            highScore = diemHienTai;
            SaveData();
        }
    }
    public void ThemCoin(int soCoinThem)
    {
        coins = coins + soCoinThem;
        SaveData();
    }
    public bool TieuCoin(int soCoinCanDung)
    {
        if (coins >= soCoinCanDung)
        {
            coins = coins - soCoinCanDung;
            SaveData();
            return true;
        }
        return false;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
