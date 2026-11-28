using System.Collections;
using UnityEngine;

namespace Platformer
{
    public enum BlockType { Brick, CoinBox, PowerBox, MultiCoin, Spent }

    /// <summary>A block the player can hit from below.</summary>
    public class Block : MonoBehaviour
    {
        public BlockType Type { get; private set; }

        SpriteRenderer sr;
        Transform visual;
        int coinsLeft = 8;
        bool bumping;

        public static Block Create(Transform parent, Vector3 pos, BlockType type)
        {
            var go = new GameObject(type.ToString());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.layer = Layers.Ground;
            go.AddComponent<BoxCollider2D>().size = Vector2.one;

            var vis = new GameObject("Visual");
            vis.transform.SetParent(go.transform, false);
            var block = go.AddComponent<Block>();
            block.visual = vis.transform;
            block.sr = vis.AddComponent<SpriteRenderer>();
            block.SetType(type);
            return block;
        }

        void SetType(BlockType type)
        {
            Type = type;
            switch (type)
            {
                case BlockType.Brick:
                case BlockType.MultiCoin:
                    sr.sprite = SpriteFactory.Tile("brick", Art.BrickTile); break;
                case BlockType.CoinBox:
                case BlockType.PowerBox:
                    sr.sprite = SpriteFactory.Tile("bonus", Art.BonusTile); break;
                default:
                    sr.sprite = SpriteFactory.Tile("spent", Art.SpentTile); break;
            }
        }

        public void Hit(PlayerController player)
        {
            switch (Type)
            {
                case BlockType.Brick:
                    if (player.IsBig)
                    {
                        AffectThingsOnTop();
                        Break();
                        return;
                    }
                    Bump();
                    Sfx.Play("bump");
                    break;

                case BlockType.CoinBox:
                    CoinPop.Spawn(transform.parent, transform.position + Vector3.up);
                    SetType(BlockType.Spent);
                    Bump();
                    break;

                case BlockType.MultiCoin:
                    CoinPop.Spawn(transform.parent, transform.position + Vector3.up);
                    if (--coinsLeft <= 0) SetType(BlockType.Spent);
                    Bump();
                    break;

                case BlockType.PowerBox:
                    PowerUp.Spawn(transform.parent, transform.position);
                    Sfx.Play("sprout");
                    SetType(BlockType.Spent);
                    Bump();
                    break;

                default:
                    Sfx.Play("bump");
                    return;
            }
            AffectThingsOnTop();
        }

        /// <summary>Hitting a block defeats enemies standing on it and collects coins resting on it.</summary>
        void AffectThingsOnTop()
        {
            var hits = Physics2D.OverlapBoxAll(transform.position + new Vector3(0, 0.7f), new Vector2(0.9f, 0.5f), 0,
                Layers.EnemyMask | Layers.ItemMask);
            foreach (var h in hits)
            {
                var enemy = h.GetComponentInParent<Enemy>();
                if (enemy != null) { enemy.Knockout(transform.position.x); continue; }
                var coin = h.GetComponent<Coin>();
                if (coin != null) coin.Collect();
            }
        }

        void Bump()
        {
            if (!bumping) StartCoroutine(BumpRoutine());
        }

        IEnumerator BumpRoutine()
        {
            bumping = true;
            const float duration = 0.16f;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                visual.localPosition = new Vector3(0, Mathf.Sin(t / duration * Mathf.PI) * 0.3f, 0);
                yield return null;
            }
            visual.localPosition = Vector3.zero;
            bumping = false;
        }

        void Break()
        {
            Sfx.Play("break");
            GameManager.Instance?.AddScore(50, transform.position);
            Vector2[] velocities = { new Vector2(-3, 12), new Vector2(3, 12), new Vector2(-3, 8), new Vector2(3, 8) };
            Vector2[] offsets = { new Vector2(-0.25f, 0.25f), new Vector2(0.25f, 0.25f), new Vector2(-0.25f, -0.25f), new Vector2(0.25f, -0.25f) };
            for (int i = 0; i < 4; i++)
                Debris.Spawn(transform.parent, (Vector2)transform.position + offsets[i], velocities[i]);
            Destroy(gameObject);
        }
    }
}
