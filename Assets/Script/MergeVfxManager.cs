using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MergeVfxManager : MonoBehaviour
{
    public static MergeVfxManager Instance { get; private set; }
    [Header("Danh sách hiệu ứng (Shop/Settings)")]
    [SerializeField] private List<MergeVfxConfig> allVfxConfigs = new List<MergeVfxConfig>();

    [Header("Hiệu ứng dự phòng")]
    [SerializeField] private MergeVfxConfig fallbackConfig;

    private const string SELECTED_VFX_KEY = "ONE_MORE_DROP_SELECT_VFX";
    private const string UNLOCKED_PREFIX = "ONE_MORE_DROP_UNLOCKED_VFX_";

    public MergeVfxConfig CurrentConfig { get; private set; }

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        EnsureDefaultUnlocks();
        LoadSelectedVfx();
    }
    private void EnsureDefaultUnlocks()
    {
        foreach (var config in allVfxConfigs)
        {
            if (config == null || string.IsNullOrEmpty(config.vfxId)) continue;
            if (config.unlockedBydefault)
            {
                PlayerPrefs.SetInt(UNLOCKED_PREFIX + config.vfxId, 1);
            }
        }
        PlayerPrefs.Save();
    }

    public bool IsUnlockVfx(MergeVfxConfig config)
    {
        if (config == null) return false;
        if (config.unlockedBydefault) return true;
        return PlayerPrefs.GetInt(UNLOCKED_PREFIX + config.vfxId, 0) == 1;
    }
    public bool UnlockVfx(MergeVfxConfig config)
    {
        if (config == null || string.IsNullOrEmpty(config.vfxId)) return false;

        PlayerPrefs.SetInt(UNLOCKED_PREFIX + config.vfxId, 1);
        PlayerPrefs.Save();
        return true;
    }

    public bool SelectVfx(MergeVfxConfig config)
    {
        if (config == null || !IsUnlockVfx(config)) return false;
        CurrentConfig = config;
        PlayerPrefs.SetString(SELECTED_VFX_KEY, config.vfxId);
        PlayerPrefs.Save();
        return true;
    }

    private void LoadSelectedVfx()
    {
        string saveId = PlayerPrefs.GetString(SELECTED_VFX_KEY, "");

        foreach (var config in allVfxConfigs)
        {
            if (config != null && config.vfxId == saveId && IsUnlockVfx(config))
            {
                CurrentConfig = config;
                return;
            }
        }
        if (fallbackConfig != null)
        {
            CurrentConfig = fallbackConfig;
            return;
        }
        foreach (var config in allVfxConfigs)
        {
            if (config != null && IsUnlockVfx (config))
            {
                CurrentConfig = config;
                return;
            }
        }
    }
     public GameObject SpawnMergeVfx (Vector3 position, float scaleMultiplier = 1f)
    {
        MergeVfxConfig activeConfig = CurrentConfig != null ? CurrentConfig : fallbackConfig;
        if(activeConfig == null || activeConfig .vfxPrefab == null)
        {
            Debug.LogWarning("[MergeVfxManager] chưa có config hoặc vfxPrefab hợp lệ để spawn");
            return null;
        }
        GameObject vfxInstance = Instantiate(activeConfig.vfxPrefab, position, Quaternion.identity);
        vfxInstance.transform.localScale *= scaleMultiplier;
        return vfxInstance;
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
