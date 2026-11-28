using UnityEngine;

namespace Platformer
{
    /// <summary>A brick fragment that flies off and falls out of the world.</summary>
    public class Debris : MonoBehaviour
    {
        Vector2 velocity;
        float spin;

        public static void Spawn(Transform parent, Vector2 pos, Vector2 velocity)
        {
            var go = new GameObject("Debris");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.layer = Layers.Effect;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Debris();
            sr.sortingOrder = 6;
            var d = go.AddComponent<Debris>();
            d.velocity = velocity;
            d.spin = velocity.x > 0 ? -720 : 720;
        }

        void Update()
        {
            velocity.y -= 45f * Time.deltaTime;
            transform.position += (Vector3)(velocity * Time.deltaTime);
            transform.Rotate(0, 0, spin * Time.deltaTime);
            if (transform.position.y < -4) Destroy(gameObject);
        }
    }

    /// <summary>The coin that jumps out of a block.</summary>
    public class CoinPop : MonoBehaviour
    {
        float vy = 13f;
        float startY;

        public static void Spawn(Transform parent, Vector3 pos)
        {
            var go = new GameObject("CoinPop");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.layer = Layers.Effect;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Tile("coin", Art.Coin);
            sr.sortingOrder = 3;
            go.AddComponent<CoinPop>().startY = pos.y;
            Sfx.Play("coin");
            GameManager.Instance?.AddCoin();
        }

        void Update()
        {
            vy -= 50f * Time.deltaTime;
            transform.position += new Vector3(0, vy * Time.deltaTime, 0);
            transform.localScale = new Vector3(Mathf.Cos(Time.time * 20f), 1, 1);
            if (vy < 0 && transform.position.y < startY + 0.5f)
            {
                GameManager.Instance?.AddScore(200, transform.position);
                Destroy(gameObject);
            }
        }
    }
}
