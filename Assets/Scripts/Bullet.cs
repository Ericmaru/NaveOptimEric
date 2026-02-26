using UnityEngine;

public class Bullet : MonoBehaviour
{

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
        bulletRigidbody.linearVelocity = Vector3.up * bulletVelocity;
    }
    void OnTriggerEnter(Collider collider)
    {
        if(collider.gameObject.CompareTag("DeadZone"))
        {
           gameObject.SetActive(false);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            gameObject.SetActive(false);
          
        }


    }
    void OnBecameInvisible()
    {
        gameObject.SetActive(false);
    }
}
