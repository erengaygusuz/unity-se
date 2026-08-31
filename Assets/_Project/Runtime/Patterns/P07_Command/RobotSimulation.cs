using System;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    public sealed class RobotSimulation
    {
        private readonly int width;
        private readonly int height;
        private readonly RobotPose initialPose;

        public RobotSimulation(
            int width,
            int height,
            RobotPose initialPose)
        {
            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(width),
                    width,
                    "Grid width must be greater than zero.");
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(height),
                    height,
                    "Grid height must be greater than zero.");
            }

            this.width = width;
            this.height = height;

            if (!IsInside(initialPose.X, initialPose.Y))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(initialPose),
                    initialPose,
                    "Initial pose must be inside the grid.");
            }

            this.initialPose = initialPose;
            Pose = initialPose;
        }

        public int Width => width;

        public int Height => height;

        public RobotPose InitialPose => initialPose;

        public RobotPose Pose { get; private set; }

        public bool TryMoveForward()
        {
            return TryMove(1);
        }

        public bool TryMoveBackward()
        {
            return TryMove(-1);
        }

        public void TurnLeft()
        {
            GridDirection next =
                (GridDirection)(((int)Pose.Facing + 3) % 4);

            Pose = new RobotPose(Pose.X, Pose.Y, next);
        }

        public void TurnRight()
        {
            GridDirection next =
                (GridDirection)(((int)Pose.Facing + 1) % 4);

            Pose = new RobotPose(Pose.X, Pose.Y, next);
        }

        public void Reset()
        {
            Pose = initialPose;
        }

        public void SetPose(RobotPose pose)
        {
            if (!IsInside(pose.X, pose.Y))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pose),
                    pose,
                    "Pose must be inside the grid.");
            }

            Pose = pose;
        }

        private bool TryMove(int sign)
        {
            int deltaX = 0;
            int deltaY = 0;

            switch (Pose.Facing)
            {
                case GridDirection.North:
                    deltaY = 1;
                    break;

                case GridDirection.East:
                    deltaX = 1;
                    break;

                case GridDirection.South:
                    deltaY = -1;
                    break;

                case GridDirection.West:
                    deltaX = -1;
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unsupported direction '{Pose.Facing}'.");
            }

            int nextX = Pose.X + deltaX * sign;
            int nextY = Pose.Y + deltaY * sign;

            if (!IsInside(nextX, nextY))
            {
                return false;
            }

            Pose =
                new RobotPose(
                    nextX,
                    nextY,
                    Pose.Facing);

            return true;
        }

        private bool IsInside(int x, int y)
        {
            return x >= 0 &&
                   x < width &&
                   y >= 0 &&
                   y < height;
        }
    }
}
