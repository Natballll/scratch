using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockExplode : MonoBehaviour
{

    public GameObject deadPrefab;
    // Start is called before the first frame update

    void OnTriggerEnter(Collider other)
    {
        
        if(other.CompareTag("Player"))
        {
            ScoreManager.instance.AddPoint();

            transform.gameObject.SetActive(false);
            for(int i = 0; i < 17; i++){
                Instantiate(deadPrefab, transform.position, Quaternion.identity);
            }
        }
    }
}
