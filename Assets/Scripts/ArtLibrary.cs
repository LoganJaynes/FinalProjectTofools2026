using System.Collections.Generic;
using UnityEngine;

namespace Tofools
{
    /// <summary>
    /// Loads sprites from Assets/Resources/Art by file name (no extension).
    /// To use your own art just overwrite the PNGs in that folder with the same names.
    /// </summary>
    public static class ArtLibrary
    {
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
        static Sprite fallback;

        public static Sprite Get(string name)
        {
            Sprite s;
            if (cache.TryGetValue(name, out s)) return s;
            s = Resources.Load<Sprite>("Art/" + name);
            cache[name] = s;
            return s;
        }

        public static Sprite GetOrFallback(string name)
        {
            Sprite s = Get(name);
            return s != null ? s : Fallback();
        }

        /// <summary>Loads prefix_0, prefix_1, ... until one is missing.</summary>
        public static Sprite[] GetFrames(string prefix)
        {
            var list = new List<Sprite>();
            for (int i = 0; ; i++)
            {
                Sprite s = Get(prefix + "_" + i);
                if (s == null) break;
                list.Add(s);
            }
            return list.ToArray();
        }

        static Sprite Fallback()
        {
            if (fallback == null)
            {
                var t = new Texture2D(4, 4);
                var px = new Color[16];
                for (int i = 0; i < 16; i++) px[i] = Color.magenta;
                t.SetPixels(px);
                t.filterMode = FilterMode.Point;
                t.Apply();
                fallback = Sprite.Create(t, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            }
            return fallback;
        }

        /// <summary>Creates a child object with a SpriteRenderer scaled so the sprite is 'height' units tall.</summary>
        public static SpriteRenderer MakeSprite(Transform parent, string artName, float height, int order, string goName = null)
        {
            var go = new GameObject(goName ?? artName);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrFallback(artName);
            sr.sortingOrder = order;
            float h = sr.sprite.bounds.size.y;
            go.transform.localScale = Vector3.one * (height / h);
            return sr;
        }

        /// <summary>Creates a sprite stretched to exactly w x h units (used for tiles).</summary>
        public static SpriteRenderer MakeCell(Transform parent, string artName, Vector3 pos, float w, float h, int order)
        {
            var go = new GameObject(artName);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrFallback(artName);
            sr.sortingOrder = order;
            Vector2 b = sr.sprite.bounds.size;
            go.transform.localScale = new Vector3(w / b.x, h / b.y, 1f);
            return sr;
        }
    }
}
