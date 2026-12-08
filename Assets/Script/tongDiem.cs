using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class tongDiem : MonoBehaviour
{
   public GameOverManager gameOverManager;
    public GameObject tongDiemPanel;
   public SocreManager scoreManager;
    public TMP_Text TongDiem;
    public TMP_Text TongCoinHienTai;


    // Start is called before the first frame update


    void Start()
    {
        tongDiemPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameOverManager.gameOverPanel.activeSelf)
        {
            
            TongDiem.text = "Tổng điểm\n" + scoreManager.scoreTemp;
            TongCoinHienTai.text = "" + PlayerDataManager.DLplayer.coins;
            if (PlayerDataManager.DLplayer != null && scoreManager != null)
            {
                PlayerDataManager.DLplayer.CapNhatHighScore(scoreManager.scoreTemp);
            }
        }
    }
}
