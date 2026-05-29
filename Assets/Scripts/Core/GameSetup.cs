using UnityEngine;

namespace ParryDemo
{
    /// <summary>
    /// Auto-builds the entire combat scene on Awake if objects don't exist.
    /// Just open SampleScene and hit Play — everything is created automatically.
    /// No manual scene setup needed.
    /// </summary>
    public class GameSetup : MonoBehaviour
    {
        [Header("Player Settings")]
        public Vector2 playerSpawnPos = new Vector2(-5f, 0f);
        public float playerSize = 1f;
        public Color playerColor = Color.green;

        [Header("Enemy Settings")]
        public Vector2 enemySpawnPos = new Vector2(5f, 0f);
        public float enemySize = 1f;
        public Color enemyColor = new Color(0.3f, 0.5f, 1f); // Blue-ish

        [Header("Battlefield")]
        public float arenaWidth = 18f;
        public float arenaHeight = 8f;
        public float wallThickness = 0.5f;

        [Header("Patrol Waypoints")]
        public Vector2 patrolLeft = new Vector2(2f, 0f);
        public Vector2 patrolRight = new Vector2(8f, 0f);

        private void Awake()
        {
            // Prevent duplicate creation
            if (FindObjectOfType<PlayerController>() != null) return;

            CreateArenaBounds();
            GameObject player = CreatePlayer();
            GameObject enemy = CreateEnemy();
            CreateCombatManager(player, enemy);
        }

        private void CreateArenaBounds()
        {
            // Floor
            CreateWall("ArenaFloor", new Vector2(0, -arenaHeight / 2), new Vector2(arenaWidth, wallThickness));
            // Ceiling
            CreateWall("ArenaCeiling", new Vector2(0, arenaHeight / 2), new Vector2(arenaWidth, wallThickness));
            // Left wall
            CreateWall("ArenaLeft", new Vector2(-arenaWidth / 2, 0), new Vector2(wallThickness, arenaHeight));
            // Right wall
            CreateWall("ArenaRight", new Vector2(arenaWidth / 2, 0), new Vector2(wallThickness, arenaHeight));
        }

        private void CreateWall(string name, Vector2 pos, Vector2 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.position = pos;
            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = size;
            // Add a visualizer
            SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
            sr.sprite = CreateWhiteSprite();
            sr.color = new Color(0.2f, 0.2f, 0.2f);
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = size;
        }

        private GameObject CreatePlayer()
        {
            GameObject go = new GameObject("Player");
            go.transform.position = playerSpawnPos;
            go.layer = LayerMask.NameToLayer("Player");

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = CreateWhiteSprite();
            sr.color = playerColor;
            sr.sortingOrder = 1;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = Vector2.one * playerSize;

            HealthComponent hp = go.AddComponent<HealthComponent>();
            hp.maxHealth = 100f;
            hp.currentHealth = hp.maxHealth;
            hp.flashDuration = 0.15f;

            PlayerController pc = go.AddComponent<PlayerController>();
            pc.moveSpeed = 6f;
            pc.attackDamage = 15f;
            pc.attackCooldown = 0.5f;
            pc.attackRange = 1.5f;
            pc.parryWindowDuration = 0.25f;
            pc.parryCooldown = 0.3f;
            pc.dodgeDistance = 3f;
            pc.dodgeDuration = 0.2f;
            pc.dodgeCooldown = 0.6f;
            pc.dodgeInvincibleDuration = 0.1f;
            pc.counterAttackDamageMultiplier = 2.5f;
            pc.healthComponent = hp;

            // Create attack hitbox child
            GameObject hitbox = new GameObject("AttackHitbox");
            hitbox.transform.SetParent(go.transform);
            hitbox.transform.localPosition = new Vector3(1f, 0f, 0f);
            hitbox.layer = LayerMask.NameToLayer("Player");

            // Required for OnTriggerEnter2D to fire on this child
            Rigidbody2D hitRb = hitbox.AddComponent<Rigidbody2D>();
            hitRb.bodyType = RigidbodyType2D.Kinematic;
            hitRb.gravityScale = 0;

            BoxCollider2D hitCol = hitbox.AddComponent<BoxCollider2D>();
            hitCol.isTrigger = true;
            hitCol.size = new Vector2(2f, 1.5f);

            AttackHitbox ah = hitbox.AddComponent<AttackHitbox>();
            ah.Initialize(pc);

            pc.attackHitbox = hitbox;
            pc.attackHitboxScript = ah;
            hitbox.SetActive(false);

            return go;
        }

        private GameObject CreateEnemy()
        {
            GameObject go = new GameObject("Enemy");
            go.transform.position = enemySpawnPos;
            go.layer = LayerMask.NameToLayer("Enemy");

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = CreateWhiteSprite();
            sr.color = enemyColor;
            sr.sortingOrder = 1;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = Vector2.one * enemySize;

            HealthComponent hp = go.AddComponent<HealthComponent>();
            hp.maxHealth = 120f;
            hp.currentHealth = hp.maxHealth; // must set after Awake since Awake already ran with default max
            hp.flashDuration = 0.2f;

            // Patrol waypoints
            GameObject wpLeft = new GameObject("WaypointLeft");
            wpLeft.transform.position = patrolLeft;
            wpLeft.transform.SetParent(go.transform);

            GameObject wpRight = new GameObject("WaypointRight");
            wpRight.transform.position = patrolRight;
            wpRight.transform.SetParent(go.transform);

            EnemyAI ai = go.AddComponent<EnemyAI>();
            ai.patrolSpeed = 2f;
            ai.chaseSpeed = 4f;
            ai.detectionRange = 8f;
            ai.attackRange = 2f;
            ai.windupDuration = 0.8f;
            ai.attackCooldown = 1.5f;
            ai.attackDamage = 20f;
            ai.normalHitStunDuration = 0.3f;
            ai.parriedStunDuration = 2.5f;
            ai.warningColor = Color.red;
            ai.hurtColor = Color.white;
            ai.parriedColor = Color.yellow;
            ai.patrolWaypointLeft = wpLeft.transform;
            ai.patrolWaypointRight = wpRight.transform;
            ai.healthComponent = hp;

            return go;
        }

        private void CreateCombatManager(GameObject player, GameObject enemy)
        {
            GameObject go = new GameObject("CombatManager");
            CombatManager cm = go.AddComponent<CombatManager>();
            cm.player = player.GetComponent<PlayerController>();
            cm.enemy = enemy.GetComponent<EnemyAI>();
            cm.showHUD = true;

            // Create CombatEffects on same GO or separate
            CombatEffects ce = go.AddComponent<CombatEffects>();
            ce.shakeAmplitude = 0.15f;
            ce.shakeDuration = 0.2f;
            ce.slowMoTimeScale = 0.1f;
            ce.slowMoDuration = 0.25f;
            ce.shockwaveStartRadius = 0.5f;
            ce.shockwaveEndRadius = 3.5f;
            ce.shockwaveDuration = 0.4f;
            ce.hitFlashDuration = 0.4f;
            ce.parryFlashDuration = 0.8f;
        }

        private Sprite CreateWhiteSprite()
        {
            // Reuse existing sprite if available
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1);
        }
    }
}
