using Unity.VisualScripting;
using UnityEngine;

public class CrusaderSword : MonoBehaviour
{
    public float damage = 20f;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Skeleton_Faction>())
        {
            var skeleton = collision.gameObject.GetComponent<Skeleton_Faction>();

            skeleton.GetComponent<Health>().TakeDamage(damage);
        }

        if (collision.gameObject.GetComponent<Crusader_Faction>())
        {
            var crusader = collision.gameObject.GetComponent<Crusader_Faction>();

            Physics.IgnoreCollision(this.GetComponent<Collider>(), crusader.GetComponent<Collider>(), true);
        }

        if (collision.gameObject.GetComponent<Crusader_Army>())
        {
            var crusaderArmy = collision.gameObject.GetComponent<Crusader_Army>();

            Physics.IgnoreCollision(this.GetComponent<Collider>(), crusaderArmy.GetComponent<Collider>(), true);
        }

    }
}
