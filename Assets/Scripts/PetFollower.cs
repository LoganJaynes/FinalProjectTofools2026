using System.Collections.Generic;
using UnityEngine;

namespace Tofools
{
    /// <summary>
    /// A little pet that copies where the player was a moment ago (Config.PetDelay),
    /// so it always runs slightly behind and out of sync.
    /// </summary>
    public class PetFollower : MonoBehaviour
    {
        struct Sample { public float t; public Vector3 p; }

        Transform target;
        readonly List<Sample> hist = new List<Sample>();
        SpriteRenderer sr;
        Sprite idle; Sprite[] run;
        float animT; Vector3 last;

        public static PetFollower Create(Transform target)
        {
            var go = new GameObject("Pet");
            var p = go.AddComponent<PetFollower>();
            p.target = target;
            p.sr = ArtLibrary.MakeSprite(go.transform, "pet", Config.PetCanvas, 3, "Visual");
            p.idle = ArtLibrary.GetOrFallback("pet");
            p.run = ArtLibrary.GetFrames("pet_run");   // optional: pet_run_0, pet_run_1 ...
            go.transform.position = target.position + new Vector3(-0.8f, -0.2f, 0f);
            p.last = go.transform.position;
            return p;
        }

        public void Snap(Vector3 playerPos)
        {
            hist.Clear();
            transform.position = playerPos + new Vector3(-0.8f, -0.2f, 0f);
            last = transform.position;
        }

        void LateUpdate()
        {
            if (target == null || Time.deltaTime <= 0f) return;
            float now = Time.time;
            hist.Add(new Sample { t = now, p = target.position });
            while (hist.Count > 2 && hist[1].t < now - Config.PetDelay) hist.RemoveAt(0);

            Vector3 goal = SampleAt(now - Config.PetDelay) + new Vector3(0f, -(Config.PlayerCanvas - Config.PetCanvas) / 2f + 0.1f, 0f);
            Vector3 pos = Vector3.Lerp(transform.position, goal, 1f - Mathf.Exp(-12f * Time.deltaTime));

            float speed = Mathf.Abs(pos.x - last.x) / Time.deltaTime;
            if (speed > 0.5f)
            {
                sr.flipX = pos.x < last.x;
                animT += Time.deltaTime * 12f;
                if (run.Length > 0) sr.sprite = run[(int)animT % run.Length]; else pos.y += Mathf.Abs(Mathf.Sin(animT)) * 0.12f;
            }
            else { sr.sprite = idle; animT = 0f; }

            last = pos;
            transform.position = pos;
        }

        Vector3 SampleAt(float t)
        {
            if (hist.Count == 0) return transform.position;
            if (t <= hist[0].t) return hist[0].p;
            for (int i = 1; i < hist.Count; i++)
            {
                if (hist[i].t >= t)
                {
                    float k = Mathf.InverseLerp(hist[i - 1].t, hist[i].t, t);
                    return Vector3.Lerp(hist[i - 1].p, hist[i].p, k);
                }
            }
            return hist[hist.Count - 1].p;
        }
    }
}
