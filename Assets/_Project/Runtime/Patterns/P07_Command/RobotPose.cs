using System;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    public readonly struct RobotPose : IEquatable<RobotPose>
    {
        public RobotPose(int x, int y, GridDirection facing)
        {
            X = x;
            Y = y;
            Facing = facing;
        }

        public int X { get; }

        public int Y { get; }

        public GridDirection Facing { get; }

        public bool Equals(RobotPose other)
        {
            return X == other.X &&
                   Y == other.Y &&
                   Facing == other.Facing;
        }

        public override bool Equals(object obj)
        {
            return obj is RobotPose other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = X;
                hash = (hash * 397) ^ Y;
                hash = (hash * 397) ^ (int)Facing;
                return hash;
            }
        }

        public override string ToString()
        {
            return $"({X}, {Y}) {Facing}";
        }

        public static bool operator ==(RobotPose left, RobotPose right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(RobotPose left, RobotPose right)
        {
            return !left.Equals(right);
        }
    }
}
