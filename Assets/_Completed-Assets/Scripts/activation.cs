using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class activation : MonoBehaviour
{
    public float damage = 0.5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player")) //ta tanks exoun tag players
        {
            transform.GetComponent<Animator>().Play("Spike");       //paikse animation
            TankHealth enemy = other.transform.GetComponent<TankHealth>();
            enemy.TakeDamage(damage);       //damage=.5f damage
        }
    }
}
