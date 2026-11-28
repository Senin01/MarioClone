using System.Collections;
using UnityEngine;

namespace Platformer
{
    /// <summary>A coin floating in the level.</summary>
    public class Coin : MonoBehaviour
    {
        bool collected;

        public static Coin Create(Transform parent, Vector3 pos)
        {
            var go = new GameObject("Coin");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.layer = Layers.Item;
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.6f, 0.85f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Tile("coin", Art.Coin);
            sr.sortingOrder = 1;
            return go.AddComponent<Coin>();
        }

        void Update()
        {
            // gentle shimmer
            float s = 0.75f + 0.25f * Mathf.Abs(Mathf.Cos(Time.time * 3f + transform.position.x));
            transform.localScale = new Vector3(s, 1, 1);
        }

        public void Collect()
        {
            if (collected) return;
            collected = true;
            Sfx.Play("coin");
            var gm = GameManager.Instance;
            if (gm != null)
            {
                gm.AddCoin();
                gm.AddScore(200, transform.position, false);
            }
            Destroy(gameObject);
        }
    }

    /// <summary>The Sun Berry: rises out of a block, slides along the ground, makes the player big.</summary>
    public class PowerUp : MonoBehaviour
    {
        const float Speed = 3f;

        Rigidbody2D rb;
        BoxCollider2D col;
        float dir = 1f;
        bool emerged;
        bool collected;
        readonly RaycastHit2D[] hits = new RaycastHit2D[4];
        ContactFilter2D wallFilter;

        public static void Spawn(Transform parent, Vector3 blockPos)
        {
            var go = new GameObject("SunBerry");
            go.transform.SetParent(parent, false);
            go.transform.position = blockPos;
            go.layer = Layers.Item;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Tile("berry", Art.Berry);
            sr.sortingOrder = -1; // emerges from behind the block
            go.AddComponent<PowerUp>();
        }

        void Start()
        {
            wallFilter = new ContactFilter2D { useTriggers = false };
            wallFilter.SetLayerMask(Layers.GroundMask);
            StartCoroutine(Emerge());
        }

        IEnumerator Emerge()
        {
            Vector3 start = transform.position;
            const float duration = 0.8f;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                transform.position = start + Vector3.up * (t / duration);
                yield return null;
            }
            transform.position = start + Vector3.up;
            GetComponent<SpriteRenderer>().sortingOrder = 2;

            col = gameObject.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.8f, 0.8f);
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;
            rb.gravityScale = 3f;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            emerged = true;
        }

        void FixedUpdate()
        {
            if (!emerged) return;
            int n = rb.Cast(new Vector2(dir, 0), wallFilter, hits, 0.05f);
            for (int i = 0; i < n; i++)
                if (hits[i].normal.x * dir < -0.5f) { dir = -dir; break; }
            rb.velocity = new Vector2(dir * Speed, Mathf.Max(rb.velocity.y, -15f));
            if (transform.position.y < -3) Destroy(gameObject);
        }

        public void Collect(PlayerController player)
        {
            if (collected) return;
            collected = true;
            player.PowerUp();
            GameManager.Instance?.AddScore(1000, transform.position);
            Destroy(gameObject);
        }
    }

    /// <summary>End-of-level flag. Touching the pole finishes the level; higher is worth more.</summary>
    public class GoalFlag : MonoBehaviour
    {
        public const int PoleHeight = 10;

        public float BaseY { get; private set; }
        Transform pennant;
        bool reached;

        public static GoalFlag Create(Transform parent, Vector3 feet)
        {
            var go = new GameObject("Goal");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = feet;
            go.layer = Layers.Item;
            var goal = go.AddComponent<GoalFlag>();
            goal.BaseY = feet.y;

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.3f, PoleHeight);
            col.offset = new Vector2(0, PoleHeight * 0.5f);

            // The pole is a 1px-tall sprite stretched vertically.
            var pole = new GameObject("Pole");
            pole.transform.SetParent(go.transform, false);
            var psr = pole.AddComponent<SpriteRenderer>();
            psr.sprite = SpriteFactory.Get("pole", Art.FlagPole, SpriteFactory.BottomCenter);
            pole.transform.localScale = new Vector3(1, (PoleHeight - 1) * 16, 1);
            psr.sortingOrder = 1;

            var top = new GameObject("Top");
            top.transform.SetParent(go.transform, false);
            top.transform.localPosition = new Vector3(0, PoleHeight - 1, 0);
            var tsr = top.AddComponent<SpriteRenderer>();
            tsr.sprite = SpriteFactory.Get("poletop", Art.FlagTop, SpriteFactory.BottomCenter);
            tsr.sortingOrder = 1;

            var flag = new GameObject("Pennant");
            flag.transform.SetParent(go.transform, false);
            flag.transform.localPosition = new Vector3(0.1f, PoleHeight - 2f, 0);
            var fsr = flag.AddComponent<SpriteRenderer>();
            fsr.sprite = SpriteFactory.Get("pennant", Art.Pennant, SpriteFactory.BottomLeft);
            fsr.sortingOrder = 1;
            goal.pennant = flag.transform;
            return goal;
        }

        public bool TryReach()
        {
            if (reached) return false;
            reached = true;
            return true;
        }

        public IEnumerator LowerFlag()
        {
            float target = BaseY + 0.5f;
            while (pennant.position.y > target)
            {
                pennant.position += Vector3.down * 9f * Time.deltaTime;
                yield return null;
            }
            pennant.position = new Vector3(pennant.position.x, target, 0);
        }

        /// <summary>Score for touching the pole at height y.</summary>
        public int ScoreForHeight(float y)
        {
            float h = Mathf.Clamp01((y - BaseY) / (PoleHeight - 1));
            if (h > 0.9f) return 5000;
            if (h > 0.65f) return 2000;
            if (h > 0.4f) return 800;
            if (h > 0.2f) return 400;
            return 100;
        }
    }
}
