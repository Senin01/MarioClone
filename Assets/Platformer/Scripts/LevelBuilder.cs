using UnityEngine;

namespace Platformer
{
    public class LevelInfo
    {
        public int Width;
        public int Height;
        public Vector2 PlayerSpawn;
        public PlayerController Player;
    }

    /// <summary>Builds a playable level from a <see cref="LevelDef"/> text map.</summary>
    public static class LevelBuilder
    {
        public static LevelInfo Build(LevelDef def, int levelIndex, Transform root, bool playerBig)
        {
            var info = new LevelInfo { Width = def.Width, Height = def.Height, PlayerSpawn = new Vector2(3, 1.5f) };

            var terrain = new GameObject("Terrain").transform;
            terrain.SetParent(root, false);

            for (int y = 0; y < def.Height; y++)
            {
                int runStart = -1;
                for (int x = 0; x <= def.Width; x++)
                {
                    char c = x < def.Width ? def.At(x, y) : '.';
                    bool solid = IsStatic(c);

                    // Merge horizontal runs of static tiles into one collider to avoid snagging on seams.
                    if (solid && runStart < 0) runStart = x;
                    if (!solid && runStart >= 0)
                    {
                        AddRunCollider(terrain, runStart, x - 1, y);
                        runStart = -1;
                    }

                    if (x >= def.Width) continue;
                    var cell = new Vector3(x, y, 0);
                    var feet = new Vector3(x, y - 0.5f, 0);
                    switch (c)
                    {
                        case '#':
                            bool grassy = !IsStatic(def.At(x, y + 1));
                            AddTileSprite(terrain, cell, grassy ? "grass" : "dirt", grassy ? Art.GrassTile : Art.DirtTile);
                            break;
                        case 'H':
                            AddTileSprite(terrain, cell, "stone", Art.StoneTile);
                            break;
                        case 'B': Block.Create(root, cell, BlockType.Brick); break;
                        case '?': Block.Create(root, cell, BlockType.CoinBox); break;
                        case 'P': Block.Create(root, cell, BlockType.PowerBox); break;
                        case 'M': Block.Create(root, cell, BlockType.MultiCoin); break;
                        case 'C': Coin.Create(root, cell); break;
                        case 'E': Enemy.Create(root, feet, EnemyKind.Beetle); break;
                        case 'S': Enemy.Create(root, feet, EnemyKind.Thornback); break;
                        case 'G': GoalFlag.Create(root, feet); break;
                        case 'b': AddDecor(root, "bush", Art.Bush, feet + new Vector3(-0.5f, 0, 0), -8); break;
                        case '@': info.PlayerSpawn = feet; break;
                    }
                }
            }

            AddClouds(root, def, levelIndex);

            info.Player = PlayerController.Create(root, info.PlayerSpawn, playerBig);
            return info;
        }

        static bool IsStatic(char c) => c == '#' || c == 'H';

        static void AddRunCollider(Transform parent, int x0, int x1, int y)
        {
            var go = new GameObject($"Solid {x0}-{x1},{y}");
            go.transform.SetParent(parent, false);
            go.layer = Layers.Ground;
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(x1 - x0 + 1, 1);
            box.offset = new Vector2((x0 + x1) * 0.5f, y);
        }

        static void AddTileSprite(Transform parent, Vector3 pos, string key, string[] art)
        {
            var go = new GameObject(key);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Tile(key, art);
        }

        static void AddDecor(Transform parent, string key, string[] art, Vector3 pos, int order)
        {
            var go = new GameObject(key);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Get(key, art, SpriteFactory.BottomLeft);
            sr.sortingOrder = order;
        }

        static void AddClouds(Transform root, LevelDef def, int seed)
        {
            var rng = new System.Random(1234 + seed * 97);
            for (float x = 4; x < def.Width; x += 9 + (float)rng.NextDouble() * 10)
            {
                float y = 9.5f + (float)rng.NextDouble() * 3.5f;
                AddDecor(root, "cloud", Art.Cloud, new Vector3(x, y, 0), -10);
            }
        }
    }
}
