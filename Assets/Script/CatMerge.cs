using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatMerge : MonoBehaviour
{
    [Header("Cat Identity")]
    [Tooltip("Cap do hien tai cua ball")]
    public int ballLevel = 1;

    [Tooltip("prefab cua ball cap cao hon khi gop")]
    public GameObject nextLevelCatPrefab;
    private bool hasMerged = false;
    private SocreManager scoreManager;
    private CatInfo catInfo;

    private static readonly float[] LevelPpu =
    {
        1800f,
        1600f,
        1400f,
        1300f,
        1100f,
        1000f,
        800f,
        600f,
        500f,
        400f
    };
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Merge và xóa bóng
        if (collision.gameObject.CompareTag("Ball"))
        {
            CatMerge ortherCat = collision.gameObject.GetComponent<CatMerge>();
            if (ortherCat != null && ortherCat.ballLevel == this.ballLevel && !this.hasMerged && !ortherCat.hasMerged)
            {
                this.hasMerged = true;
                ortherCat.hasMerged = true;
                if(this.gameObject.GetInstanceID() < collision.gameObject.GetInstanceID())
                {

                    Vector2 spawnPos = (transform.position + collision.transform.position) / 2f;
                    CreateNextLevelCat(spawnPos);
                    scoreManager.AddScore(catInfo.scoreValue);
                    // Hiệu ứng Merge
                    int index = Mathf.Clamp(ballLevel -1, 0, LevelPpu .Length -1);
                    float sizeRatioToLv1 = LevelPpu[0] / LevelPpu[index];
                    float baseScale = 0.35f;
                    float vfxScale = Mathf.Clamp(baseScale * sizeRatioToLv1 ,0.1f,3.0f);
                    if(MergeVfxManager.Instance != null)
                    {
                        MergeVfxManager.Instance.SpawnMergeVfx(spawnPos, 1f);

                    }

                    Destroy(this.gameObject);
                    Destroy(collision.gameObject);

                }
            }
        }
    }
    void CreateNextLevelCat (Vector2 Pos)
    {
        if (nextLevelCatPrefab == null)                                                                                                                                                                             
        {
            return;
        }
        else
        {
            GameObject newCat = Instantiate(nextLevelCatPrefab, Pos, Quaternion.identity);
            Rigidbody2D rb = newCat.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }
    }
    // Start is called before the first frame update
   private void Start()
    {
        scoreManager = FindObjectOfType<SocreManager>();
        catInfo = GetComponent<CatInfo>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
