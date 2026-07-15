using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collector : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI countText;
    private int countFruits= 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other )
    {
   if (other.gameObject.tag == "Fruit")
        {
            countFruits++;
            countText.text = "FRUITS : " + countFruits;
            Destroy(other.gameObject);
        }
    }
}
