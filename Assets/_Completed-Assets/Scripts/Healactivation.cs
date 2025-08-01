using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Healactivation : MonoBehaviour
{
    public float heal = 100f;
    public float cooldownTime = 2;
    public float nexttimePlay = 0;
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
        {   if (Time.time > nexttimePlay)
            {
                transform.GetComponent<Animator>().Play("Heal");   //paikse animation
                TankHealth friend = other.transform.GetComponent<TankHealth>();
                friend.HealDamage(heal);       //damage=full health
                nexttimePlay = Time.time + cooldownTime;        //cooldown gia na min healarei sinexeia
            }
        }
    }
}
