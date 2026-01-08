using UnityEngine;

namespace YoyoPVP.Environment
{
    /// <summary>
    /// Simple arena boundary that keeps entities inside.
    /// Uses colliders to prevent player/enemies from leaving.
    /// </summary>
    public class ArenaBoundary : MonoBehaviour
    {
        [Header("Arena Settings")]
        [SerializeField] private float arenaWidth = 20f;
        [SerializeField] private float arenaHeight = 15f;
        [SerializeField] private float wallThickness = 1f;

        [Header("Visual Settings")]
        [SerializeField] private Color wallColor = new Color(0.3f, 0.3f, 0.4f, 1f);
        [SerializeField] private Color floorColor = new Color(0.2f, 0.2f, 0.25f, 1f);

        private void Start()
        {
            CreateArena();
        }

        private void CreateArena()
        {
            // Create floor
            CreateFloor();

            // Create walls
            CreateWall("TopWall", new Vector2(0, arenaHeight / 2 + wallThickness / 2), new Vector2(arenaWidth + wallThickness * 2, wallThickness));
            CreateWall("BottomWall", new Vector2(0, -arenaHeight / 2 - wallThickness / 2), new Vector2(arenaWidth + wallThickness * 2, wallThickness));
            CreateWall("LeftWall", new Vector2(-arenaWidth / 2 - wallThickness / 2, 0), new Vector2(wallThickness, arenaHeight));
            CreateWall("RightWall", new Vector2(arenaWidth / 2 + wallThickness / 2, 0), new Vector2(wallThickness, arenaHeight));
        }

        private void CreateFloor()
        {
            GameObject floor = new GameObject("Floor");
            floor.transform.parent = transform;
            floor.transform.localPosition = Vector3.zero;

            SpriteRenderer sr = floor.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSquareSprite();
            sr.color = floorColor;
            sr.sortingOrder = -10;
            floor.transform.localScale = new Vector3(arenaWidth, arenaHeight, 1);
        }

        private void CreateWall(string name, Vector2 position, Vector2 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.parent = transform;
            wall.transform.localPosition = position;
            wall.tag = "Wall";

            // Visual
            SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSquareSprite();
            sr.color = wallColor;
            sr.sortingOrder = -5;
            wall.transform.localScale = new Vector3(size.x, size.y, 1);

            // Collider
            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = Vector2.one; // Scale handles size
        }

        private Sprite CreateSquareSprite()
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 1);
        }

        /// <summary>
        /// Gets a random position inside the arena.
        /// </summary>
        public Vector2 GetRandomPosition()
        {
            float x = Random.Range(-arenaWidth / 2 + 1, arenaWidth / 2 - 1);
            float y = Random.Range(-arenaHeight / 2 + 1, arenaHeight / 2 - 1);
            return new Vector2(x, y);
        }

        /// <summary>
        /// Gets the arena bounds.
        /// </summary>
        public Bounds GetBounds()
        {
            return new Bounds(transform.position, new Vector3(arenaWidth, arenaHeight, 0));
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position, new Vector3(arenaWidth, arenaHeight, 0));
        }
    }
}
