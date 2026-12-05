using Unity.Cinemachine;
using UnityEngine;

public class keymanager : MonoBehaviour
{
    [SerializeField] GameObject player;

    public bool ispickedup;
    private Vector2 vel;
    public float smoothtime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (ispickedup)
        {
            
            transform.position = Vector2.SmoothDamp(transform.position, player.transform.position, ref vel, smoothtime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !ispickedup)
        {
            ispickedup = true;
        }
    }
}
