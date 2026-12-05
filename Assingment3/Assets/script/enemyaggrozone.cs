using System.Runtime.CompilerServices;
using UnityEngine;

public class enemyaggrozone : MonoBehaviour
{

    public GameObject target;
    public GameObject enemy;
    public float movementspeed;

    private Rigidbody2D enemyrigidbody;
   private Vector2 calcdirection;
   private bool targetDetected;

    private Animator enemyanimator;
    private SpriteRenderer spriterender;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyrigidbody = enemy.GetComponent<Rigidbody2D>();
        enemyanimator = enemy.GetComponent<Animator>();
        spriterender = enemy.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (targetDetected)
        {
            enemyanimator.SetBool("walking", true);

            if (calcdirection.x < 0)
            {
                spriterender.flipX = true;
            }
            else
            {
                spriterender.flipX = false;
            }
        }
        else
        {
            enemyanimator.SetBool("walking", false);
        }
    }

    private void FixedUpdate()
    {
        if(targetDetected)
        {
            calcdirection = (target.transform.position - enemy.transform.position).normalized;
            enemyrigidbody.linearVelocity = calcdirection * movementspeed;
        }
        else
        {
            enemyrigidbody.linearVelocity = new Vector2(0, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.name.Equals(target.name))
        {
            Debug.Log("enter: " + collision.name);

            targetDetected = true;
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.name.Equals(target.name))
        {
            Debug.Log("exit: " + collision.name);

            targetDetected = false;
        }
    }
}
