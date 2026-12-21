using System.Collections.Generic;
using UnityEngine;

namespace Tofools
{
    /// <summary>
    /// Describes one level. x/y are in world units (1 unit = 1 tile). y is the TOP surface height.
    /// </summary>
    public class Level
    {
        public struct Seg { public float x0, x1, y; }
        public struct Foe { public bool fly; public float x, y, a, b; }

        public string Name;
        public float Star3Time, Star2Time;
        public float StartX = 1.5f, StartY = 0f;
        public float MaxX;
        public List<Seg> Grounds = new List<Seg>();
        public List<Seg> Plats = new List<Seg>();
        public List<Seg> Spikes = new List<Seg>();
        public List<Foe> Foes = new List<Foe>();
        public List<Vector2> Checks = new List<Vector2>();
        public Vector2 Goal;

        public Level(string name, float star3, float star2) { Name = name; Star3Time = star3; Star2Time = star2; }

        public Level Ground(float x0, float x1, float y = 0) { Grounds.Add(new Seg { x0 = x0, x1 = x1, y = y }); MaxX = Mathf.Max(MaxX, x1); return this; }
        public Level Plat(float x0, float x1, float y) { Plats.Add(new Seg { x0 = x0, x1 = x1, y = y }); return this; }
        public Level Spike(float x0, float x1, float y) { Spikes.Add(new Seg { x0 = x0, x1 = x1, y = y }); return this; }
        /// <summary>Walks back and forth between minX and maxX on the surface at height y.</summary>
        public Level Walker(float x, float y, float minX, float maxX) { Foes.Add(new Foe { fly = false, x = x, y = y, a = minX, b = maxX }); return this; }
        /// <summary>Flies side to side around x (range = how far) at height y.</summary>
        public Level Flyer(float x, float y, float range) { Foes.Add(new Foe { fly = true, x = x, y = y, a = range }); return this; }
        public Level Check(float x, float y) { Checks.Add(new Vector2(x, y)); return this; }
        public Level SetGoal(float x, float y) { Goal = new Vector2(x, y); return this; }
    }
}
