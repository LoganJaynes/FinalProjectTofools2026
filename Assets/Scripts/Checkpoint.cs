using UnityEngine;
namespace Tofools
{
    /// <summary>Touch it and you'll respawn here after falling in a pit.</summary>
    public class Checkpoint : MonoBehaviour
    {
        public SpriteRenderer sr;
        bool active;
        void Start() { if (sr != null) sr.color = new Color(0.6f, 0.6f, 0.6f, 1f); }
        void OnTriggerEnter2D(Collider2D o)
        {
            var p = o.GetComponent<PlayerController>();
            if (p == null || active) return;
            active = true;
            p.SetRespawn(new Vector2(transform.position.x, transform.position.y - Config.CheckpointHeight / 2f + Config.SpawnLift));
            if (sr != null) sr.color = Color.white;
        }
    }
}
