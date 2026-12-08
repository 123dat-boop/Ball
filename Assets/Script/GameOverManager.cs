using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject CanvasTinhDiem;
    public void GameOverPanel()
    {
        gameOverPanel.SetActive(true);
        CanvasTinhDiem.SetActive(false);
    }
    // Start is called before the first frame update
    void Start()
    {
        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
