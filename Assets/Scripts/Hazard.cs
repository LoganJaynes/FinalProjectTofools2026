using UnityEngine;
namespace Tofools
{
    /// <summary>Anything that hurts the player on touch (spikes).</summary>
    public class Hazard : MonoBehaviour
    {
        void OnTriggerStay2D(Collider2D o)
        {
            var p = o.GetComponent<PlayerController>();
            if (p != null) p.Hurt(transform.position);
        }
    }
}
