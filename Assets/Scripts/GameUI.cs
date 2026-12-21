using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Tofools
{
    /// <summary>Builds all the menus and the HUD from code (no scene setup needed).</summary>
    public class GameUI
    {
        readonly GameManager gm;
        readonly Font font;
        GameObject hud, startPanel, completePanel, overPanel, winPanel;
        Image[] hearts;
        Text levelText, timeText, completeInfo, winInfo;
        Image[] completeStars;

        public GameUI(GameManager gm, Transform parent)
        {
            this.gm = gm;
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            if (Object.FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var cgo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            cgo.transform.SetParent(parent, false);
            var canvas = cgo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = cgo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            Transform c = cgo.transform;

            BuildHud(c);
            BuildStart(c);
            BuildComplete(c);
            BuildOver(c);
            BuildWin(c);
        }

        // ---------- helpers ----------
        RectTransform MakeRect(string n, Transform p, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(n, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(p, false);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        Text Label(Transform p, string s, int size, Vector2 anchor, Vector2 pos, Vector2 sz, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var rt = MakeRect("Text", p, anchor, pos, sz);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font; t.text = s; t.fontSize = size; t.alignment = align; t.color = Color.white;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            rt.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.8f);
            return t;
        }

        Image Pic(Transform p, string art, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var rt = MakeRect(art, p, anchor, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = ArtLibrary.Get(art);
            img.preserveAspect = true;
            return img;
        }

        GameObject Panel(Transform p, string name, float alpha)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(p, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.12f, alpha);
            go.SetActive(false);
            return go;
        }

        void Button(Transform p, string label, Vector2 pos, UnityAction onClick)
        {
            var rt = MakeRect(label + "Button", p, new Vector2(0.5f, 0.5f), pos, new Vector2(420, 110));
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0.98f, 0.78f, 0.3f);
            var b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            var colors = b.colors; colors.highlightedColor = new Color(1f, 0.92f, 0.65f); colors.pressedColor = new Color(0.8f, 0.6f, 0.2f);
            b.colors = colors;
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.onClick.AddListener(() => { EventSystem.current.SetSelectedGameObject(null); onClick(); });
            var t = Label(rt, label, 52, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420, 110));
            t.color = new Color(0.25f, 0.15f, 0.05f);
            Object.Destroy(t.GetComponent<Outline>());
        }

        Image[] StarRow(Transform p, Vector2 pos)
        {
            var arr = new Image[3];
            for (int i = 0; i < 3; i++) arr[i] = Pic(p, "star", new Vector2(0.5f, 0.5f), pos + new Vector2((i - 1) * 140, 0), new Vector2(120, 120));
            return arr;
        }

        void SetStars(Image[] imgs, int n)
        {
            for (int i = 0; i < imgs.Length; i++) imgs[i].color = i < n ? Color.white : new Color(0.2f, 0.2f, 0.2f, 0.9f);
        }

        void ShowOnly(GameObject g)
        {
            hud.SetActive(false); startPanel.SetActive(false); completePanel.SetActive(false); overPanel.SetActive(false); winPanel.SetActive(false);
            if (g != null) g.SetActive(true);
        }

        // ---------- build ----------
        void BuildHud(Transform c)
        {
            hud = new GameObject("HUD", typeof(RectTransform));
            var rt = hud.GetComponent<RectTransform>();
            rt.SetParent(c, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;

            hearts = new Image[Config.LivesPerLevel];
            for (int i = 0; i < hearts.Length; i++)
                hearts[i] = Pic(hud.transform, "heart", new Vector2(0, 1), new Vector2(25 + i * 85, -25), new Vector2(75, 75));
            levelText = Label(hud.transform, "", 44, new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(900, 60));
            timeText = Label(hud.transform, "", 40, new Vector2(1, 1), new Vector2(-25, -20), new Vector2(520, 110), TextAnchor.UpperRight);
            hud.SetActive(false);
        }

        void BuildStart(Transform c)
        {
            startPanel = Panel(c, "StartPanel", 0.55f);
            Transform p = startPanel.transform;
            Label(p, "TOFOOLS", 150, new Vector2(0.5f, 0.5f), new Vector2(0, 250), new Vector2(1200, 200));
            Label(p, "Collect the ramen. Beat all 5 levels!", 48, new Vector2(0.5f, 0.5f), new Vector2(0, 130), new Vector2(1200, 80));
            Button(p, "Start", new Vector2(0, -20), gm.StartGame);
            Label(p, "Move: Arrow keys / A D     Jump: Up / W (press twice to spin!)\nAttack: Space or Click     Restart level: R", 34,
                new Vector2(0.5f, 0.5f), new Vector2(0, -230), new Vector2(1600, 120));
        }

        void BuildComplete(Transform c)
        {
            completePanel = Panel(c, "CompletePanel", 0.6f);
            Transform p = completePanel.transform;
            Label(p, "LEVEL COMPLETE!", 110, new Vector2(0.5f, 0.5f), new Vector2(0, 280), new Vector2(1400, 160));
            completeStars = StarRow(p, new Vector2(0, 120));
            completeInfo = Label(p, "", 40, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(1400, 160));
            Button(p, "Next Level", new Vector2(0, -190), gm.NextLevel);
        }

        void BuildOver(Transform c)
        {
            overPanel = Panel(c, "GameOverPanel", 0.7f);
            Transform p = overPanel.transform;
            Label(p, "OUT OF LIVES", 120, new Vector2(0.5f, 0.5f), new Vector2(0, 150), new Vector2(1400, 160));
            Button(p, "Retry", new Vector2(0, -40), gm.RetryLevel);
            Label(p, "(or press R)", 34, new Vector2(0.5f, 0.5f), new Vector2(0, -150), new Vector2(600, 60));
        }

        void BuildWin(Transform c)
        {
            winPanel = Panel(c, "WinPanel", 0.7f);
            Transform p = winPanel.transform;
            Label(p, "YOU WIN!", 150, new Vector2(0.5f, 0.5f), new Vector2(0, 240), new Vector2(1400, 200));
            Label(p, "All five ramen bowls collected!", 52, new Vector2(0.5f, 0.5f), new Vector2(0, 110), new Vector2(1400, 80));
            winInfo = Label(p, "", 48, new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(1400, 80));
            Button(p, "Play Again", new Vector2(0, -130), gm.PlayAgain);
        }

        // ---------- public API ----------
        public void ShowStart() { ShowOnly(startPanel); }
        public void ShowGameOver() { ShowOnly(overPanel); }

        public void ShowHud(int n, int total, Level lv)
        {
            ShowOnly(hud);
            levelText.text = "Level " + n + "/" + total + ": " + lv.Name;
            SetTime(0f, lv);
        }

        public void SetLives(int lives)
        {
            for (int i = 0; i < hearts.Length; i++) hearts[i].color = i < lives ? Color.white : new Color(0.2f, 0.2f, 0.2f, 0.6f);
        }

        public void SetTime(float t, Level lv)
        {
            string goal = t <= lv.Star3Time ? "3 stars: under " + lv.Star3Time.ToString("F0") + "s"
                        : t <= lv.Star2Time ? "2 stars: under " + lv.Star2Time.ToString("F0") + "s"
                        : "1 star";
            timeText.text = "Time " + t.ToString("F1") + "s\n" + goal;
        }

        public void ShowComplete(Level lv, float t, int s)
        {
            ShowOnly(completePanel);
            SetStars(completeStars, s);
            completeInfo.text = lv.Name + "\nTime: " + t.ToString("F1") + "s   (3 stars under " + lv.Star3Time.ToString("F0") + "s)";
        }

        public void ShowWin(int total, int max)
        {
            ShowOnly(winPanel);
            winInfo.text = "Total stars: " + total + " / " + max;
        }
    }
}
