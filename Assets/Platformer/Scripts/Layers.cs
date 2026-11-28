using UnityEngine;

namespace Platformer
{
    /// <summary>
    /// Physics layers. Level geometry uses Default; the others are named in TagManager.asset.
    /// The player never physically collides with enemies or items: contact with those is
    /// resolved by overlap queries in <see cref="PlayerController"/>.
    /// </summary>
    public static class Layers
    {
        public const int Ground = 0;
        public const int Player = 8;
        public const int Enemy = 9;
        public const int Item = 10;
        public const int Effect = 11;

        public const int GroundMask = 1 << Ground;
        public const int EnemyMask = 1 << Enemy;
        public const int ItemMask = 1 << Item;

        public static void Configure()
        {
            for (int i = 0; i < 32; i++) Physics2D.IgnoreLayerCollision(Effect, i, true);
            Physics2D.IgnoreLayerCollision(Player, Enemy, true);
            Physics2D.IgnoreLayerCollision(Player, Item, true);
            Physics2D.IgnoreLayerCollision(Enemy, Item, true);
            Physics2D.IgnoreLayerCollision(Item, Item, true);
        }
    }
}
