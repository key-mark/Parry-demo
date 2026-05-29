using UnityEngine;

namespace ParryDemo
{
    /// <summary>
    /// Central combat visual effects manager. Provides static convenience methods
    /// for triggering screen shake, slow motion, shockwaves, and screen flashes.
    /// Attach to a GameObject in the scene (created by GameSetup).
    /// </summary>
    public class CombatEffects : MonoBehaviour
    {
        #region Singleton

        public static CombatEffects Instance { get; private set; }

        #endregion

        #region Inspector Fields

        [Header("Screen Shake")]
        [Tooltip("Camera shake amplitude in world units.")]
        public float shakeAmplitude = 0.15f;
        [Tooltip("Duration of screen shake in seconds.")]
        public float shakeDuration = 0.2f;
        [Tooltip("How many shake samples per second.")]
        public float shakeFrequency = 50f;

        [Header("Slow Motion")]
        [Tooltip("Time scale during slow motion.")]
        public float slowMoTimeScale = 0.1f;
        [Tooltip("How long slow motion lasts (real time).")]
        public float slowMoDuration = 0.25f;
        [Tooltip("How long it takes to restore normal speed.")]
        public float slowMoRestoreTime = 0.5f;

        [Header("Shockwave")]
        [Tooltip("Starting radius of the shockwave circle.")]
        public float shockwaveStartRadius = 0.5f;
        [Tooltip("Final radius of the shockwave circle.")]
        public float shockwaveEndRadius = 3.5f;
        [Tooltip("Duration of shockwave expansion in seconds.")]
        public float shockwaveDuration = 0.4f;
        [Tooltip("Shockwave border thickness.")]
        public float shockwaveThickness = 0.08f;

        [Header("Screen Flash")]
        [Tooltip("Duration of red hit flash in seconds.")]
        public float hitFlashDuration = 0.4f;
        [Tooltip("Duration of gold parry flash in seconds.")]
        public float parryFlashDuration = 0.8f;

        #endregion

        #region References

        private Camera _camera;

        #endregion

        #region Screen Flash State

        private Color _flashColor = Color.clear;
        private float _flashTimer;
        private float _flashMaxDuration;

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            _camera = Camera.main;
        }

        private void OnGUI()
        {
            if (_flashTimer <= 0f || _flashColor == Color.clear) return;

            float alpha = Mathf.Lerp(0f, _flashColor.a, _flashTimer / _flashMaxDuration);
            Color drawColor = new Color(_flashColor.r, _flashColor.g, _flashColor.b, alpha);

            // Draw border rectangles (top, bottom, left, right)
            float borderWidth = 18f;
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, drawColor);
            tex.Apply();

            // Top border
            GUI.DrawTexture(new Rect(0, 0, Screen.width, borderWidth), tex);
            // Bottom border
            GUI.DrawTexture(new Rect(0, Screen.height - borderWidth, Screen.width, borderWidth), tex);
            // Left border
            GUI.DrawTexture(new Rect(0, 0, borderWidth, Screen.height), tex);
            // Right border
            GUI.DrawTexture(new Rect(Screen.width - borderWidth, 0, borderWidth, Screen.height), tex);
        }

        private void Update()
        {
            if (_flashTimer > 0f)
                _flashTimer -= Time.unscaledDeltaTime;
        }

        #endregion

        #region Public Static API

        /// <summary>
        /// Trigger full parry success effects: slow motion + shockwave + gold border flash.
        /// </summary>
        public static void PlayParrySuccess(Transform atPosition)
        {
            if (Instance == null) return;

            Instance.StartCoroutine(Instance.SlowMotionRoutine());
            Instance.StartCoroutine(Instance.ShockwaveRoutine(atPosition.position));
            Instance.TriggerScreenFlash(new Color(1f, 0.84f, 0f, 0.5f), Instance.parryFlashDuration);
        }

        /// <summary>
        /// Trigger hit reaction effects: screen shake + red border flash.
        /// </summary>
        public static void PlayHitReact()
        {
            if (Instance == null) return;

            Instance.StartCoroutine(Instance.ShakeRoutine());
            Instance.TriggerScreenFlash(new Color(1f, 0.15f, 0.15f, 0.45f), Instance.hitFlashDuration);
        }

        /// <summary>
        /// Trigger screen shake only (for external use).
        /// </summary>
        public static void PlayScreenShake()
        {
            if (Instance == null) return;
            Instance.StartCoroutine(Instance.ShakeRoutine());
        }

        /// <summary>
        /// Trigger screen flash only (for external use).
        /// </summary>
        public static void PlayScreenFlash(Color color, float duration)
        {
            if (Instance == null) return;
            Instance.TriggerScreenFlash(color, duration);
        }

        #endregion

        #region Coroutines

        private System.Collections.IEnumerator SlowMotionRoutine()
        {
            Time.timeScale = slowMoTimeScale;
            yield return new WaitForSecondsRealtime(slowMoDuration);

            float elapsed = 0f;
            while (elapsed < slowMoRestoreTime)
            {
                Time.timeScale = Mathf.Lerp(slowMoTimeScale, 1f, elapsed / slowMoRestoreTime);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            Time.timeScale = 1f;
        }

        private System.Collections.IEnumerator ShakeRoutine()
        {
            if (_camera == null) yield break;

            Vector3 originalPos = _camera.transform.localPosition;
            float elapsed = 0f;
            float interval = 1f / shakeFrequency;

            while (elapsed < shakeDuration)
            {
                float x = Random.Range(-shakeAmplitude, shakeAmplitude);
                float y = Random.Range(-shakeAmplitude, shakeAmplitude);
                _camera.transform.localPosition = originalPos + new Vector3(x, y, 0f);

                elapsed += interval;
                yield return new WaitForSecondsRealtime(interval);
            }

            _camera.transform.localPosition = originalPos;
        }

        private System.Collections.IEnumerator ShockwaveRoutine(Vector3 position)
        {
            GameObject wave = new GameObject("Shockwave");
            wave.transform.position = position;

            SpriteRenderer sr = wave.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite();
            sr.color = new Color(1f, 0.95f, 0.6f, 0.7f);
            sr.sortingOrder = 100;
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = new Vector2(shockwaveStartRadius * 2f, shockwaveStartRadius * 2f);

            wave.transform.localScale = Vector3.one * shockwaveStartRadius;

            float elapsed = 0f;
            while (elapsed < shockwaveDuration)
            {
                float t = elapsed / shockwaveDuration;
                float scale = Mathf.Lerp(shockwaveStartRadius, shockwaveEndRadius, t);
                wave.transform.localScale = Vector3.one * scale;

                Color c = sr.color;
                c.a = Mathf.Lerp(0.7f, 0f, t);
                sr.color = c;

                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            Destroy(wave);
        }

        #endregion

        #region Helpers

        private void TriggerScreenFlash(Color color, float duration)
        {
            _flashColor = color;
            _flashTimer = duration;
            _flashMaxDuration = duration;
        }

        private Sprite CreateCircleSprite()
        {
            int size = 64;
            Texture2D tex = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];
            float center = (size - 1) / 2f;
            float innerRadius = center - shockwaveThickness * size;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    if (dist <= center && dist >= innerRadius)
                        pixels[y * size + x] = Color.white;
                    else
                        pixels[y * size + x] = Color.clear;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;

            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 1);
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        #endregion
    }
}
