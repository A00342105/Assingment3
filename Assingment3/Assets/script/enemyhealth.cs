using UnityEngine;

public class enemyhealth : MonoBehaviour
{

    private Animator anim;
    public float health;
    public float currenthealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currenthealth = health;
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(health < currenthealth)
        {
            currenthealth = health;
            Debug.Log("enemy is dead");
        }

        if(health <= 0)
        {
            anim.SetTrigger("death");
            Debug.Log("dead");
            Destroy(gameObject);
        }
    }
}
