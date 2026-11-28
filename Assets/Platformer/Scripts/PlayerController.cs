using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    /// <summary>
    /// The hero. Run/jump physics with acceleration, skidding, variable jump height,
    /// coyote time and jump buffering. Small and big forms.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        // Horizontal movement (units per second, units per second squared)
        const float WalkSpeed = 6f;
        const float RunSpeed = 9.5f;
        const float GroundAccel = 22f;
        const float GroundDecel = 26f;
        const float SkidDecel = 45f;
        const float AirAccel = 18f;
        const float AirDecel = 6f;

        // Vertical movement
        const float JumpVelocity = 19.5f;
        const float JumpRunBonus = 0.15f;   // extra jump velocity per unit of horizontal speed
        const float GravityHold = 40f;      // rising while jump is held
        const float GravityRelease = 110f;  // rising after jump was released
        const float GravityFall = 70f;
        const float MaxFallSpeed = 20f;
        const float CoyoteTime = 0.08f;
        const float JumpBufferTime = 0.12f;
        const float StompBounce = 12f;
        const float InvulnerableTime = 2f;

        static readonly Vector2 SmallSize = new Vector2(0.7f, 0.9f);
        static readonly Vector2 BigSize = new Vector2(0.7f, 1.8f);

        public bool IsBig { get; private set; }
        public bool IsDead { get; private set; }

        Rigidbody2D rb;
        BoxCollider2D col;
        SpriteRenderer sr;

        float inputX;
        bool runHeld, jumpHeld;
        float jumpBuffer, coyote, invulnerable, animTimer;
        bool grounded, jumping, autoWalk, inGoal;
        int facing = 1;
        int stompChain;
        Vector2 prevPos;
        readonly List<Block> headHits = new List<Block>();
        readonly Collider2D[] overlapBuffer = new Collider2D[8];

        public static PlayerController Create(Transform parent, Vector3 feet, bool big)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = feet;
            go.layer = Layers.Player;

            var p = go.AddComponent<PlayerController>();
            p.sr = go.AddComponent<SpriteRenderer>();
            p.sr.sortingOrder = 5;
            p.col = go.AddComponent<BoxCollider2D>();
            p.col.edgeRadius = 0.04f;
            p.col.sharedMaterial = new PhysicsMaterial2D("Frictionless") { friction = 0f, bounciness = 0f };
            p.rb = go.AddComponent<Rigidbody2D>();
            p.rb.freezeRotation = true;
            p.rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            p.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            p.rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
            p.SetBig(big);
            p.prevPos = feet;
            return p;
        }

        void SetBig(bool big)
        {
            IsBig = big;
            Vector2 size = big ? BigSize : SmallSize;
            // edgeRadius pads the box, so shrink the core box by it.
            col.size = size - Vector2.one * (col.edgeRadius * 2f);
            col.offset = new Vector2(0, size.y * 0.5f);
            UpdateSprite();
        }

        // ------------------------------------------------------------------ input

        void Update()
        {
            if (IsDead) return;
            bool canControl = !inGoal && GameManager.Instance != null && GameManager.Instance.State == GameState.Playing && Time.timeScale > 0;
            if (canControl)
            {
                inputX = Input.GetAxisRaw("Horizontal");
                runHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ||
                          Input.GetKey(KeyCode.X) || Input.GetKey(KeyCode.J) || Input.GetButton("Fire3");
                jumpHeld = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.K) ||
                           Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) || Input.GetButton("Jump");
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.K) ||
                    Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetButtonDown("Jump"))
                    jumpBuffer = JumpBufferTime;
            }
            else
            {
                inputX = autoWalk ? 1f : 0f;
                runHeld = false;
                jumpHeld = false;
            }

            if (invulnerable > 0)
            {
                invulnerable -= Time.deltaTime;
                sr.enabled = invulnerable <= 0 || Mathf.FloorToInt(invulnerable * 20f) % 2 == 0;
            }

            UpdateSprite();
        }

        // ------------------------------------------------------------------ physics

        void FixedUpdate()
        {
            if (IsDead || !rb.simulated) return;
            float dt = Time.fixedDeltaTime;

            ProcessHeadHits();

            grounded = CheckGrounded();
            if (grounded)
            {
                coyote = CoyoteTime;
                jumping = false;
                stompChain = 0;
            }
            else coyote -= dt;
            jumpBuffer -= dt;

            // horizontal
            float vx = rb.velocity.x;
            float target = inputX * (runHeld ? RunSpeed : WalkSpeed);
            float accel;
            if (grounded)
            {
                if (inputX != 0 && Mathf.Abs(vx) > 0.1f && Mathf.Sign(inputX) != Mathf.Sign(vx)) accel = SkidDecel;
                else accel = inputX != 0 ? GroundAccel : GroundDecel;
            }
            else accel = inputX != 0 ? AirAccel : AirDecel;
            vx = Mathf.MoveTowards(vx, target, accel * dt);
            if (inputX != 0 && (grounded || Mathf.Abs(vx) < 0.1f)) facing = inputX > 0 ? 1 : -1;

            // vertical
            float vy = rb.velocity.y;
            if (jumpBuffer > 0 && coyote > 0)
            {
                vy = JumpVelocity + Mathf.Abs(vx) * JumpRunBonus;
                jumping = true;
                grounded = false;
                coyote = 0;
                jumpBuffer = 0;
                Sfx.Play("jump", 0.6f);
            }
            float g = vy > 0 ? (jumping && jumpHeld ? GravityHold : GravityRelease) : GravityFall;
            rb.gravityScale = g / Mathf.Abs(Physics2D.gravity.y);
            vy = Mathf.Max(vy, -MaxFallSpeed);

            // keep inside the camera's left edge and the level's right edge
            var gm = GameManager.Instance;
            float minX = CameraFollow.LeftEdge + col.size.x * 0.5f;
            float maxX = gm != null ? gm.LevelWidth - 0.5f - col.size.x * 0.5f : float.MaxValue;
            Vector2 pos = rb.position;
            if (pos.x < minX) { pos.x = minX; if (vx < 0) vx = 0; rb.position = pos; }
            if (pos.x > maxX) { pos.x = maxX; if (vx > 0) vx = 0; rb.position = pos; }

            rb.velocity = new Vector2(vx, vy);

            CheckOverlaps();

            if (rb.position.y < -2f) Die();
            prevPos = rb.position;
        }

        bool CheckGrounded()
        {
            if (rb.velocity.y > 0.1f) return false;
            Bounds b = col.bounds;
            var hit = Physics2D.BoxCast(new Vector2(b.center.x, b.min.y + 0.1f), new Vector2(b.size.x * 0.9f, 0.1f),
                0f, Vector2.down, 0.1f, Layers.GroundMask);
            return hit.collider != null;
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (IsDead) return;
            var block = collision.collider.GetComponent<Block>();
            if (block == null) return;
            for (int i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y < -0.5f)
                {
                    headHits.Add(block);
                    return;
                }
            }
        }

        /// <summary>When the head touches several blocks at once, only the one most overhead is hit.</summary>
        void ProcessHeadHits()
        {
            if (headHits.Count == 0) return;
            Block best = null;
            float bestDist = float.MaxValue;
            foreach (var b in headHits)
            {
                if (b == null) continue;
                float d = Mathf.Abs(b.transform.position.x - rb.position.x);
                if (d < bestDist) { bestDist = d; best = b; }
            }
            headHits.Clear();
            if (best != null)
            {
                best.Hit(this);
                if (rb.velocity.y > 0) rb.velocity = new Vector2(rb.velocity.x, 0);
            }
        }

        void CheckOverlaps()
        {
            Bounds b = col.bounds;
            int n = Physics2D.OverlapBoxNonAlloc(b.center, b.size, 0f, overlapBuffer, Layers.EnemyMask | Layers.ItemMask);
            for (int i = 0; i < n; i++)
            {
                var c = overlapBuffer[i];
                if (c == null) continue;

                var enemy = c.GetComponent<Enemy>();
                if (enemy != null) { HandleEnemy(enemy); if (IsDead) return; continue; }

                var coin = c.GetComponent<Coin>();
                if (coin != null) { coin.Collect(); continue; }

                var power = c.GetComponent<PowerUp>();
                if (power != null) { power.Collect(this); continue; }

                var goal = c.GetComponent<GoalFlag>();
                if (goal != null && goal.TryReach()) StartCoroutine(GoalRoutine(goal));
            }
        }

        void HandleEnemy(Enemy enemy)
        {
            if (enemy.IsDead || inGoal) return;
            Bounds e = enemy.Bounds;
            bool fromAbove = rb.velocity.y <= 0.5f && prevPos.y >= e.center.y;

            if (fromAbove && enemy.Stompable)
            {
                enemy.Stomp();
                int[] chain = { 100, 200, 400, 500, 800, 1000, 2000, 4000, 5000, 8000 };
                var gm = GameManager.Instance;
                if (stompChain < chain.Length) gm?.AddScore(chain[stompChain], enemy.transform.position);
                else gm?.AddLife(enemy.transform.position);
                stompChain++;
                jumping = jumpHeld;
                rb.velocity = new Vector2(rb.velocity.x, jumpHeld ? JumpVelocity * 0.9f : StompBounce);
                return;
            }
            if (invulnerable <= 0) TakeDamage();
        }

        // ------------------------------------------------------------------ state changes

        public void PowerUp()
        {
            if (IsBig) return;
            Sfx.Play("powerup");
            SetBig(true);
        }

        void TakeDamage()
        {
            if (IsBig)
            {
                Sfx.Play("shrink");
                SetBig(false);
                invulnerable = InvulnerableTime;
            }
            else Die();
        }

        public void Die()
        {
            if (IsDead) return;
            IsDead = true;
            bool fellInPit = rb.position.y < 0f;
            if (IsBig) SetBig(false);
            rb.velocity = Vector2.zero;
            rb.simulated = false;
            col.enabled = false;
            sr.enabled = true;
            sr.sprite = SpriteFactory.Hero(false, 0);
            sr.flipY = true;
            GameManager.Instance?.PlayerDied();
            StartCoroutine(DeathRoutine(fellInPit));
        }

        IEnumerator DeathRoutine(bool fellInPit)
        {
            if (fellInPit) yield break;
            yield return new WaitForSeconds(0.5f);
            float vy = 16f;
            while (transform.position.y > -6f)
            {
                vy -= 45f * Time.deltaTime;
                transform.position += new Vector3(0, vy * Time.deltaTime, 0);
                yield return null;
            }
        }

        IEnumerator GoalRoutine(GoalFlag goal)
        {
            inGoal = true;
            var gm = GameManager.Instance;
            gm?.GoalReached(goal.ScoreForHeight(rb.position.y), rb.position);

            rb.simulated = false;
            facing = 1;
            transform.position = new Vector3(goal.transform.position.x - 0.4f, transform.position.y, 0);
            StartCoroutine(goal.LowerFlag());
            while (transform.position.y > goal.BaseY)
            {
                transform.position += Vector3.down * 9f * Time.deltaTime;
                yield return null;
            }
            transform.position = new Vector3(transform.position.x, goal.BaseY, 0);
            yield return new WaitForSeconds(0.4f);

            transform.position = new Vector3(goal.transform.position.x + 0.6f, goal.BaseY, 0);
            rb.position = transform.position;
            rb.velocity = Vector2.zero;
            rb.simulated = true;
            autoWalk = true;
            yield return new WaitForSeconds(2.2f);
            sr.enabled = false;
            autoWalk = false;
            gm?.WalkOffFinished();
        }

        // ------------------------------------------------------------------ visuals

        void UpdateSprite()
        {
            if (IsDead || sr == null || rb == null) return;
            int frame;
            if (!grounded || !rb.simulated) frame = 3;
            else if (Mathf.Abs(rb.velocity.x) > 0.2f)
            {
                animTimer += Time.deltaTime * Mathf.Lerp(6f, 16f, Mathf.Abs(rb.velocity.x) / RunSpeed);
                frame = 1 + (Mathf.FloorToInt(animTimer) % 2);
            }
            else frame = 0;
            sr.sprite = SpriteFactory.Hero(IsBig, frame);
            sr.flipX = facing < 0;
        }
    }
}
