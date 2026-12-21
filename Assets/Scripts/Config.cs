namespace Tofools
{
    /// <summary>All the tweakable numbers in one place.</summary>
    public static class Config
    {
        // Gameplay
        public const int LivesPerLevel = 3;
        public const float MoveSpeed = 7f;
        public const float JumpVelocity = 12f;
        public const float GravityScale = 3f;
        public const float CoyoteTime = 0.1f;
        public const float JumpBuffer = 0.12f;
        public const float AttackDuration = 0.18f;
        public const float AttackCooldown = 0.35f;
        public const float InvulnTime = 1.5f;
        public const float VoidY = -9f;          // fall below this = lose a life
        public const float GroundBottom = -4f;   // how deep ground blocks are drawn

        // Pet
        public const float PetDelay = 0.35f;     // seconds behind the player

        // World size (in Unity units) of the full sprite canvas. Any pixel size of art is scaled to fit these.
        public const float PlayerCanvas = 1.4f;
        public const float PetCanvas = 0.6f;
        public const float EnemyCanvas = 1.0f;
        public const float GoalHeight = 1.1f;
        public const float CheckpointHeight = 1.6f;

        // Player collider (tuned for the 32x32 tofu art)
        public const float PlayerColW = 0.7f;
        public const float PlayerColH = 1.0f;
        public const float PlayerColOffsetY = -0.066f;

        public const float RunFps = 20f;
        public const float SpawnLift = 0.7f;      // player centre above ground surface when spawning
        public const float CameraSize = 6f;
    }
}
