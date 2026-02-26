using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    private Rigidbody rigidBody;

    private float enemyVelocity = 2000;

    public Vector2 enemyMoveValue;

    [SerializeField] private Transform enemyBulletTransform;

    [SerializeField] private float shootInterval = 1f;

    private float shootTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

       
    }
    void FixedUpdate()
    {
        Shoot();
       Movement();
    }

    void Movement()
    {
      rigidBody.linearVelocity = Vector3.down * enemyVelocity;
    }

    void Shoot()
     {
        shootTimer += Time.fixedDeltaTime;

        if (shootTimer >= shootInterval)
        {
            GameObject bullet = PoolManager.Instance.GetPooledObjects(
                1,
                enemyBulletTransform.position,
                enemyBulletTransform.rotation
            );

            bullet.SetActive(true);
            shootTimer = 0f;
        }
     }
   
    void OnTriggerEnter(Collider collider)
    {
        if(collider.gameObject.CompareTag("DeadZone"))
        {
           gameObject.SetActive(false);
        }

        if(collider.gameObject.CompareTag("BalaPlayer"))
        {
            gameObject.SetActive(false);
          
        }
    }
     void OnEnable()
    {
        transform.position = EnemySpawner.Instance.spawner.position;
        shootTimer = 0f;
    }


    void Death()
    {
        gameObject.SetActive(false);
    }

}
