using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    /// <summary>
    /// All pixel art for the game, authored as text. Each character maps to a palette colour,
    /// '.' is transparent. Rows are listed top to bottom. Every sprite is 16 px per world unit.
    /// </summary>
    public static class Art
    {
        public static readonly Dictionary<char, Color32> Palette = new Dictionary<char, Color32>
        {
            { 'k', Hex(0x1b1b2f) }, // outline
            { 'w', Hex(0xffffff) }, // white
            { 'h', Hex(0x2a9d8f) }, // hood
            { 'H', Hex(0x1d6f65) }, // hood shade
            { 's', Hex(0xf4c99b) }, // skin
            { 'o', Hex(0xf4a261) }, // scarf
            { 'O', Hex(0xe76f51) }, // scarf shade
            { 't', Hex(0x6a4c93) }, // tunic
            { 'p', Hex(0x2b2d42) }, // trousers
            { 'b', Hex(0x7f4f24) }, // boots
            { 'm', Hex(0xb15ae8) }, // beetle shell
            { 'M', Hex(0x6b21a8) }, // beetle shade
            { 'y', Hex(0xffd60a) }, // gold
            { 'Y', Hex(0xc98a00) }, // gold shade
            { 'g', Hex(0x57cc57) }, // grass
            { 'G', Hex(0x2d8a3e) }, // grass shade
            { 'd', Hex(0xb8743c) }, // dirt
            { 'D', Hex(0x7a4a22) }, // dirt shade
            { 'e', Hex(0xd9a066) }, // pebble
            { 'q', Hex(0x6474c0) }, // stone brick
            { 'Q', Hex(0x2f3a6b) }, // mortar
            { 'l', Hex(0x9aa6ea) }, // brick highlight
            { 'n', Hex(0x9c6f54) }, // spent block
            { 'N', Hex(0x5d4037) }, // spent block shade
            { 'a', Hex(0xa3a3a3) }, // stone
            { 'A', Hex(0x5c5c5c) }, // stone shade
            { 'r', Hex(0xe63946) }, // berry
            { 'R', Hex(0x9d0208) }, // berry shade
            { 'v', Hex(0x40916c) }, // thornback body
            { 'V', Hex(0x1b4332) }, // thornback shade
            { 'c', Hex(0xf7fbff) }, // cloud
            { 'C', Hex(0xc8d6f0) }, // cloud shade
            { 'x', Hex(0xd0d0d0) }, // pole
        };

        static Color32 Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

        // ---------------------------------------------------------------- hero (small, 16x16)

        public static readonly string[] HeroSmallTop =
        {
            ".....kkkkkk.....",
            "....khhhhhhkk...",
            "...khhhhhhhhhk..",
            "..khhhhhssssssk.",
            "..khhhhsssskssk.",
            "..khhhssssskssk.",
            "...khhsssssssk..",
            "....kooooooook..",
            "...kOOoottttk...",
            "..ksktttttttksk.",
            "..ksktttttttksk.",
        };

        public static readonly string[][] HeroSmallLegs =
        {
            new[] // stand
            {
                "....kppppppk....",
                "....kppkkppk....",
                "....kppk.kppk...",
                "...kbbbk.kbbbk..",
                "...kkkkk.kkkkk..",
            },
            new[] // walk 1
            {
                "....kppppppk....",
                "...kpppkkpppk...",
                "..kpppk..kpppk..",
                ".kbbbk....kbbbk.",
                ".kkkkk....kkkkk.",
            },
            new[] // walk 2
            {
                "....kppppppk....",
                ".....kppppk.....",
                ".....kppppk.....",
                "....kbbbbbbk....",
                "....kkkkkkkk....",
            },
            new[] // jump
            {
                "....kppppppkk...",
                "...kpppkkppbbk..",
                "..kpppk..kbbbk..",
                ".kbbbk....kkk...",
                ".kkkk...........",
            },
        };

        // ---------------------------------------------------------------- hero (big, 16x32)

        public static readonly string[] HeroBigTop =
        {
            ".....kkkkkk.....",
            "....khhhhhhkk...",
            "...khhhhhhhhhk..",
            "..khhhhhhhhhhhk.",
            "..khhhhhsssssk..",
            "..khhhhssssssk..",
            "..khhhsssskssk..",
            "..khhhsssskssk..",
            "..khhhsssssssk..",
            "...khhssssssk...",
            "....kksssskk....",
            "...kooooooooook.",
            "..kOOoooooooook.",
            "..kOOkttttttkk..",
            ".kssktttttttksk.",
            ".kssktttttttksk.",
            ".kssktttttttksk.",
            ".kssktttttttksk.",
            "..kkkbbbbbbbkkk.",
            "...ktttttttttk..",
        };

        public static readonly string[][] HeroBigLegs =
        {
            new[] // stand
            {
                "...kpppppppppk..",
                "...kpppppppppk..",
                "...kppppkppppk..",
                "...kpppk.kpppk..",
                "...kpppk.kpppk..",
                "...kpppk.kpppk..",
                "...kpppk.kpppk..",
                "...kpppk.kpppk..",
                "..kbbbbk.kbbbbk.",
                "..kbbbbk.kbbbbk.",
                "..kbbbbk.kbbbbk.",
                "..kkkkkk.kkkkkk.",
            },
            new[] // walk 1
            {
                "...kpppppppppk..",
                "...kpppppppppk..",
                "..kppppkkppppk..",
                "..kpppk..kpppk..",
                ".kpppk....kpppk.",
                ".kpppk....kpppk.",
                "kpppk......kppk.",
                "kpppk......kppk.",
                "kbbbbk.....kbbbk",
                "kbbbbk.....kbbbk",
                "kbbbbk.....kbbbk",
                "kkkkkk.....kkkkk",
            },
            new[] // walk 2
            {
                "...kpppppppppk..",
                "....kpppppppk...",
                "....kpppppppk...",
                ".....kppppppk...",
                ".....kppppppk...",
                ".....kppppppk...",
                ".....kppppppk...",
                ".....kppppppk...",
                "....kbbbbbbbbk..",
                "....kbbbbbbbbk..",
                "....kbbbbbbbbk..",
                "....kkkkkkkkkk..",
            },
            new[] // jump
            {
                "...kpppppppppkk.",
                "...kpppppppppbbk",
                "..kppppkkpppbbbk",
                "..kpppk..kpbbbbk",
                ".kpppk....kkkkk.",
                ".kpppk..........",
                "kpppk...........",
                "kbbbbk..........",
                "kbbbbk..........",
                "kbbbbk..........",
                "kkkkkk..........",
                "................",
            },
        };

        // ---------------------------------------------------------------- enemies

        public static readonly string[] BeetleWalk1 =
        {
            "................",
            "................",
            ".....kkkkkk.....",
            "...kkmmmmmmkk...",
            "..kmmwwmmmmmmk..",
            ".kmmwwmmmmmmmmk.",
            ".kmmmmmmmmmmmmk.",
            "kMMkkkkkkkkkkMMk",
            "kMkyykMMMMkyykMk",
            "kMkykkMMMMkkykMk",
            "kMMkkMMMMMMkkMMk",
            ".kMMMMMMMMMMMMk.",
            "..kkkkkkkkkkkk..",
            "..kk..kk..kk....",
            ".kk..kk..kk.....",
            ".k...k...k......",
        };

        public static readonly string[] BeetleWalk2 =
        {
            "................",
            "................",
            ".....kkkkkk.....",
            "...kkmmmmmmkk...",
            "..kmmwwmmmmmmk..",
            ".kmmwwmmmmmmmmk.",
            ".kmmmmmmmmmmmmk.",
            "kMMkkkkkkkkkkMMk",
            "kMkyykMMMMkyykMk",
            "kMkykkMMMMkkykMk",
            "kMMkkMMMMMMkkMMk",
            ".kMMMMMMMMMMMMk.",
            "..kkkkkkkkkkkk..",
            "....kk..kk..kk..",
            ".....kk..kk..kk.",
            "......k...k...k.",
        };

        public static readonly string[] BeetleSquashed =
        {
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            "...kkkkkkkkkk...",
            ".kkmmwwmmmmmmkk.",
            "kMMkkkkkkkkkkMMk",
            "kMkykkMMMMkkykMk",
            ".kMMMMMMMMMMMMk.",
            "..kkkkkkkkkkkk..",
        };

        public static readonly string[] ThornbackWalk1 =
        {
            "................",
            "...k...k...k....",
            "..kwk.kwk.kwk...",
            "..kak.kak.kak...",
            ".kkvkkkvkkkvkk..",
            "kvvvvvvvvvvvvvk.",
            "kvvvvvvvvvvkkvvk",
            "kvvvvvvvvvkwykvk",
            "kVvvvvvvvvkkkvvk",
            "kVVvvvvvvvvvvvvk",
            "kVVVvvvvvvvvvvk.",
            ".kVVVVVVVVVVVk..",
            "..kkkkkkkkkkkk..",
            "...kk..kk..kk...",
            "..kk..kk..kk....",
            "..k...k...k.....",
        };

        public static readonly string[] ThornbackWalk2 =
        {
            "................",
            "...k...k...k....",
            "..kwk.kwk.kwk...",
            "..kak.kak.kak...",
            ".kkvkkkvkkkvkk..",
            "kvvvvvvvvvvvvvk.",
            "kvvvvvvvvvvkkvvk",
            "kvvvvvvvvvkwykvk",
            "kVvvvvvvvvkkkvvk",
            "kVVvvvvvvvvvvvvk",
            "kVVVvvvvvvvvvvk.",
            ".kVVVVVVVVVVVk..",
            "..kkkkkkkkkkkk..",
            "....kk..kk..kk..",
            ".....kk..kk..kk.",
            "......k...k...k.",
        };

        // ---------------------------------------------------------------- tiles

        public static readonly string[] GrassTile =
        {
            "gggggggggggggggg",
            "ggGggggggGgggggg",
            "gGdGggGggdGgggGg",
            "GddDGGdGGddGGGdG",
            "dddddddddddddddd",
            "dddeddddddddDddd",
            "ddddddDddddddddd",
            "ddddddddddeddddd",
            "dDdddddddddddddd",
            "dddddddddddddDdd",
            "ddddeddddddddddd",
            "dddddddddDdddddd",
            "ddDdddddddddddDd",
            "dddddddeddddddde",
            "dddddddddddddddd",
            "dddddDdddddddddd",
        };

        public static readonly string[] DirtTile =
        {
            "dddddddddddddddd",
            "dddeddddddddDddd",
            "ddddddDddddddddd",
            "ddddddddddeddddd",
            "dDdddddddddddddd",
            "dddddddddddddDdd",
            "ddddeddddddddddd",
            "dddddddddDdddddd",
            "ddDdddddddddddDd",
            "dddddddeddddddde",
            "dddddddddddddddd",
            "dddddDdddddddddd",
            "dddddddddddeDddd",
            "ddeddddddddddddd",
            "ddddddddDddddddd",
            "dddddddddddddddd",
        };

        public static readonly string[] BrickTile =
        {
            "llllllllllllllll",
            "lqqqqqqQlqqqqqqQ",
            "lqqqqqqQlqqqqqqQ",
            "QQQQQQQQQQQQQQQQ",
            "lllQlllllllQllll",
            "qqqQlqqqqqqQlqqq",
            "qqqQlqqqqqqQlqqq",
            "QQQQQQQQQQQQQQQQ",
            "llllllllllllllll",
            "lqqqqqqQlqqqqqqQ",
            "lqqqqqqQlqqqqqqQ",
            "QQQQQQQQQQQQQQQQ",
            "lllQlllllllQllll",
            "qqqQlqqqqqqQlqqq",
            "qqqQlqqqqqqQlqqq",
            "QQQQQQQQQQQQQQQQ",
        };

        public static readonly string[] BonusTile =
        {
            "kkkkkkkkkkkkkkkk",
            "kwyyyyyyyyyyyyYk",
            "kyykyyyyyyyykyYk",
            "kyyyyyyywyyyyyYk",
            "kyyyyyyywyyyyyYk",
            "kyyyyyywwwyyyyYk",
            "kyywwwwwwwwwyyYk",
            "kyyywwwwwwwyyyYk",
            "kyyyywwwwwyyyyYk",
            "kyyyywwYwwyyyyYk",
            "kyyywwYyYwwyyyYk",
            "kyyywYyyyYwyyyYk",
            "kyyyyyyyyyyyyyYk",
            "kyykyyyyyyyykyYk",
            "kYYYYYYYYYYYYYYk",
            "kkkkkkkkkkkkkkkk",
        };

        public static readonly string[] SpentTile =
        {
            "kkkkkkkkkkkkkkkk",
            "knnnnnnnnnnnnnNk",
            "knNnnnnnnnnnNnNk",
            "knnnnnnnnnnnnnNk",
            "knnnnnnnnnnnnnNk",
            "knnnnnnnnnnnnnNk",
            "knnnnnnnnnnnnnNk",
            "knnnnnnnnnnnnnNk",
            "knnnnnnnnnnnnnNk",
            "knnnnnnnnnnnnnNk",
            "knnnnnnnnnnnnnNk",
            "knnnnnnnnnnnnnNk",
            "knnnnnnnnnnnnnNk",
            "knNnnnnnnnnnNnNk",
            "kNNNNNNNNNNNNNNk",
            "kkkkkkkkkkkkkkkk",
        };

        public static readonly string[] StoneTile =
        {
            "wwwwwwwwwwwwwwwA",
            "waaaaaaaaaaaaaAA",
            "waaaaaaaaaaaaAAA",
            "waawaaaaaaaaaAAA",
            "waaaaaaaaaaaaAAA",
            "waaaaaaaaaaaaAAA",
            "waaaaaaaaaaaaAAA",
            "waaaaaaaaaawaAAA",
            "waaaaaaaaaaaaAAA",
            "waaaaaaaaaaaaAAA",
            "waaaawaaaaaaaAAA",
            "waaaaaaaaaaaaAAA",
            "waaaaaaaaaaaaAAA",
            "waAAAAAAAAAAAAAA",
            "wAAAAAAAAAAAAAAA",
            "AAAAAAAAAAAAAAAA",
        };

        // ---------------------------------------------------------------- items

        public static readonly string[] Coin =
        {
            "................",
            "......kkkk......",
            ".....kyyyyk.....",
            "....kywwyyYk....",
            "....kywyyyYk....",
            "...kywyykyyYk...",
            "...kywykYkyYk...",
            "...kyyykYkyYk...",
            "...kyyykYkyYk...",
            "...kyyykYkyYk...",
            "...kyyyykyyYk...",
            "....kyyyyyYk....",
            "....kyyyyYYk....",
            ".....kYYYYk.....",
            "......kkkk......",
            "................",
        };

        public static readonly string[] Berry =
        {
            "................",
            ".......kk.......",
            "......kGk.kkk...",
            "......kGkkggGk..",
            ".....kkGkgggk...",
            "....krrkkkkk....",
            "...krwwrrrrrk...",
            "..krwwrrrrrrRk..",
            "..krwrrrrrrrRk..",
            "..krrrrrrrrrRk..",
            "..krrrrrrrrRRk..",
            "..krrrrrrrRRRk..",
            "...krrrrRRRRk...",
            "....kRRRRRRk....",
            ".....kkkkkk.....",
            "................",
        };

        public static readonly string[] FlagPole =
        {
            "......kxxk......",
        };

        public static readonly string[] FlagTop =
        {
            "................",
            "................",
            "................",
            "................",
            "................",
            "......kkkk......",
            ".....kyyyyk.....",
            "....kywyyyYk....",
            "....kyyyyyYk....",
            "....kyyyyYYk....",
            ".....kYYYYk.....",
            "......kkkk......",
            "......kxxk......",
            "......kxxk......",
            "......kxxk......",
            "......kxxk......",
        };

        public static readonly string[] Pennant =
        {
            "kkkkkkkkkkkkkkk.",
            "kggggggggggggk..",
            "kgggwwwgggggk...",
            "kggwwwwwgggk....",
            "kggwwwwwggk.....",
            "kgggwwwggk......",
            "kGgggggGk.......",
            "kGGGGGGk........",
            "kGGGGGk.........",
            "kGGGGk..........",
            "kGGGk...........",
            "kGGk............",
            "kGk.............",
            "kk..............",
            "................",
            "................",
        };

        public static readonly string[] Cloud =
        {
            "................................",
            "................................",
            "............kkkkk...............",
            "..........kkccccckk.............",
            ".........kccccccccck..kkkk......",
            "........kccccccccccckkccccCk....",
            "...kkkk.kcccccccccccccccccck....",
            "..kcccckccccccccccccccccccccck..",
            ".kccccccccccccccccccccccccccck..",
            ".kcccccccccccccccccccccccccccck.",
            "kccccccccccccccccccccccccccccck.",
            "kcccCcccccccccccccccccccCccccck.",
            ".kcCCCCcccccCCCccccccccCCCCcck..",
            "..kCCCCCCCCCCCCCCCCCCCCCCCCCk...",
            "...kkkkkkkkkkkkkkkkkkkkkkkkk....",
            "................................",
        };

        public static readonly string[] Bush =
        {
            "................................",
            "................................",
            "................................",
            "................................",
            "................................",
            "................................",
            "...........kkkkk......kkkk......",
            ".........kkgggggkk..kkggggkk....",
            "........kggggwgggggkggggwgggk...",
            "...kkkk.kgggwggggggggggwggggk...",
            "..kggggkgggggggggggggggggggggk..",
            ".kggwgggggggggggggggggggggGggk..",
            ".kgggggggggGggggggggggGgGGgggk..",
            "kggggGgggGGGGgggggggGGGGGGGgggk.",
            "kgGGGGGGGGGGGGGGGGGGGGGGGGGGGGk.",
            "kGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGk",
        };

        /// <summary>Stacks sprite parts vertically (top part first).</summary>
        public static string[] Stack(string[] top, string[] bottom)
        {
            var rows = new string[top.Length + bottom.Length];
            top.CopyTo(rows, 0);
            bottom.CopyTo(rows, top.Length);
            return rows;
        }
    }
}
