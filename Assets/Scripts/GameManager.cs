using UnityEngine;

namespace Tofools
{
    public enum GameState { Menu, Playing, LevelComplete, GameOver, Win }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        public static GameState State = GameState.Menu;

        Level[] levels;
        int current;
        float timer;
        int[] stars;
        GameObject levelRoot;
        PlayerController player;
        PetFollower pet;
        CameraFollow camFollow;
        Camera cam;
        GameUI ui;

        void Awake()
        {
            Instance = this;
            levels = Levels.Build();
            stars = new int[levels.Length];
            SetupCamera();
            ui = new GameUI(this, transform);
        }

        void Start() { ShowMenu(); }

        void SetupCamera()
        {
            cam = Camera.main;
            if (cam == null)
            {
                var g = new GameObject("Main Camera");
                g.tag = "MainCamera";
                cam = g.AddComponent<Camera>();
                g.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = Config.CameraSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.55f, 0.78f, 1f);
            cam.transform.position = new Vector3(0f, 1.5f, -10f);
            camFollow = cam.gameObject.GetComponent<CameraFollow>();
            if (camFollow == null) camFollow = cam.gameObject.AddComponent<CameraFollow>();

            // Optional backdrop: drop a "background.png" in Resources/Art
            Sprite bg = ArtLibrary.Get("background");
            if (bg != null)
            {
                var go = new GameObject("Background");
                go.transform.SetParent(cam.transform, false);
                go.transform.localPosition = new Vector3(0f, 0f, 20f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = bg; sr.sortingOrder = -100;
                float viewH = Config.CameraSize * 2f, viewW = viewH * 2.4f;
                float s = Mathf.Max(viewW / bg.bounds.size.x, viewH / bg.bounds.size.y);
                go.transform.localScale = Vector3.one * s;
            }
        }

        // ---------- screens ----------
        void ShowMenu() { State = GameState.Menu; Time.timeScale = 0f; ui.ShowStart(); }

        public void StartGame() { for (int i = 0; i < stars.Length; i++) stars[i] = 0; LoadLevel(0); }
        public void RetryLevel() { LoadLevel(current); }
        public void NextLevel() { LoadLevel(current + 1); }
        public void PlayAgain() { StartGame(); }

        void LoadLevel(int i)
        {
            Time.timeScale = 1f;
            current = i; timer = 0f;
            if (levelRoot != null) { levelRoot.SetActive(false); Destroy(levelRoot); }
            if (player != null) Destroy(player.gameObject);
            if (pet != null) Destroy(pet.gameObject);

            Level lv = levels[i];
            levelRoot = LevelBuilder.Build(lv);
            player = PlayerController.Create(new Vector2(lv.StartX, lv.StartY + Config.SpawnLift));
            pet = PetFollower.Create(player.transform);

            camFollow.target = player.transform;
            camFollow.minX = 0f; camFollow.maxX = lv.MaxX;
            camFollow.Snap();

            State = GameState.Playing;
            ui.ShowHud(i + 1, levels.Length, lv);
            ui.SetLives(player.Lives);
        }

        void Update()
        {
            if (State == GameState.Playing)
            {
                timer += Time.deltaTime;
                ui.SetTime(timer, levels[current]);
            }
            if ((State == GameState.Playing || State == GameState.GameOver) && Input.GetKeyDown(KeyCode.R))
                RetryLevel();
        }

        // ---------- callbacks ----------
        public void OnLivesChanged() { ui.SetLives(player.Lives); }
        public void OnPlayerRespawned() { if (pet != null) pet.Snap(player.transform.position); }

        public void LevelComplete()
        {
            if (State != GameState.Playing) return;
            State = GameState.LevelComplete;
            Time.timeScale = 0f;
            Level lv = levels[current];
            int s = timer <= lv.Star3Time ? 3 : (timer <= lv.Star2Time ? 2 : 1);
            stars[current] = Mathf.Max(stars[current], s);

            if (current >= levels.Length - 1)
            {
                int total = 0; foreach (int x in stars) total += x;
                State = GameState.Win;
                ui.ShowWin(total, levels.Length * 3);
            }
            else ui.ShowComplete(lv, timer, s);
        }

        public void GameOver()
        {
            if (State != GameState.Playing) return;
            State = GameState.GameOver;
            Time.timeScale = 0f;
            ui.ShowGameOver();
        }
    }
}
