using UnityEngine;

public class touchingdirections : MonoBehaviour
{
    public ContactFilter2D castfilter;
    public float grounddistance = 0.05f;
    public float wallcheckdistance = 0.02f;
    public float ceilingdistance = 0.05f;
    BoxCollider2D touchingcol;
    Animator animtor;

    RaycastHit2D[] groundhit = new RaycastHit2D[5];
    RaycastHit2D[] walkhits = new RaycastHit2D[5];
    RaycastHit2D[] ceilingkhits = new RaycastHit2D[5];

    [SerializeField]
    private bool _isgrounded = true;

    public bool isgrounded { get {
            return _isgrounded;

        } private set {
            _isgrounded = value;
            animtor.SetBool(animationstring.isgrounded, value);
        } }

    [SerializeField]
    private bool _isonwall = true;

    public bool isonwall
    {
        get
        {
            return _isonwall;

        }
        private set
        {
            _isonwall = value;
            animtor.SetBool(animationstring.isonwall, value);
        }
    }

    [SerializeField]
    private bool _isonceiling = true;
    private Vector2 walcklchedirection => gameObject.transform.localScale.x > 0 ? Vector2.right : Vector2.left;

    public bool isonceiling
    {
        get
        {
            return _isonceiling;

        }
        private set
        {
            _isonceiling = value;
            animtor.SetBool(animationstring.isonceiling, value);
        }
    }

    private void Awake()
    {
        touchingcol = GetComponent<BoxCollider2D>();
        animtor = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       isgrounded = touchingcol.Cast(Vector2.down, castfilter, groundhit, grounddistance) > 0;
        isonwall = touchingcol.Cast(walcklchedirection, castfilter, walkhits, wallcheckdistance) > 0;
       isonceiling = touchingcol.Cast(Vector2.up, castfilter, ceilingkhits, ceilingdistance) > 0;
    }
}
