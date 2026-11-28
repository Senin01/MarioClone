using UnityEngine;

namespace Platformer
{
    public enum EnemyKind
    {
        /// <summary>Walks back and forth; can be stomped.</summary>
        Beetle,
        /// <summary>Spiky back: stomping it hurts. Defeat it by bumping the block it stands on.</summary>
        Thornback,
    }

    public class Enemy : MonoBehaviour
    {
        const float Speed = 2f;

        public EnemyKind Kind { get; private set; }
        public bool IsDead { get; private set; }
        public bool Stompable => Kind == EnemyKind.Beetle;
        public Bounds Bounds => col.bounds;

        Rigidbody2D rb;
        BoxCollider2D col;
        SpriteRenderer sr;
        float dir = -1f;
        bool awake;
        float animTimer;
        int frame;
        readonly RaycastHit2D[] hits = new RaycastHit2D[4];
        ContactFilter2D wallFilter;

        public static Enemy Create(Transform parent, Vector3 feet, EnemyKind kind)
        {
            var go = new GameObject(kind.ToString());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = feet;
            go.layer = Layers.Enemy;

            var e = go.AddComponent<Enemy>();
            e.Kind = kind;
            e.sr = go.AddComponent<SpriteRenderer>();
            e.sr.sortingOrder = 2;
            e.col = go.AddComponent<BoxCollider2D>();
            e.col.size = new Vector2(0.85f, 0.8f);
            e.col.offset = new Vector2(0, 0.4f);
            e.col.edgeRadius = 0.04f;
            e.rb = go.AddComponent<Rigidbody2D>();
            e.rb.freezeRotation = true;
            e.rb.gravityScale = 4f;
            e.rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            e.rb.simulated = false; // sleeps until the camera reaches it
            e.wallFilter = new ContactFilter2D { useTriggers = false };
            e.wallFilter.SetLayerMask(Layers.GroundMask | Layers.EnemyMask);
            e.UpdateSprite();
            return e;
        }

        void Update()
        {
            if (IsDead || !awake) return;
            animTimer += Time.deltaTime;
            if (animTimer > 0.2f)
            {
                animTimer = 0;
                frame ^= 1;
                UpdateSprite();
            }
        }

        void UpdateSprite()
        {
            if (Kind == EnemyKind.Beetle)
                sr.sprite = SpriteFactory.Get("beetle" + frame, frame == 0 ? Art.BeetleWalk1 : Art.BeetleWalk2, SpriteFactory.BottomCenter);
            else
                sr.sprite = SpriteFactory.Get("thorn" + frame, frame == 0 ? Art.ThornbackWalk1 : Art.ThornbackWalk2, SpriteFactory.BottomCenter);
            sr.flipX = Kind == EnemyKind.Thornback && dir < 0; // thornback art faces right; beetle is symmetric
        }

        void FixedUpdate()
        {
            if (IsDead) return;
            if (!awake)
            {
                if (CameraFollow.RightEdge > transform.position.x - 1f)
                {
                    awake = true;
                    rb.simulated = true;
                }
                return;
            }

            int n = rb.Cast(new Vector2(dir, 0), wallFilter, hits, 0.05f);
            for (int i = 0; i < n; i++)
            {
                if (hits[i].normal.x * dir < -0.5f)
                {
                    dir = -dir;
                    UpdateSprite();
                    break;
                }
            }
            rb.velocity = new Vector2(dir * Speed, Mathf.Max(rb.velocity.y, -15f));

            if (transform.position.y < -3f || transform.position.x < CameraFollow.LeftEdge - 6f)
                Destroy(gameObject);
        }

        /// <summary>Squashed by the player landing on it.</summary>
        public void Stomp()
        {
            if (IsDead) return;
            IsDead = true;
            Sfx.Play("stomp");
            sr.sprite = SpriteFactory.Get("beetle_flat", Art.BeetleSquashed, SpriteFactory.BottomCenter);
            col.enabled = false;
            rb.simulated = false;
            Destroy(gameObject, 0.5f);
        }

        /// <summary>Knocked off the screen (bumped from below).</summary>
        public void Knockout(float fromX)
        {
            if (IsDead) return;
            IsDead = true;
            Sfx.Play("stomp");
            GameManager.Instance?.AddScore(100, transform.position);
            col.enabled = false;
            rb.simulated = true;
            rb.velocity = new Vector2(transform.position.x >= fromX ? 2f : -2f, 12f);
            sr.flipY = true;
            sr.sortingOrder = 6;
            Destroy(gameObject, 3f);
        }
    }
}
