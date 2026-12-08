using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtenChoiTiep : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameOverController gameOverController;
    public CatSpawner catSpawner;
    public GameObject CanvasTinhDiem;
    public Button nutChoiTiep;
    int dem = 0;
    // Start is called before the first frame update
    public void ResetLuotChoiTiep()
    {
        dem = 0;
        if (nutChoiTiep != null)
        {
            nutChoiTiep.interactable = true;
        }
    }
    public void CloseTongDiem()
    {
        if(dem >= 1)
        {
            Debug.Log("Đã hết lượt chơi tiếp");
            return;
        }
      
        if(PlayerDataManager.DLplayer.coins >= 10 && gameOverPanel != null)
        {
            if (PlayerDataManager.DLplayer.TieuCoin(1))
            {
                Debug.Log("Đang tắt panel: " + gameOverPanel + "| controller trên object: " + gameOverController.gameObject.name);
                gameOverPanel.gameObject.SetActive(false);
                gameOverController.ResetGameOver();
                CanvasTinhDiem.SetActive(true);
            }
            
            if(catSpawner != null)
            {
                catSpawner.ResetSpawnerAfterRevive();
            }
            dem++;
            if (nutChoiTiep != null)
            {
                nutChoiTiep.interactable = false;
            }
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
