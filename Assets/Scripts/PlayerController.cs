using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    private InputAction moveAction;
    public Vector2 moveValue;

    private InputAction attackAction;

    private Rigidbody rigidBody;
   
    public float velocity =  30f;

    [SerializeField] private Transform bulletTransform;

   void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions["Move"];
        attackAction = InputSystem.actions["Attack"];
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(attackAction.WasPressedThisFrame())
        {
            Shoot();
           
        }
        moveValue = moveAction.ReadValue<Vector2>();
        Movement();
    }

    void Movement()
    {
        rigidBody.linearVelocity = moveValue * velocity;
    }

    void Shoot()
    {
        GameObject bullet = PoolManager.Instance.GetPooledObjects(0, bulletTransform.position, bulletTransform.rotation);
        bullet.SetActive(true);
        
    }
}
