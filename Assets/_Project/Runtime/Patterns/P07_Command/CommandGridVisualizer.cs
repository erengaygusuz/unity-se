using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    [DisallowMultipleComponent]
    public sealed class CommandGridVisualizer : MonoBehaviour
    {
        [SerializeField]
        private Renderer[] tiles;

        [SerializeField, Min(1)]
        private int width = 7;

        [SerializeField, Min(1)]
        private int height = 7;

        [SerializeField]
        private Color baseColor = new Color(0.17f, 0.2f, 0.24f);

        [SerializeField]
        private Color highlightColor = new Color(0.15f, 0.75f, 1f);

        private MaterialPropertyBlock propertyBlock;
        private int highlightedIndex = -1;

        public int HighlightedIndex => highlightedIndex;

        public void Configure(
            Renderer[] gridTiles,
            int gridWidth,
            int gridHeight)
        {
            tiles = gridTiles;
            width = gridWidth;
            height = gridHeight;
        }

        private void Awake()
        {
            propertyBlock = new MaterialPropertyBlock();
        }

        public void Highlight(RobotPose pose)
        {
            if (tiles == null ||
                pose.X < 0 ||
                pose.X >= width ||
                pose.Y < 0 ||
                pose.Y >= height)
            {
                return;
            }

            int nextIndex = pose.Y * width + pose.X;

            if (highlightedIndex >= 0 &&
                highlightedIndex < tiles.Length)
            {
                SetTileColor(
                    tiles[highlightedIndex],
                    baseColor);
            }

            highlightedIndex = nextIndex;

            if (highlightedIndex < tiles.Length)
            {
                SetTileColor(
                    tiles[highlightedIndex],
                    highlightColor);
            }
        }

        private void SetTileColor(
            Renderer tile,
            Color color)
        {
            if (tile == null)
            {
                return;
            }

            if (propertyBlock == null)
            {
                propertyBlock = new MaterialPropertyBlock();
            }

            tile.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor("_Color", color);
            tile.SetPropertyBlock(propertyBlock);
        }
    }
}
