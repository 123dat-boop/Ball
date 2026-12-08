using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dropLine : MonoBehaviour
{
   [SerializeField]private SpriteRenderer spriteRenderer;
    public void FollowMouse(float x, float centerY)
    {
        if (spriteRenderer  == null) return;
        spriteRenderer.enabled = true;
        transform.position = new Vector3(x, centerY, transform.position.z);
    }
    public void Hide()
    {
        if (spriteRenderer == null) return;
        spriteRenderer.enabled = false;
    }
    // Start is called before the first frame update
    void Awake()
    {
        if (spriteRenderer == null) return;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
