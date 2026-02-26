using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public static EnemySpawner Instance;
    

    private float spawningTime = 5f;

    private float spawningTimer;

    [SerializeField] public Transform spawner;

    [SerializeField] private GameObject prefab;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    
   

    
    void Update()
    {
        spawningTimer += Time.deltaTime;

        if(spawningTimer >= spawningTime)
        {
            GameObject enemy = PoolManager.Instance.GetPooledObjects(2, spawner.position, prefab.transform.rotation);
            enemy.transform.position = spawner.position;
            enemy.SetActive(true);
            spawningTimer = 0f;
        }
    }
}
