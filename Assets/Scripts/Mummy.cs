using UnityEngine;
using UnityEngine.UI;

public class Mummy : Enemy
{
   private void OnTriggerEnter2D(Collider2D collision)
   {
    if(collision.CompareTag("Player"))
    {
     if(player != null)
     {
        player.TakeDamage(enterDamage);
     }   
    }
   }
   private void OnTriggerStay2D(Collider2D collision)
   {
    if(collision.CompareTag("Player"))
    {
        if(player !=null)
        {
            player.TakeDamage(stayDamage);
        }

    }
   }
}
