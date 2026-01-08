using UnityEngine;
using YoyoPVP.Player;
using YoyoPVP.Combat;
using YoyoPVP.Enemy;
using YoyoPVP.Core;
using YoyoPVP.Environment;

namespace YoyoPVP.Core
{
    /// <summary>
    /// Editor helper script to quickly set up the game scene.
    /// Attach to an empty GameObject and use the context menu options.
    /// </summary>
    public class SceneSetup : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private Vector3 playerSpawnPosition = Vector3.zero;
        [SerializeField] private float arenaWidth = 20f;
        [SerializeField] private float arenaHeight = 15f;

        /// <summary>
        /// Creates the complete game scene with all required objects.
        /// Use via context menu in editor.
        /// </summary>
        [ContextMenu("Setup Complete Scene")]
        public void SetupCompleteScene()
        {
            CreateArena();
            CreatePlayer();
            CreateCamera();
            CreateGameManager();
            CreateUI();
            
            Debug.Log("Scene setup complete! Press Play to test.");
        }

        [ContextMenu("Create Arena")]
        public void CreateArena()
        {
            GameObject arenaObj = new GameObject("Arena");
            ArenaBoundary arena = arenaObj.AddComponent<ArenaBoundary>();
            arenaObj.transform.position = Vector3.zero;
            
            Debug.Log("Arena created with boundaries.");
        }

        [ContextMenu("Create Player")]
        public void CreatePlayer()
        {
            // Create Player object
            GameObject player = CreateSquareSprite("Player", Color.green, 0.8f);
            player.tag = "Player";
            player.layer = LayerMask.NameToLayer("Player");
            player.transform.position = playerSpawnPosition;

            // Add components
            PlayerController pc = player.AddComponent<PlayerController>();
            DamageSystem health = player.AddComponent<DamageSystem>();
            
            // Add collider
            CircleCollider2D col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.4f;

            // Create Yoyo as child
            GameObject yoyo = CreateSquareSprite("Yoyo", Color.cyan, 0.4f);
            yoyo.tag = "Yoyo";
            yoyo.transform.SetParent(player.transform);
            yoyo.transform.localPosition = new Vector3(1, 0, 0);

            // Add yoyo components
            YoyoController yc = yoyo.AddComponent<YoyoController>();
            LineRenderer lr = yoyo.AddComponent<LineRenderer>();
            CircleCollider2D yoyoCol = yoyo.AddComponent<CircleCollider2D>();
            yoyoCol.radius = 0.2f;
            yoyoCol.isTrigger = true;

            Debug.Log("Player and Yoyo created.");
        }

        [ContextMenu("Create Basic Enemy")]
        public void CreateBasicEnemy()
        {
            GameObject enemy = CreateSquareSprite("BasicEnemy", Color.red, 0.7f);
            enemy.tag = "Enemy";
            enemy.layer = LayerMask.NameToLayer("Enemy");
            enemy.transform.position = new Vector3(5, 3, 0);

            BasicEnemy be = enemy.AddComponent<BasicEnemy>();
            DamageSystem health = enemy.AddComponent<DamageSystem>();
            CircleCollider2D col = enemy.AddComponent<CircleCollider2D>();
            col.radius = 0.35f;

            Debug.Log("Basic Enemy created.");
        }

        [ContextMenu("Create Camera")]
        public void CreateCamera()
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                mainCam = camObj.AddComponent<Camera>();
                mainCam.tag = "MainCamera";
            }

            mainCam.orthographic = true;
            mainCam.orthographicSize = 8;
            mainCam.transform.position = new Vector3(0, 0, -10);
            mainCam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);

            if (mainCam.GetComponent<CameraController>() == null)
            {
                mainCam.gameObject.AddComponent<CameraController>();
            }

            Debug.Log("Camera configured.");
        }

        [ContextMenu("Create Game Manager")]
        public void CreateGameManager()
        {
            if (FindFirstObjectByType<GameManager>() != null)
            {
                Debug.LogWarning("GameManager already exists!");
                return;
            }

            GameObject gmObj = new GameObject("GameManager");
            GameManager gm = gmObj.AddComponent<GameManager>();

            Debug.Log("GameManager created.");
        }

        [ContextMenu("Create UI")]
        public void CreateUI()
        {
            // Create Canvas
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            // Create HUD container
            GameObject hudObj = new GameObject("HUD");
            hudObj.transform.SetParent(canvasObj.transform, false);
            hudObj.AddComponent<YoyoPVP.UI.GameHUD>();

            // Create health text
            GameObject healthText = new GameObject("HealthText");
            healthText.transform.SetParent(hudObj.transform, false);
            UnityEngine.UI.Text txt = healthText.AddComponent<UnityEngine.UI.Text>();
            txt.text = "Health: 100";
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 24;
            txt.color = Color.white;
            
            RectTransform rt = healthText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(20, -20);
            rt.sizeDelta = new Vector2(200, 40);

            Debug.Log("UI Canvas created.");
        }

        private GameObject CreateSquareSprite(string name, Color color, float size)
        {
            GameObject obj = new GameObject(name);
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            
            // Create a simple square texture
            Texture2D tex = new Texture2D(32, 32);
            Color[] pixels = new Color[32 * 32];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }
            tex.SetPixels(pixels);
            tex.Apply();
            
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), Vector2.one * 0.5f, 32);
            sr.color = color;
            obj.transform.localScale = Vector3.one * size;
            
            Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;

            return obj;
        }
    }
}
