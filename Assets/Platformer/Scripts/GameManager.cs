using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public enum GameState { Title, Intro, Playing, Dying, LevelClear, GameOver, Victory }

    /// <summary>
    /// Owns the game flow (title, stage intro, play, death, stage clear, game over),
    /// score/coins/lives/timer, and draws the HUD with IMGUI.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        const int StartLives = 3;
        static readonly Color Sky = new Color32(0x7e, 0xc8, 0xe3, 0xff);

        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; }
        public int Score { get; private set; }
        public int Coins { get; private set; }
        public int Lives { get; private set; }
        public int LevelIndex { get; private set; }
        public float TimeLeft { get; private set; }
        public int LevelWidth => level != null ? level.Width : 0;

        Camera cam;
        CameraFollow cameraFollow;
        Transform levelRoot;
        LevelInfo level;
        float stateTimer;
        bool carryBig;
        bool paused;
        int highScore;

        struct Popup { public Vector3 Pos; public string Text; public float Age; }
        readonly List<Popup> popups = new List<Popup>();

        GUIStyle bigStyle, hudStyle, smallStyle;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Application.targetFrameRate = 60;
            Layers.Configure();
            Sfx.Init(gameObject);

            cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = camGo.AddComponent<Camera>();
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Sky;
            // (no ?? here: Unity's fake-null objects don't work with the null-coalescing operator)
            cameraFollow = cam.GetComponent<CameraFollow>();
            if (cameraFollow == null) cameraFollow = cam.gameObject.AddComponent<CameraFollow>();

            highScore = PlayerPrefs.GetInt("platformer_highscore", 0);
            ShowTitle();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // ------------------------------------------------------------------ flow

        void ShowTitle()
        {
            State = GameState.Title;
            LevelIndex = 0;
            BuildLevel(); // the first stage doubles as the title backdrop
            if (level.Player != null) level.Player.enabled = false;
        }

        void StartGame()
        {
            Score = 0;
            Coins = 0;
            Lives = StartLives;
            LevelIndex = 0;
            carryBig = false;
            Sfx.Play("start");
            ShowIntro();
        }

        void ShowIntro()
        {
            ClearLevel();
            State = GameState.Intro;
            stateTimer = 2.5f;
            cam.backgroundColor = Color.black;
        }

        void BeginLevel()
        {
            BuildLevel();
            TimeLeft = LevelData.Levels[LevelIndex].Time;
            State = GameState.Playing;
        }

        void BuildLevel()
        {
            ClearLevel();
            cam.backgroundColor = Sky;
            levelRoot = new GameObject("Level").transform;
            level = LevelBuilder.Build(LevelData.Levels[LevelIndex], LevelIndex, levelRoot, carryBig);
            cameraFollow.Setup(level.Player.transform, level.Width);
        }

        void ClearLevel()
        {
            popups.Clear();
            cameraFollow.Clear();
            if (levelRoot != null) Destroy(levelRoot.gameObject);
            levelRoot = null;
            level = null;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            switch (State)
            {
                case GameState.Title:
                    if (StartPressed()) StartGame();
                    break;

                case GameState.Intro:
                    stateTimer -= dt;
                    if (stateTimer <= 0) BeginLevel();
                    break;

                case GameState.Playing:
                    if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Return))
                    {
                        paused = !paused;
                        Time.timeScale = paused ? 0f : 1f;
                        Sfx.Play("pause");
                    }
                    if (!paused)
                    {
                        TimeLeft -= Time.deltaTime;
                        if (TimeLeft <= 0)
                        {
                            TimeLeft = 0;
                            level.Player.Die();
                        }
                    }
                    break;

                case GameState.Dying:
                    stateTimer -= dt;
                    if (stateTimer <= 0)
                    {
                        Lives--;
                        if (Lives <= 0)
                        {
                            ClearLevel();
                            cam.backgroundColor = Color.black;
                            State = GameState.GameOver;
                            stateTimer = 4f;
                            SaveHighScore();
                        }
                        else ShowIntro();
                    }
                    break;

                case GameState.GameOver:
                    stateTimer -= dt;
                    if (stateTimer <= 0 || (stateTimer < 3f && StartPressed())) ShowTitle();
                    break;

                case GameState.Victory:
                    stateTimer -= dt;
                    if (stateTimer <= 0 && StartPressed()) ShowTitle();
                    break;
            }

            for (int i = popups.Count - 1; i >= 0; i--)
            {
                var p = popups[i];
                p.Age += Time.deltaTime;
                if (p.Age > 0.9f) popups.RemoveAt(i);
                else popups[i] = p;
            }
        }

        static bool StartPressed() =>
            Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetButtonDown("Submit") || Input.GetButtonDown("Jump");

        // ------------------------------------------------------------------ events from gameplay

        public void AddScore(int amount, Vector3 worldPos, bool popup = true)
        {
            Score += amount;
            if (popup) popups.Add(new Popup { Pos = worldPos, Text = amount.ToString() });
        }

        public void AddCoin()
        {
            Coins++;
            if (Coins >= 100)
            {
                Coins -= 100;
                Lives++;
                Sfx.Play("oneup");
            }
        }

        public void AddLife(Vector3 worldPos)
        {
            Lives++;
            Sfx.Play("oneup");
            popups.Add(new Popup { Pos = worldPos, Text = "1UP" });
        }

        public void PlayerDied()
        {
            if (State != GameState.Playing) return;
            State = GameState.Dying;
            stateTimer = 3.2f;
            carryBig = false;
            if (paused) { paused = false; Time.timeScale = 1f; }
            Sfx.Play("die");
        }

        public void GoalReached(int flagScore, Vector3 worldPos)
        {
            if (State != GameState.Playing) return;
            State = GameState.LevelClear;
            AddScore(flagScore, worldPos);
            Sfx.Play("clear");
        }

        public void WalkOffFinished()
        {
            StartCoroutine(TallyAndAdvance());
        }

        IEnumerator TallyAndAdvance()
        {
            int tick = 0;
            while (TimeLeft >= 1f)
            {
                int step = Mathf.Min(3, Mathf.FloorToInt(TimeLeft));
                TimeLeft -= step;
                Score += 50 * step;
                if (tick++ % 3 == 0) Sfx.Play("tick");
                yield return new WaitForSeconds(0.016f);
            }
            TimeLeft = 0;
            yield return new WaitForSeconds(1.2f);

            carryBig = level != null && level.Player != null && level.Player.IsBig;
            LevelIndex++;
            if (LevelIndex >= LevelData.Levels.Length)
            {
                ClearLevel();
                cam.backgroundColor = Color.black;
                State = GameState.Victory;
                stateTimer = 1.5f;
                SaveHighScore();
            }
            else ShowIntro();
        }

        void SaveHighScore()
        {
            if (Score <= highScore) return;
            highScore = Score;
            PlayerPrefs.SetInt("platformer_highscore", highScore);
            PlayerPrefs.Save();
        }

        // ------------------------------------------------------------------ HUD

        void EnsureStyles()
        {
            int unit = Mathf.Max(10, Screen.height / 28);
            if (hudStyle != null && hudStyle.fontSize == unit) return;
            hudStyle = new GUIStyle(GUI.skin.label) { fontSize = unit, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperCenter };
            hudStyle.normal.textColor = Color.white;
            bigStyle = new GUIStyle(hudStyle) { fontSize = unit * 2, alignment = TextAnchor.MiddleCenter };
            smallStyle = new GUIStyle(hudStyle) { fontSize = Mathf.RoundToInt(unit * 0.75f), alignment = TextAnchor.MiddleCenter };
        }

        void OnGUI()
        {
            EnsureStyles();
            float w = Screen.width, h = Screen.height;
            int unit = hudStyle.fontSize;

            // world-space score popups
            if (cam != null)
            {
                foreach (var p in popups)
                {
                    Vector3 sp = cam.WorldToScreenPoint(p.Pos + Vector3.up * (0.8f + p.Age * 1.6f));
                    Shadowed(new Rect(sp.x - 100, h - sp.y - unit, 200, unit * 1.5f), p.Text, smallStyle);
                }
            }

            // top bar
            if (State != GameState.Title)
            {
                float colW = w / 5f;
                float y = unit * 0.5f;
                Shadowed(new Rect(0, y, colW, unit * 3), "SCORE\n" + Score.ToString("000000"), hudStyle);
                Shadowed(new Rect(colW, y, colW, unit * 3), "COINS\n" + "x" + Coins.ToString("00"), hudStyle);
                Shadowed(new Rect(colW * 2, y, colW, unit * 3), "STAGE\n" + (LevelIndex + 1), hudStyle);
                string time = State == GameState.Playing || State == GameState.LevelClear || State == GameState.Dying
                    ? Mathf.CeilToInt(TimeLeft).ToString("000") : "";
                Shadowed(new Rect(colW * 3, y, colW, unit * 3), "TIME\n" + time, hudStyle);
                Shadowed(new Rect(colW * 4, y, colW, unit * 3), "LIVES\n" + Mathf.Max(Lives, 0), hudStyle);
            }

            Rect center = new Rect(0, 0, w, h);
            switch (State)
            {
                case GameState.Title:
                    Dim(0.35f);
                    Shadowed(new Rect(0, h * 0.18f, w, unit * 3), "PIP'S QUEST", bigStyle);
                    Shadowed(new Rect(0, h * 0.32f, w, unit * 2), "a tiny platforming adventure", smallStyle);
                    if (Mathf.FloorToInt(Time.unscaledTime * 2f) % 2 == 0)
                        Shadowed(new Rect(0, h * 0.48f, w, unit * 2), "PRESS ENTER OR SPACE", hudStyle);
                    Shadowed(new Rect(0, h * 0.62f, w, unit * 6),
                        "Move: Arrows / A D     Jump: Space / Z / W / Up     Run: Shift / X\n" +
                        "Stomp beetles. Don't stomp thornbacks - bump them from below.\n" +
                        "Grab the Sun Berry to grow and smash bricks. Reach the flag!\n" +
                        "Pause: Esc / P",
                        smallStyle);
                    Shadowed(new Rect(0, h * 0.88f, w, unit * 2), "HIGH SCORE " + highScore.ToString("000000"), smallStyle);
                    break;

                case GameState.Intro:
                    Shadowed(new Rect(0, h * 0.38f, w, unit * 2), "STAGE " + LevelData.Levels[LevelIndex].Name, hudStyle);
                    Shadowed(new Rect(0, h * 0.5f, w, unit * 2), "LIVES x " + Lives, hudStyle);
                    break;

                case GameState.Playing:
                    if (paused)
                    {
                        Dim(0.4f);
                        Shadowed(center, "PAUSED", bigStyle);
                    }
                    break;

                case GameState.GameOver:
                    Shadowed(center, "GAME OVER", bigStyle);
                    break;

                case GameState.Victory:
                    Shadowed(new Rect(0, h * 0.3f, w, unit * 3), "YOU DID IT!", bigStyle);
                    Shadowed(new Rect(0, h * 0.45f, w, unit * 2), "Final score " + Score.ToString("000000"), hudStyle);
                    if (stateTimer <= 0)
                        Shadowed(new Rect(0, h * 0.6f, w, unit * 2), "Press Enter to play again", smallStyle);
                    break;
            }
        }

        static void Dim(float alpha)
        {
            var old = GUI.color;
            GUI.color = new Color(0, 0, 0, alpha);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = old;
        }

        static void Shadowed(Rect r, string text, GUIStyle style)
        {
            var old = style.normal.textColor;
            style.normal.textColor = new Color(0, 0, 0, 0.75f);
            float o = Mathf.Max(1, style.fontSize / 12f);
            GUI.Label(new Rect(r.x + o, r.y + o, r.width, r.height), text, style);
            style.normal.textColor = old;
            GUI.Label(r, text, style);
        }
    }
}
