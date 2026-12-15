using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "VFXCongig_New", menuName = "One More Drop/Merge VFX Config")]

public class MergeVfxConfig : ScriptableObject
{
    [Header("Nhận diện và hiển thị")]
    public string vfxId = "classic_explosion";
    public string displayName = "Nổ mặc định";
    public Sprite shopIcon;

    [Header("Shop và trạng thái")]
    public int price = 0;
    public bool unlockedBydefault = false;

    [Header("Prefab hiệu ứng")]
    public GameObject vfxPrefab;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
