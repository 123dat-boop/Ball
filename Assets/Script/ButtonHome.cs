using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonHome : MonoBehaviour
{
    [SerializeField] private string SceneMenu = "SceneMenu";
    public void LoadMenuScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneMenu);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
