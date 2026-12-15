using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDestroyVfx : MonoBehaviour
{
    // Start is called before the first frame update
    private void Start()
    {
        Animator anim = GetComponent<Animator>();
        float clipLength = 0.35f;
        if(anim != null && anim.runtimeAnimatorController != null)
        {
            var clips = anim.runtimeAnimatorController.animationClips;
            if(clips.Length > 0 && clips[0].length > 0f)
            {
                clipLength = clips[0].length;
            }
        }
        Destroy(gameObject, clipLength);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
