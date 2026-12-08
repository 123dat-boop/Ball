using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    public Renderer bgrenderer;
    public Vector2 speed = new Vector2(0.15f, -0.15f);
    private void Update()
    {
        if (bgrenderer == null) return;
        bgrenderer.material.mainTextureOffset += speed * Time.deltaTime;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    
}
