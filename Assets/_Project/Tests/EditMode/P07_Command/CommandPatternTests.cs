using System;
using Fotbiler.UnityDesignPatterns.CommandPattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.CommandPattern
{
    public sealed class CommandPatternTests
    {
        [Test]
        public void RobotSimulation_UsesInitialPose()
        {
            var pose =
                new RobotPose(
                    2,
                    1,
                    GridDirection.North);

            var simulation =
                new RobotSimulation(5, 5, pose);

            Assert.That(simulation.Pose, Is.EqualTo(pose));
        }

        [TestCase(0, 5)]
        [TestCase(5, 0)]
        [TestCase(-1, 5)]
        public void RobotSimulation_WithInvalidGrid_Throws(
            int width,
            int height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new RobotSimulation(
                    width,
                    height,
                    new RobotPose(0, 0, GridDirection.North)));
        }

        [Test]
        public void RobotSimulation_WithInitialPoseOutsideGrid_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new RobotSimulation(
                    3,
                    3,
                    new RobotPose(3, 0, GridDirection.North)));
        }

        [Test]
        public void MoveForwardCommand_ExecuteAndUndo()
        {
            RobotSimulation simulation = CreateSimulation();
            RobotPose initial = simulation.Pose;

            var command =
                new MoveForwardCommand(simulation);

            Assert.That(command.Execute(), Is.True);
            Assert.That(simulation.Pose.Y, Is.EqualTo(initial.Y + 1));

            command.Undo();

            Assert.That(simulation.Pose, Is.EqualTo(initial));
        }

        [Test]
        public void MoveBackwardCommand_ExecuteAndUndo()
        {
            RobotSimulation simulation = CreateSimulation();
            RobotPose initial = simulation.Pose;

            var command =
                new MoveBackwardCommand(simulation);

            Assert.That(command.Execute(), Is.True);
            Assert.That(simulation.Pose.Y, Is.EqualTo(initial.Y - 1));

            command.Undo();

            Assert.That(simulation.Pose, Is.EqualTo(initial));
        }

        [Test]
        public void MoveForward_AtBoundary_ReturnsFalse()
        {
            var simulation =
                new RobotSimulation(
                    3,
                    3,
                    new RobotPose(
                        1,
                        2,
                        GridDirection.North));

            var command =
                new MoveForwardCommand(simulation);

            Assert.That(command.Execute(), Is.False);
            Assert.That(
                simulation.Pose,
                Is.EqualTo(
                    new RobotPose(
                        1,
                        2,
                        GridDirection.North)));
        }

        [Test]
        public void TurnLeftCommand_ExecuteAndUndo()
        {
            RobotSimulation simulation = CreateSimulation();
            RobotPose initial = simulation.Pose;

            var command =
                new TurnLeftCommand(simulation);

            Assert.That(command.Execute(), Is.True);
            Assert.That(
                simulation.Pose.Facing,
                Is.EqualTo(GridDirection.West));

            command.Undo();

            Assert.That(simulation.Pose, Is.EqualTo(initial));
        }

        [Test]
        public void TurnRightCommand_ExecuteAndUndo()
        {
            RobotSimulation simulation = CreateSimulation();
            RobotPose initial = simulation.Pose;

            var command =
                new TurnRightCommand(simulation);

            Assert.That(command.Execute(), Is.True);
            Assert.That(
                simulation.Pose.Facing,
                Is.EqualTo(GridDirection.East));

            command.Undo();

            Assert.That(simulation.Pose, Is.EqualTo(initial));
        }

        [Test]
        public void ActivateTool_AtRequiredCell_ExecuteAndUndo()
        {
            var simulation =
                new RobotSimulation(
                    7,
                    7,
                    new RobotPose(
                        3,
                        5,
                        GridDirection.North));

            var tool = new ToolSimulation();

            var command =
                new ActivateToolCommand(
                    simulation,
                    tool,
                    3,
                    5);

            Assert.That(command.Execute(), Is.True);
            Assert.That(tool.IsActive, Is.True);

            command.Undo();

            Assert.That(tool.IsActive, Is.False);
        }

        [Test]
        public void ActivateTool_AwayFromRequiredCell_ReturnsFalse()
        {
            RobotSimulation simulation = CreateSimulation();
            var tool = new ToolSimulation();

            var command =
                new ActivateToolCommand(
                    simulation,
                    tool,
                    3,
                    5);

            Assert.That(command.Execute(), Is.False);
            Assert.That(tool.IsActive, Is.False);
        }

        [Test]
        public void ActivateTool_WithInvalidRequiredCell_Throws()
        {
            RobotSimulation simulation = CreateSimulation();
            var tool = new ToolSimulation();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => new ActivateToolCommand(
                    simulation,
                    tool,
                    99,
                    5));
        }

        [Test]
        public void Invoker_ExecuteAddsToHistory()
        {
            RobotSimulation simulation = CreateSimulation();
            var invoker = new CommandInvoker();

            bool executed =
                invoker.ExecuteCommand(
                    new MoveForwardCommand(simulation));

            Assert.That(executed, Is.True);
            Assert.That(invoker.HistoryCount, Is.EqualTo(1));
            Assert.That(invoker.RedoCount, Is.Zero);
            Assert.That(
                invoker.LastCommandName,
                Is.EqualTo("Move Forward"));
        }

        [Test]
        public void Invoker_FailedCommandIsNotRecorded()
        {
            var simulation =
                new RobotSimulation(
                    2,
                    2,
                    new RobotPose(
                        0,
                        1,
                        GridDirection.North));

            var invoker = new CommandInvoker();

            bool executed =
                invoker.ExecuteCommand(
                    new MoveForwardCommand(simulation));

            Assert.That(executed, Is.False);
            Assert.That(invoker.HistoryCount, Is.Zero);
        }

        [Test]
        public void Invoker_UndoMovesCommandToRedoStack()
        {
            RobotSimulation simulation = CreateSimulation();
            RobotPose initial = simulation.Pose;
            var invoker = new CommandInvoker();

            invoker.ExecuteCommand(
                new MoveForwardCommand(simulation));

            Assert.That(invoker.Undo(), Is.True);

            Assert.That(simulation.Pose, Is.EqualTo(initial));
            Assert.That(invoker.HistoryCount, Is.Zero);
            Assert.That(invoker.RedoCount, Is.EqualTo(1));
        }

        [Test]
        public void Invoker_RedoExecutesAgain()
        {
            RobotSimulation simulation = CreateSimulation();
            var invoker = new CommandInvoker();

            invoker.ExecuteCommand(
                new MoveForwardCommand(simulation));

            RobotPose moved = simulation.Pose;

            invoker.Undo();

            Assert.That(invoker.Redo(), Is.True);
            Assert.That(simulation.Pose, Is.EqualTo(moved));
            Assert.That(invoker.HistoryCount, Is.EqualTo(1));
            Assert.That(invoker.RedoCount, Is.Zero);
        }

        [Test]
        public void Invoker_NewCommandAfterUndoClearsRedo()
        {
            RobotSimulation simulation = CreateSimulation();
            var invoker = new CommandInvoker();

            invoker.ExecuteCommand(
                new MoveForwardCommand(simulation));

            invoker.Undo();

            invoker.ExecuteCommand(
                new TurnRightCommand(simulation));

            Assert.That(invoker.RedoCount, Is.Zero);
            Assert.That(invoker.HistoryCount, Is.EqualTo(1));
        }

        [Test]
        public void Invoker_EmptyUndoAndRedoReturnFalse()
        {
            var invoker = new CommandInvoker();

            Assert.That(invoker.Undo(), Is.False);
            Assert.That(invoker.Redo(), Is.False);
        }

        [Test]
        public void Invoker_NullCommandThrows()
        {
            var invoker = new CommandInvoker();

            Assert.Throws<ArgumentNullException>(
                () => invoker.ExecuteCommand(null));
        }

        [Test]
        public void SnapshotHistory_PreservesCommandOrder()
        {
            RobotSimulation simulation = CreateSimulation();
            var invoker = new CommandInvoker();

            invoker.ExecuteCommand(
                new MoveForwardCommand(simulation));

            invoker.ExecuteCommand(
                new TurnRightCommand(simulation));

            ICommand[] snapshot =
                invoker.SnapshotHistory();

            Assert.That(snapshot.Length, Is.EqualTo(2));
            Assert.That(snapshot[0].Name, Is.EqualTo("Move Forward"));
            Assert.That(snapshot[1].Name, Is.EqualTo("Turn Right"));
        }

        [Test]
        public void ClearHistory_ClearsUndoAndRedo()
        {
            RobotSimulation simulation = CreateSimulation();
            var invoker = new CommandInvoker();

            invoker.ExecuteCommand(
                new MoveForwardCommand(simulation));

            invoker.Undo();
            invoker.ClearHistory();

            Assert.That(invoker.HistoryCount, Is.Zero);
            Assert.That(invoker.RedoCount, Is.Zero);
        }

        private static RobotSimulation CreateSimulation()
        {
            return new RobotSimulation(
                7,
                7,
                new RobotPose(
                    3,
                    3,
                    GridDirection.North));
        }
    }
}
