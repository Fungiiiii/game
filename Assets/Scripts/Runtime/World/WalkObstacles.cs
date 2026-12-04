using UnityEngine;

namespace Fungiiiii.Runtime.World
{
    /// <summary>
    /// Keeps a small creature that walks on the ground out of tree trunks and rocks: a step
    /// that would go through one stops at its surface and slides along it. The ground itself
    /// never blocks, nor do creatures, the player or triggers. What walks keeps its own
    /// height: the caller puts it back on the ground.
    /// </summary>
    public static class WalkObstacles
    {
        /// <summary>A surface whose normal points up more than this is ground to walk on, not a wall.</summary>
        private const float GroundNormal = 0.6f;

        /// <summary>Gap kept with a surface, in metres, so that the next step does not start inside it.</summary>
        private const float Skin = 0.02f;

        private static readonly RaycastHit[] Hits = new RaycastHit[16];

        /// <summary>Where a walk from <paramref name="from"/> towards <paramref name="to"/> ends, at the height of <paramref name="from"/>.</summary>
        /// <param name="radius">How wide the walker is, from its middle.</param>
        /// <param name="lift">How high above its feet the walker is tested: above the bumps of the ground.</param>
        /// <param name="walker">The walker, whose own colliders never block it.</param>
        /// <param name="blocked">True when something stood in the way.</param>
        public static Vector3 Limit(Vector3 from, Vector3 to, float radius, float lift, Transform walker, out bool blocked)
        {
            blocked = false;
            var step = to - from;
            step.y = 0f;
            var length = step.magnitude;
            if (length < 0.0001f)
            {
                return new Vector3(to.x, from.y, to.z);
            }

            var direction = step / length;
            if (!TryFindWall(from, direction, length, radius, lift, walker, out var wall))
            {
                return from + step;
            }

            blocked = true;
            var reached = Mathf.Max(0f, wall.distance - Skin);
            var stop = from + direction * reached;

            // What is left of the step slides along the wall, once, as far as nothing else stands.
            var normal = wall.normal;
            normal.y = 0f;
            if (normal.sqrMagnitude < 0.0001f)
            {
                return stop;
            }

            normal.Normalize();
            var rest = direction * (length - reached);
            var slide = rest - Vector3.Dot(rest, normal) * normal;
            var slideLength = slide.magnitude;
            if (slideLength < 0.0001f)
            {
                return stop;
            }

            var slideDirection = slide / slideLength;
            if (TryFindWall(stop, slideDirection, slideLength, radius, lift, walker, out var next))
            {
                slideLength = Mathf.Max(0f, next.distance - Skin);
            }

            return stop + slideDirection * slideLength;
        }

        private static bool TryFindWall(Vector3 from, Vector3 direction, float length, float radius, float lift, Transform walker, out RaycastHit wall)
        {
            wall = default;
            var origin = from + Vector3.up * Mathf.Max(lift, radius);
            var count = Physics.SphereCastNonAlloc(
                origin, radius, direction, Hits, length + Skin, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            var found = false;
            for (var index = 0; index < count; index++)
            {
                var hit = Hits[index];

                // Already overlapping at the start: walking out of it is let through.
                if (hit.distance <= 0f || hit.normal.y > GroundNormal || !IsObstacle(hit.collider, walker))
                {
                    continue;
                }

                if (!found || hit.distance < wall.distance)
                {
                    wall = hit;
                    found = true;
                }
            }

            return found;
        }

        /// <summary>Trunks and rocks stand still; what moves (creatures, the player) is walked past.</summary>
        private static bool IsObstacle(Collider collider, Transform walker)
        {
            if (walker != null && collider.transform.IsChildOf(walker))
            {
                return false;
            }

            if (collider is TerrainCollider)
            {
                return true;
            }

            return collider.attachedRigidbody == null && collider.GetComponentInParent<CharacterController>() == null
                && collider.GetComponentInParent<IWalker>() == null;
        }
    }

    /// <summary>Something that walks around: other walkers never take it for an obstacle.</summary>
    public interface IWalker
    {
    }
}
