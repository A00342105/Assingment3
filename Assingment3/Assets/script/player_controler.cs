using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(touchingdirections))]
public class player_controler : MonoBehaviour
{
    public float walkspeed = 5f;
    public float runspeed = 8f;
    public coinmanager cm;
    Vector2 moveInput;
    public GameObject attackpoint;
    public float radius;
    public playeraudiocontroller playeraudio;
    public AudioSource coinsaudio;
    public LayerMask Enemy;

    public float damage;
    touchingdirections touchingdirections;

    public float currentmovespeed { get
        {
            if(ismoving && !touchingdirections.isonwall)
            {
                if(isrunning)
                {
                    return runspeed;
                } else
                {
                    return walkspeed;
                }
            } else
            {
                return 0;
            }
        } }


    [SerializeField]
    private bool _ismoving = false;
    public bool ismoving { get
        {
            return _ismoving;
        }
        private set
        {

            _ismoving = value;
            animator.SetBool(animationstring.walk, value);
            
            if (playeraudio != null)
            {
                playeraudio.playerwalkingaudio(true);
            }
        }
    }
    [SerializeField]
    private bool _isrunning = false;

   public bool isrunning
    {
        get
        {
            return _isrunning;
        }
        set
        {
            _isrunning = value;
            animator.SetBool(animationstring.run, value);

            if (playeraudio != null)
            {
                playeraudio.playerwalkingaudio(true);
            }

        }
    }

    public bool _isfacingright = true;

    public bool isfacingright { get { return _isfacingright; } private set {
           if(_isfacingright != value)
            {
              
                Vector3 localScale = transform.localScale;

                localScale.x = value ? Mathf.Abs(localScale.x) : -Mathf.Abs(localScale.x);
                transform.localScale = localScale;
            }

            _isfacingright = value;

        }
    }

    Rigidbody2D rb;
    Animator animator;
    public float jumpimpulse = 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        touchingdirections = GetComponent<touchingdirections>();
    }
  
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * currentmovespeed, rb.linearVelocity.y);

        animator.SetFloat(animationstring.yvelocity, rb.linearVelocity.y);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        ismoving = moveInput != Vector2.zero;

        setfacingdirection(moveInput);
    }

    private void setfacingdirection(Vector2 moveInput)
    {
        if(moveInput.x > 0)
        {
            isfacingright = true;
        }
        else if (moveInput.x < 0 )
        {
            isfacingright = false;
        }
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isrunning = true;
        }
        else if (context.canceled) 
        {
            isrunning = false;
        }
    }

    public void onJump(InputAction.CallbackContext context)
    {
        if(context.started && touchingdirections.isgrounded)
        {
            animator.SetTrigger(animationstring.jump);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpimpulse);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("coin"))
        {
            Destroy(other.gameObject);
            cm.coincount++;

            coinsaudio.clip = other.GetComponent<audio>().audiofile;
            coinsaudio.Play();
        }
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            animator.SetTrigger("attack");
        }
    }



    public void attack()
    {

        if (playeraudio != null)
        {
            playeraudio.playattackaudio();
        }
        Collider2D[] enemy = Physics2D.OverlapCircleAll(attackpoint.transform.position, radius, Enemy);
        foreach (Collider2D enemygameobject in enemy)
        {
            Debug.Log("hit enemy");
            enemygameobject.GetComponent<enemyhealth>().health -= damage;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackpoint.transform.position, radius);
    }
}
