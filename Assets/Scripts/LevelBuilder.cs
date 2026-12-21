using UnityEngine;
namespace Tofools
{
    /// <summary>Turns a Level description into GameObjects.</summary>
    public static class LevelBuilder
    {
        static PhysicsMaterial2D noFriction;
        public static PhysicsMaterial2D NoFriction
        {
            get
            {
                if (noFriction == null) noFriction = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
                return noFriction;
            }
        }

        public static GameObject Build(Level lv)
        {
            var root = new GameObject("LevelRoot");
            Transform rt = root.transform;

            foreach (var g in lv.Grounds) BuildGround(rt, g);
            foreach (var p in lv.Plats) BuildPlatform(rt, p);
            foreach (var s in lv.Spikes) BuildSpikes(rt, s);
            foreach (var f in lv.Foes) Enemy.Create(rt, f);
            foreach (var c in lv.Checks) BuildCheckpoint(rt, c);
            BuildGoal(rt, lv.Goal);
            BuildWall(rt, -0.5f);
            BuildWall(rt, lv.MaxX + 0.5f);
            return root;
        }

        static void BuildGround(Transform parent, Level.Seg g)
        {
            float w = g.x1 - g.x0, depth = g.y - Config.GroundBottom;
            var go = new GameObject("Ground");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((g.x0 + g.x1) / 2f, g.y - depth / 2f, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(w, depth);
            col.sharedMaterial = NoFriction;
            go.AddComponent<Solid>();

            int cols = Mathf.RoundToInt(w), rows = Mathf.CeilToInt(depth);
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    ArtLibrary.MakeCell(go.transform, r == 0 ? "tile_top" : "tile_fill",
                        new Vector3(g.x0 + c + 0.5f, g.y - r - 0.5f, 0f), 1f, 1f, 0).transform.SetParent(go.transform, true);
        }

        static void BuildPlatform(Transform parent, Level.Seg p)
        {
            float w = p.x1 - p.x0;
            var go = new GameObject("Platform");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((p.x0 + p.x1) / 2f, p.y - 0.25f, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(w, 0.5f);
            col.sharedMaterial = NoFriction;
            go.AddComponent<Solid>();
            for (int c = 0; c < Mathf.RoundToInt(w); c++)
                ArtLibrary.MakeCell(go.transform, "platform", new Vector3(p.x0 + c + 0.5f, p.y - 0.25f, 0f), 1f, 0.5f, 0);
        }

        static void BuildSpikes(Transform parent, Level.Seg s)
        {
            float w = s.x1 - s.x0;
            var go = new GameObject("Spikes");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((s.x0 + s.x1) / 2f, s.y + 0.25f, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(Mathf.Max(0.3f, w - 0.2f), 0.45f);
            go.AddComponent<Hazard>();
            for (int c = 0; c < Mathf.RoundToInt(w); c++)
                ArtLibrary.MakeCell(go.transform, "spike", new Vector3(s.x0 + c + 0.5f, s.y + 0.3f, 0f), 1f, 0.6f, 1);
        }

        static void BuildCheckpoint(Transform parent, Vector2 c)
        {
            var go = new GameObject("Checkpoint");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(c.x, c.y + Config.CheckpointHeight / 2f, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1f, Config.CheckpointHeight);
            var cp = go.AddComponent<Checkpoint>();
            cp.sr = ArtLibrary.MakeSprite(go.transform, "checkpoint", Config.CheckpointHeight, 1, "Visual");
        }

        static void BuildGoal(Transform parent, Vector2 g)
        {
            var go = new GameObject("Goal");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(g.x, g.y + Config.GoalHeight / 2f, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.2f, Config.GoalHeight);
            go.AddComponent<Goal>();
            ArtLibrary.MakeSprite(go.transform, "ramen_bowl", Config.GoalHeight, 1, "Visual");
        }

        static void BuildWall(Transform parent, float x)
        {
            var go = new GameObject("Wall");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, 5f, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1f, 40f);
            col.sharedMaterial = NoFriction;
        }
    }
}
