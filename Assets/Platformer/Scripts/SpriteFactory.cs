using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    /// <summary>Turns the text art in <see cref="Art"/> into cached, pixel-perfect sprites.</summary>
    public static class SpriteFactory
    {
        public const int PixelsPerUnit = 16;

        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        public static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
        public static readonly Vector2 BottomLeft = new Vector2(0f, 0f);

        public static Sprite Get(string key, string[] rows, Vector2 pivot)
        {
            if (Cache.TryGetValue(key, out var sprite) && sprite != null) return sprite;

            int h = rows.Length;
            int w = rows[0].Length;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = key,
            };
            var pixels = new Color32[w * h];
            var clear = new Color32(0, 0, 0, 0);
            for (int y = 0; y < h; y++)
            {
                string row = rows[h - 1 - y]; // textures are stored bottom-up
                for (int x = 0; x < w; x++)
                {
                    char c = x < row.Length ? row[x] : '.';
                    pixels[y * w + x] = Art.Palette.TryGetValue(c, out var col) ? col : clear;
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, true);

            sprite = Sprite.Create(tex, new Rect(0, 0, w, h), pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = key;
            Cache[key] = sprite;
            return sprite;
        }

        // Convenience accessors -------------------------------------------------------------

        public static Sprite Hero(bool big, int frame)
        {
            string key = (big ? "hero_big_" : "hero_small_") + frame;
            if (Cache.TryGetValue(key, out var s) && s != null) return s;
            string[] rows = big
                ? Art.Stack(Art.HeroBigTop, Art.HeroBigLegs[frame])
                : Art.Stack(Art.HeroSmallTop, Art.HeroSmallLegs[frame]);
            return Get(key, rows, BottomCenter);
        }

        public static Sprite Tile(string key, string[] rows) => Get(key, rows, Center);

        /// <summary>A small square piece of the brick tile, used for break debris.</summary>
        public static Sprite Debris()
        {
            const string key = "debris";
            if (Cache.TryGetValue(key, out var s) && s != null) return s;
            var rows = new string[6];
            for (int i = 0; i < 6; i++) rows[i] = Art.BrickTile[i + 1].Substring(1, 6);
            return Get(key, rows, Center);
        }

        /// <summary>A 1x1 white sprite, handy for overlays.</summary>
        public static Sprite Pixel() => Get("pixel", new[] { "w" }, Center);
    }
}
