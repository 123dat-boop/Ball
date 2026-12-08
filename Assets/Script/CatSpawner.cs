using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatSpawner : MonoBehaviour
{
    [Header("Setting")]
    [Tooltip("Danh sach các prefabs meo")]
    public GameObject[] catPrefabs;
    [Tooltip("Gioi han di chuyen truc X (trai/phai)")]
    public float minX = -2.0f;
    public float maxX = 2.0f;
    

    [Tooltip("Thoi gian cho truoc khi tao bong tiep theo")]
    public float spawnDelay = 0.8f;

    private GameObject currentCat;
    private Rigidbody2D currentCatRb;
    private bool canDrop = false;

    public GameOverController gameOverController;

    [SerializeField ]private dropLine DropLine;
    void MoveSpawner()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10f;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        float clampedX = Mathf.Clamp(worldPos.x, minX, maxX);
        transform.position = new Vector3(clampedX, transform.position.y, 0);
        currentCat.transform.position = transform.position;
        Debug.DrawLine(new Vector3(clampedX, -5, 0), new Vector3(clampedX , 5, 0), Color.gray);
    }


    // Start is called before the first frame update
    void Start()
    {
        SpawnNewCat();
    }
    
    // Update is called once per frame
    public void ResetGameOver()
    {
        
    }
    public void ResetSpawnerAfterRevive()
    {
        canDrop = true;
        if (currentCat == null)
        {
            SpawnNewCat();
        }
    }
    void Update()
    {
        if (gameOverController.IsGameOver == true)
        {
            Debug.Log(" Game Over ");
            return;
        }
        
        if (currentCat == null || !canDrop) return;
        MoveSpawner();
        if (DropLine == null) return;
        {
            DropLine.FollowMouse(transform.position.x, 0.5f); 
        }
        if (Input.GetMouseButtonUp(0))
        {

            DropCat();
            if (DropLine != null) DropLine.Hide();
        }
    }
    void SpawnNewCat()
    {
        if (gameOverController.IsGameOver == true) return;
        if (catPrefabs == null || catPrefabs.Length == 0)
        {
            Debug.LogError("chua keo prefab meo vao danh sach catprefabs");
            return;
        }
        int randomIndex = Random.Range(0, catPrefabs.Length);
        
        currentCat = Instantiate(catPrefabs[randomIndex], transform.position, Quaternion.identity);

        currentCatRb = currentCat.GetComponent<Rigidbody2D>();
        if(currentCat != null)
        {
            currentCatRb.bodyType = RigidbodyType2D.Kinematic;
            currentCatRb.velocity = Vector2.zero;
            currentCatRb.angularVelocity = 0f;

        } canDrop = true;
    }
    void DropCat()
    {
        canDrop = false;
        if (currentCatRb != null)
        {
            currentCatRb.bodyType = RigidbodyType2D.Dynamic;
        }
        currentCat = null;
        currentCatRb = null;
        Invoke(nameof(SpawnNewCat), spawnDelay);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(minX, transform.position.y - 0.5f, 0), new Vector3(minX, transform.position.y + 0.5f, 0));
        Gizmos.DrawLine(new Vector3(maxX, transform.position.y - 0.5f, 0), new Vector3(maxX, transform.position.y + 0.5f, 0));
    }
}
