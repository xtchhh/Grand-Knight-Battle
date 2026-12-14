using Unity.VisualScripting;
using UnityEngine;

public class SkeletonSword : MonoBehaviour
{
    public float damage = 20f;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Crusader_Faction>())
        {
            var crusader = collision.gameObject.GetComponent<Crusader_Faction>();

            crusader.GetComponent<Health>().TakeDamage(damage);
        }

        if (collision.gameObject.GetComponent<Skeleton_Faction>())
        {
            var skeleton = collision.gameObject.GetComponent<Skeleton_Faction>();

            Physics.IgnoreCollision(this.GetComponent<Collider>(), skeleton.GetComponent<Collider>(), true);
        }

        if (collision.gameObject.GetComponent<Skeleton_Army>())
        {
            var skeletonArmy = collision.gameObject.GetComponent<Skeleton_Army>();

            Physics.IgnoreCollision(this.GetComponent<Collider>(), skeletonArmy.GetComponent<Collider>(), true);
        }
    }
}
