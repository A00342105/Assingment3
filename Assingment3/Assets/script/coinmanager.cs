using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class coinmanager : MonoBehaviour
{

    public int coincount;
    public TextMeshProUGUI cointext;
    public GameObject door;
    public GameObject door1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        cointext.text = "Coin Count: "+coincount.ToString();
        if(coincount == 13)
        {
            Destroy(door);
            Destroy(door1);
        }
    }
}
