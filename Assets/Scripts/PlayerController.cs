using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tofools
{
    public class PlayerController : MonoBehaviour
    {
        public int Lives { get; private set; }

        Rigidbody2D rb;
        SpriteRenderer sr, slash;
        Transform visual;
        Sprite idle, jumpSprite;
        Sprite[] run;
        BoxCollider2D col;

        int jumpsUsed, facing = 1;
        float coyote, jumpBuffer, attackTimer, attackCd, invuln, hurtLock, animT;
        bool grounded, spinning;
        Vector2 respawn;
        readonly HashSet<Enemy> hitThisSwing = new HashSet<Enemy>();

        public static PlayerController Create(Vector2 spawn)
        {
            var go = new GameObject("Player");
            go.transform.position = spawn;
            var p = go.AddComponent<PlayerController>();
            p.Setup(spawn);
            return p;
        }

        void Setup(Vector2 spawn)
        {
            respawn = spawn;
            Lives = Config.LivesPerLevel;

            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = Config.GravityScale;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

            col = gameObject.AddComponent<BoxCollider2D>();
            col.size = new Vector2(Config.PlayerColW, Config.PlayerColH);
            col.offset = new Vector2(0f, Config.PlayerColOffsetY);
            col.edgeRadius = 0.04f;
            col.sharedMaterial = LevelBuilder.NoFriction;

            sr = ArtLibrary.MakeSprite(transform, "tofu_idle", Config.PlayerCanvas, 4, "Visual");
            visual = sr.transform;
            idle = ArtLibrary.GetOrFallback("tofu_idle");
            jumpSprite = ArtLibrary.Get("tofu_jump");          // optional: add tofu_jump.png
            if (jumpSprite == null) jumpSprite = idle;
            run = ArtLibrary.GetFrames("tofu_run");            // tofu_run_0, tofu_run_1, ...

            slash = ArtLibrary.MakeSprite(transform, "slash", 1.2f, 5, "Slash");
            slash.enabled = false;
        }

        public void SetRespawn(Vector2 p) { respawn = p; }

        void Update()
        {
            if (GameManager.State != GameState.Playing) return;
            float dt = Time.deltaTime;

            float inputX = 0f;
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) inputX -= 1f;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) inputX += 1f;
            bool jumpDown = Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
            bool jumpUp = Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W);
            bool attackDown = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);

            invuln -= dt; hurtLock -= dt; attackCd -= dt; coyote -= dt; jumpBuffer -= dt;
            if (jumpDown) jumpBuffer = Config.JumpBuffer;

            grounded = CheckGround();
            Vector2 v = rb.velocity;
            if (grounded && v.y <= 0.1f) { jumpsUsed = 0; coyote = Config.CoyoteTime; }

            if (hurtLock <= 0f)
            {
                v.x = inputX * Config.MoveSpeed;
                if (inputX != 0f) facing = inputX > 0f ? 1 : -1;
            }

            // Jump + double jump (spin)
            if (jumpBuffer > 0f && hurtLock <= 0f)
            {
                if (coyote > 0f)
                {
                    v.y = Config.JumpVelocity; jumpsUsed = 1; coyote = 0f; jumpBuffer = 0f;
                }
                else
                {
                    if (jumpsUsed == 0) jumpsUsed = 1;
                    if (jumpsUsed < 2)
                    {
                        v.y = Config.JumpVelocity; jumpsUsed = 2; jumpBuffer = 0f;
                        if (!spinning) StartCoroutine(Spin());
                    }
                }
            }
            if (jumpUp && v.y > 0f) v.y *= 0.5f;   // short hop if you tap
            rb.velocity = v;

            // Attack (space or mouse click)
            if (attackDown && attackCd <= 0f && hurtLock <= 0f)
            {
                attackCd = Config.AttackCooldown;
                attackTimer = Config.AttackDuration;
                hitThisSwing.Clear();
            }
            if (attackTimer > 0f)
            {
                attackTimer -= dt;
                slash.enabled = true;
                slash.flipX = facing < 0;
                slash.transform.localPosition = new Vector3(0.9f * facing, 0f, 0f);
                DoHits();
            }
            else slash.enabled = false;

            // Animation
            sr.flipX = facing < 0;
            if (!grounded) { sr.sprite = jumpSprite; animT = 0f; }
            else if (Mathf.Abs(inputX) > 0.1f && hurtLock <= 0f && run.Length > 0)
            {
                animT += dt * Config.RunFps;
                sr.sprite = run[(int)animT % run.Length];
            }
            else { sr.sprite = idle; animT = 0f; }

            sr.enabled = invuln <= 0f || Mathf.Repeat(Time.time * 12f, 1f) < 0.5f;

            if (transform.position.y < Config.VoidY) FellInVoid();
        }

        bool CheckGround()
        {
            Vector2 c = (Vector2)transform.position + col.offset - new Vector2(0f, Config.PlayerColH / 2f + 0.06f);
            var hits = Physics2D.OverlapBoxAll(c, new Vector2(Config.PlayerColW * 0.9f, 0.1f), 0f);
            foreach (var h in hits) if (h.GetComponent<Solid>() != null) return true;
            return false;
        }

        void DoHits()
        {
            Vector2 c = (Vector2)transform.position + new Vector2(0.85f * facing, 0f);
            foreach (var h in Physics2D.OverlapBoxAll(c, new Vector2(1.4f, 1.1f), 0f))
            {
                var e = h.GetComponent<Enemy>();
                if (e != null && !e.Dead && hitThisSwing.Add(e)) e.Die();
            }
        }

        IEnumerator Spin()
        {
            spinning = true;
            float d = 0.35f, e = 0f;
            while (e < d)
            {
                e += Time.deltaTime;
                visual.localRotation = Quaternion.Euler(0, 0, -360f * facing * (e / d));
                yield return null;
            }
            visual.localRotation = Quaternion.identity;
            spinning = false;
        }

        public void Hurt(Vector2 from)
        {
            if (invuln > 0f || GameManager.State != GameState.Playing) return;
            Lives--;
            GameManager.Instance.OnLivesChanged();
            if (Lives <= 0) { GameManager.Instance.GameOver(); return; }
            invuln = Config.InvulnTime;
            hurtLock = 0.25f;
            float dir = transform.position.x >= from.x ? 1f : -1f;
            rb.velocity = new Vector2(dir * 6f, 8f);
        }

        void FellInVoid()
        {
            Lives--;
            GameManager.Instance.OnLivesChanged();
            if (Lives <= 0) { GameManager.Instance.GameOver(); return; }
            transform.position = respawn;
            rb.velocity = Vector2.zero;
            invuln = Config.InvulnTime;
            GameManager.Instance.OnPlayerRespawned();
        }
    }
}
