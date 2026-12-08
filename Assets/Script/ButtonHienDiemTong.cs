using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonHienDiemTong : MonoBehaviour
{
    public GameObject HienTongDiem;
    public GameOverManager TatgameOverManager;
    public ButtenChoiTiep buttenChoiTiep;
    // Start is called before the first frame update

    public void OpenHienTongDiem()
    {
        if(TatgameOverManager!=null && TatgameOverManager.gameOverPanel != null)
        {
            TatgameOverManager.gameOverPanel.SetActive(false);
        }
        if(HienTongDiem != null)
        {
            HienTongDiem.SetActive(true);
        }
        buttenChoiTiep.ResetLuotChoiTiep();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
