using UnityEngine;
namespace Tofools
{
    /// <summary>The bowl of ramen at the end of each level.</summary>
    public class Goal : MonoBehaviour
    {
        float baseY;
        void Start() { baseY = transform.position.y; }
        void Update() { transform.position = new Vector3(transform.position.x, baseY + Mathf.Sin(Time.time * 3f) * 0.08f, 0f); }
        void OnTriggerEnter2D(Collider2D o)
        {
            if (o.GetComponent<PlayerController>() != null) GameManager.Instance.LevelComplete();
        }
    }
}
