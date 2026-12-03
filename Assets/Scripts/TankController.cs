using UnityEngine;

public class TankController : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float revMultiplier;
    [SerializeField] private float turnRate;
    [SerializeField] private float muzzleOffset;
    [SerializeField] private float shotCooldown;
    [SerializeField] private bool trainingMode;
    [SerializeField] private bool playerControlled;
    [SerializeField] private GameObject explosionParticles;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private LayerMask walls;
    [SerializeField] private GameManager gameManager;

    private float throttle;
    private float turn;
    private float tankRotation;
    private float timeSinceShot;
    private float radius = 0.35f;
    private float wallOffset = 0.01f;
    private float moveDistance;
    private bool shot;
    private bool isDead;
    private Vector2 lookVector;
    private Vector2 moveVector;
    private Vector2 bulletPos;
    private RaycastHit2D rayHit;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Collider2D tankCollider;

    public void TankHit()
    {
        if (isDead)
        {
            return;
        }
        Debug.Log("Tank Hit");
        if (!trainingMode)
        {
            Instantiate(explosionParticles, transform.position, Quaternion.identity);
        }
        isDead = true;
        turn = 0;
        throttle = 0;
        shot = false;
        sprite.enabled = false;
        tankCollider.enabled = false;
        gameManager.TankHit(this, gameObject);
    }

    public void TankSpawn(Vector2 pos, float rot)
    {
        isDead = false;
        sprite.enabled = true;
        tankCollider.enabled = true;
        shot = false;
        timeSinceShot = 0;
        rb.position = pos;
        tankRotation = rot;
        rb.rotation = rot;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        tankCollider = GetComponent<Collider2D>();
        tankRotation = rb.rotation;
        timeSinceShot = shotCooldown;
    }

    void Update()
    {
        if (playerControlled && !isDead)
        {
            turn = Input.GetAxisRaw("Horizontal");
            throttle = Input.GetAxisRaw("Vertical");

            if (Input.GetKeyDown(KeyCode.Space))
            {
                shot = true;
            }
        }
    }

    void FixedUpdate()
    {
        tankRotation = tankRotation - turn * turnRate * Time.fixedDeltaTime;
        rb.MoveRotation(tankRotation);
        lookVector = new Vector2(Mathf.Cos(tankRotation * Mathf.Deg2Rad), Mathf.Sin(tankRotation * Mathf.Deg2Rad));
        moveDistance = speed * Time.fixedDeltaTime * throttle;

        rayHit = Physics2D.CircleCast(rb.position, radius, lookVector, moveDistance, walls);
        if (throttle > 0)
        {
            if (rayHit)
            {
                rb.MovePosition(rayHit.centroid + rayHit.normal * wallOffset);
            }
            else
            {
                moveVector = lookVector * moveDistance;
            }
        }
        else
        {
            if (rayHit)
            {
                rb.MovePosition(rayHit.centroid + rayHit.normal * wallOffset);
            }
            else
            {
                moveVector = lookVector * revMultiplier * moveDistance;
            }
        }

        if (!rayHit)
        {
            rb.MovePosition(rb.position + moveVector);
        }

        if (shot)
        {
            if (timeSinceShot >= shotCooldown)
            {
                bulletPos = rb.position + lookVector * muzzleOffset;
                GameObject bullet = Instantiate(bulletPrefab, bulletPos, Quaternion.identity);
                bullet.GetComponent<BulletController>().bulletInit(lookVector, gameManager);

                timeSinceShot = 0;
            }
            shot = false;
        }

        timeSinceShot = timeSinceShot + Time.fixedDeltaTime;
    }    
}
