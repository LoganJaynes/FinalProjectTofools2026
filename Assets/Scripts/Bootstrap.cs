using UnityEngine;
namespace Tofools
{
    /// <summary>Starts the game automatically when you press Play, in any scene.</summary>
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if (Object.FindObjectOfType<GameManager>() != null) return;
            new GameObject("Tofools").AddComponent<GameManager>();
        }
    }
}
