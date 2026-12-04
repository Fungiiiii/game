using UnityEngine;
using UnityEngine.UI;

namespace Fungiiiii.UI
{
    /// <summary>
    /// A small flat house in the graphic's colour, its door left open: on the compass, it
    /// shows where the Champimaison stands. A placeholder until the artists draw the icon.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class HouseMarkGraphic : MaskableGraphic
    {
        /// <summary>Share of the height under the roof.</summary>
        private const float WallHeight = 0.55f;

        /// <summary>Share of the width the walls leave either side, under the roof's eaves.</summary>
        private const float Eaves = 0.14f;

        private const float DoorWidth = 0.24f;

        /// <summary>Share of the height the door takes.</summary>
        private const float DoorHeight = 0.34f;

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();

            var rect = GetPixelAdjustedRect();
            var wallTop = rect.yMin + rect.height * WallHeight;
            var wallLeft = rect.xMin + rect.width * Eaves;
            var wallRight = rect.xMax - rect.width * Eaves;
            var doorLeft = rect.center.x - rect.width * DoorWidth * 0.5f;
            var doorRight = rect.center.x + rect.width * DoorWidth * 0.5f;
            var doorTop = rect.yMin + rect.height * DoorHeight;

            // The pieces do not overlap, so a see-through colour stays even.
            Polygon.Add(
                vertexHelper,
                color,
                new Vector2(rect.xMin, wallTop),
                new Vector2(rect.center.x, rect.yMax),
                new Vector2(rect.xMax, wallTop));
            AddBox(vertexHelper, wallLeft, rect.yMin, doorLeft, wallTop);
            AddBox(vertexHelper, doorRight, rect.yMin, wallRight, wallTop);
            AddBox(vertexHelper, doorLeft, doorTop, doorRight, wallTop);
        }

        private void AddBox(VertexHelper vertexHelper, float left, float bottom, float right, float top)
        {
            Polygon.Add(
                vertexHelper,
                color,
                new Vector2(left, bottom),
                new Vector2(left, top),
                new Vector2(right, top),
                new Vector2(right, bottom));
        }
    }
}
