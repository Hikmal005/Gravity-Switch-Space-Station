using System;
using UnityEngine;

namespace GravitySwitch.Player
{
    /// <summary>
    /// Cardinal and special gravity orientations supported by the 360-degree gravity system.
    /// </summary>
    public enum CardinalGravity
    {
        Down = 0,
        Left = 1,
        Up = 2,
        Right = 3,
        Radial = 4
    }

    /// <summary>
    /// Utility methods for vector and angle conversions for the 360-degree gravity system.
    /// </summary>
    public static class GravityDirectionHelper
    {
        /// <summary>
        /// Converts a CardinalGravity enum value to its corresponding normalized Vector2 direction in world space.
        /// </summary>
        public static Vector2 ToVector2(this CardinalGravity dir)
        {
            switch (dir)
            {
                case CardinalGravity.Down: return Vector2.down;
                case CardinalGravity.Left: return Vector2.left;
                case CardinalGravity.Up: return Vector2.up;
                case CardinalGravity.Right: return Vector2.right;
                default: return Vector2.down;
            }
        }

        /// <summary>
        /// Snaps a normalized vector to the nearest CardinalGravity enum value.
        /// </summary>
        public static CardinalGravity FromVector2(Vector2 dir)
        {
            if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            {
                return dir.x > 0f ? CardinalGravity.Right : CardinalGravity.Left;
            }
            else
            {
                return dir.y > 0f ? CardinalGravity.Up : CardinalGravity.Down;
            }
        }

        /// <summary>
        /// Rotates the cardinal direction 90 degrees clockwise (E key).
        /// Down -> Left -> Up -> Right -> Down.
        /// </summary>
        public static CardinalGravity RotateCW(this CardinalGravity dir)
        {
            switch (dir)
            {
                case CardinalGravity.Down: return CardinalGravity.Left;
                case CardinalGravity.Left: return CardinalGravity.Up;
                case CardinalGravity.Up: return CardinalGravity.Right;
                case CardinalGravity.Right: return CardinalGravity.Down;
                default: return CardinalGravity.Down;
            }
        }

        /// <summary>
        /// Rotates the cardinal direction 90 degrees counter-clockwise (Q key).
        /// Down -> Right -> Up -> Left -> Down.
        /// </summary>
        public static CardinalGravity RotateCCW(this CardinalGravity dir)
        {
            switch (dir)
            {
                case CardinalGravity.Down: return CardinalGravity.Right;
                case CardinalGravity.Right: return CardinalGravity.Up;
                case CardinalGravity.Up: return CardinalGravity.Left;
                case CardinalGravity.Left: return CardinalGravity.Down;
                default: return CardinalGravity.Down;
            }
        }

        /// <summary>
        /// Returns the standard visual rotation angle (in degrees) for a given gravity direction.
        /// Astronaut feet point in gravity direction; head points opposite.
        /// </summary>
        public static float ToVisualAngle(Vector2 gravityDir)
        {
            return Mathf.Atan2(gravityDir.y, gravityDir.x) * Mathf.Rad2Deg + 90f;
        }

        /// <summary>
        /// Returns the movement tangent along which horizontal input moves the character.
        /// For vertical gravity, tangent is Vector2.right.
        /// For horizontal gravity, tangent is Vector2.up.
        /// For radial gravity, tangent is rotated 90 degrees CCW from gravity direction.
        /// </summary>
        public static Vector2 GetMovementTangent(Vector2 gravityDir)
        {
            // Cardinal vertical: always move along world X
            if (Mathf.Abs(gravityDir.x) < 0.001f)
            {
                return Vector2.right;
            }
            // Cardinal horizontal: move along world Y
            if (Mathf.Abs(gravityDir.y) < 0.001f)
            {
                return Vector2.up;
            }
            // General radial / arbitrary: counter-clockwise tangent
            return new Vector2(-gravityDir.y, gravityDir.x).normalized;
        }
    }
}

