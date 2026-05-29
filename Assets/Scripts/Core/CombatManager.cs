using UnityEngine;

namespace ParryDemo
{
    /// <summary>
    /// Manages the combat loop: displays HP via OnGUI and handles win/lose conditions.
    /// </summary>
    public class CombatManager : MonoBehaviour
    {
        [Header("References")]
        public PlayerController player;
        public EnemyAI enemy;

        [Header("UI")]
        public bool showHUD = true;

        private HealthComponent _playerHealth;
        private HealthComponent _enemyHealth;

        private bool _gameOver;
        private string _resultText = "";
        private float _gameOverTimer;

        private void Start()
        {
            if (player != null)
                _playerHealth = player.GetComponent<HealthComponent>();
            if (enemy != null)
                _enemyHealth = enemy.GetComponent<HealthComponent>();

            if (_playerHealth != null)
                _playerHealth.OnDeath.AddListener(OnPlayerDeath);
            if (_enemyHealth != null)
                _enemyHealth.OnDeath.AddListener(OnEnemyDeath);
        }

        private void OnDestroy()
        {
            if (_playerHealth != null)
                _playerHealth.OnDeath.RemoveListener(OnPlayerDeath);
            if (_enemyHealth != null)
                _enemyHealth.OnDeath.RemoveListener(OnEnemyDeath);
        }

        private void Update()
        {
            if (_gameOver)
            {
                _gameOverTimer -= Time.deltaTime;
                if (_gameOverTimer <= 0 && Input.anyKeyDown)
                {
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                }
            }
        }

        private void OnPlayerDeath()
        {
            _gameOver = true;
            _resultText = "DEFEAT\nPress any key to exit...";
            _gameOverTimer = 1.5f;
            Debug.Log("[Combat] Player defeated!");
        }

        private void OnEnemyDeath()
        {
            _gameOver = true;
            _resultText = "VICTORY!\nPress any key to exit...";
            _gameOverTimer = 0.5f;
            Debug.Log("[Combat] Enemy defeated!");
        }

        private void OnGUI()
        {
            if (!showHUD) return;

            GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.fontSize = 24;
            labelStyle.normal.textColor = Color.white;

            GUIStyle hpStyle = new GUIStyle(GUI.skin.label);
            hpStyle.fontSize = 22;
            hpStyle.normal.textColor = Color.white;

            // Player HP
            if (_playerHealth != null)
            {
                float playerHP = Mathf.Max(0, _playerHealth.currentHealth);
                GUI.Label(new Rect(20, 20, 300, 30), "PLAYER", labelStyle);
                DrawHealthBar(new Rect(20, 55, 250, 25), playerHP, _playerHealth.maxHealth, Color.green, Color.red);
            }

            // Enemy HP
            if (_enemyHealth != null)
            {
                float enemyHP = Mathf.Max(0, _enemyHealth.currentHealth);
                GUI.Label(new Rect(Screen.width - 220, 20, 200, 30), "ENEMY", new GUIStyle(labelStyle) { alignment = TextAnchor.UpperRight });
                DrawHealthBar(new Rect(Screen.width - 270, 55, 250, 25), enemyHP, _enemyHealth.maxHealth, Color.green, Color.red);
            }

            // Game Over overlay
            if (_gameOver)
            {
                GUIStyle resultStyle = new GUIStyle(GUI.skin.label);
                resultStyle.fontSize = 48;
                resultStyle.alignment = TextAnchor.MiddleCenter;
                resultStyle.normal.textColor = _resultText.Contains("VICTORY") ? Color.yellow : Color.red;

                GUI.Label(new Rect(0, Screen.height / 2 - 80, Screen.width, 100), _resultText, resultStyle);
            }
        }

        private void DrawHealthBar(Rect rect, float current, float max, Color fillColor, Color bgColor)
        {
            // Background
            GUI.Box(rect, "");
            DrawRect(new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2), bgColor);

            // Fill
            float fillWidth = (current / max) * (rect.width - 2);
            if (fillWidth > 0)
            {
                DrawRect(new Rect(rect.x + 1, rect.y + 1, fillWidth, rect.height - 2), fillColor);
            }

            // Text
            GUIStyle textStyle = new GUIStyle(GUI.skin.label);
            textStyle.fontSize = 16;
            textStyle.alignment = TextAnchor.MiddleCenter;
            textStyle.normal.textColor = Color.white;
            GUI.Label(rect, $"{current:F0} / {max:F0}", textStyle);
        }

        private void DrawRect(Rect rect, Color color)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            GUI.DrawTexture(rect, tex);
        }
    }
}
