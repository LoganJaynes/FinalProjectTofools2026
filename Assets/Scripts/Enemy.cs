using System.Collections;
using UnityEngine;
namespace Tofools
{
    /// <summary>Walker (patrols a platform) or Flyer (floats side to side). Hurts the player; dies to the attack.</summary>
    public class Enemy : MonoBehaviour
    {
        public bool Dead { get; private set; }
        bool fly; float x0, x1, baseX, baseY, range, t, speed = 2f; int dir = 1;
        Rigidbody2D rb; SpriteRenderer sr; Collider2D col;

        public static Enemy Create(Transform parent, Level.Foe f)
        {
            var go = new GameObject(f.fly ? "Flyer" : "Walker");
            go.transform.SetParent(parent, false);
            float cy = f.fly ? f.y : f.y + Config.EnemyCanvas / 2f;
            go.transform.position = new Vector3(f.x, cy, 0f);
            var e = go.AddComponent<Enemy>();
            e.fly = f.fly; e.baseX = f.x; e.baseY = cy; e.range = f.a; e.x0 = f.a; e.x1 = f.b;

            e.rb = go.AddComponent<Rigidbody2D>();
            e.rb.bodyType = RigidbodyType2D.Kinematic;
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.7f, 0.7f);
            box.offset = f.fly ? Vector2.zero : new Vector2(0f, -0.15f);
            e.col = box;
            e.sr = ArtLibrary.MakeSprite(go.transform, f.fly ? "enemy_fly" : "enemy_walk", Config.EnemyCanvas, 2, "Visual");
            return e;
        }

        void FixedUpdate()
        {
            if (Dead) return;
            t += Time.fixedDeltaTime;
            Vector2 p = rb.position;
            if (fly)
            {
                p.x = baseX + Mathf.Sin(t * 1.5f) * range;
                p.y = baseY + Mathf.Sin(t * 3f) * 0.4f;
                dir = Mathf.Cos(t * 1.5f) >= 0 ? 1 : -1;
            }
            else
            {
                p.x += dir * speed * Time.fixedDeltaTime;
                if (p.x >= x1) { p.x = x1; dir = -1; }
                if (p.x <= x0) { p.x = x0; dir = 1; }
            }
            rb.MovePosition(p);
            sr.flipX = dir > 0;   // assumes your art faces LEFT; flip this if it faces right
        }

        void OnTriggerStay2D(Collider2D o)
        {
            if (Dead) return;
            var p = o.GetComponent<PlayerController>();
            if (p != null) p.Hurt(transform.position);
        }

        public void Die()
        {
            if (Dead) return;
            Dead = true;
            col.enabled = false;
            StartCoroutine(DieRoutine());
        }

        IEnumerator DieRoutine()
        {
            float d = 0.4f, e = 0f;
            Vector3 start = transform.position;
            while (e < d)
            {
                e += Time.deltaTime;
                float k = e / d;
                transform.position = start + Vector3.up * (Mathf.Sin(k * Mathf.PI) * 0.8f);
                transform.Rotate(0, 0, 720f * Time.deltaTime);
                sr.color = new Color(1, 1, 1, 1f - k);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
