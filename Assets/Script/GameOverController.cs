using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverController : MonoBehaviour
{
    private float timer = 0f;
    public bool isGameOver { get; set; }
    private int Balls = 0;
    [SerializeField] private float GameOverDelay = 2f; //Bộ đếm thời gian (có thể thay đổi)
    public GameOverManager gameOverManager;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void ResetGameOver()
    {
        Debug.Log("Bắt đầu resetgameover trên object: " + gameObject.name);
       
        GameObject[] allBalls = GameObject.FindGameObjectsWithTag("Ball");
        Debug.Log("Tìm thấy số bóng có tag Ball để xóa: " + allBalls.Length);
        for(int i = 0; i< allBalls.Length; i++)
        {
            if(allBalls[i] != null)
            {
                
                Destroy(allBalls[i]);
            }
        }
        Balls = 0;
        timer = 0f;
        isGameOver = false;
    }
    // Update is called once per frame
    void Update()
    {
        if(Balls > 0)
        {
            timer = timer + Time.deltaTime;
            if (timer >= GameOverDelay && isGameOver == false)
            {
                gameOverManager.GameOverPanel();
                isGameOver = true;
                
            }
        } else
        {
            timer = 0f;
        }
    }
    public bool IsGameOver
    {
        get { return isGameOver; }
    }
    private void OnTriggerEnter2D(Collider2D other) // other đại diện cho colider2d vừa đi vào/ra vùng trigger
    {
        if (other.CompareTag("Ball"))
        {
            Balls++;
            Debug.Log("So bong trong vung trigger:  " + Balls);
            
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            Balls--;
            if (Balls < 0) Balls = 0;
            Debug.Log("So bong trong vung trigger:  " + Balls);
        }
    }
}
