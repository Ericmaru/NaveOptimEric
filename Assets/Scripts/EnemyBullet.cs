using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  public float bulletVelocity = 2500;
    private Rigidbody bulletRigidbody;

    void Awake()
    {
        bulletRigidbody = GetComponent<Rigidbody>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bulletRigidbody.linearVelocity = Vector3.down * bulletVelocity;
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            gameObject.SetActive(false);
        }
    }
    void OnTriggerEnter(Collider collider)
    {
        if(collider.gameObject.CompareTag("DeadZone"))
        {
           gameObject.SetActive(false);
        }
    }
    void OnBecameInvisible()
    {
        gameObject.SetActive(false);
    }
}
