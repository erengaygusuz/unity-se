using System;
using System.Collections.Generic;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    public sealed class CommandInvoker
    {
        private readonly List<ICommand> history = new();
        private readonly Stack<ICommand> redoStack = new();

        public int HistoryCount => history.Count;

        public int RedoCount => redoStack.Count;

        public string LastCommandName =>
            history.Count == 0
                ? string.Empty
                : history[history.Count - 1].Name;

        public bool ExecuteCommand(ICommand command)
        {
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            if (!command.Execute())
            {
                return false;
            }

            history.Add(command);
            redoStack.Clear();
            return true;
        }

        public bool Undo()
        {
            if (history.Count == 0)
            {
                return false;
            }

            int index = history.Count - 1;
            ICommand command = history[index];

            history.RemoveAt(index);
            command.Undo();
            redoStack.Push(command);

            return true;
        }

        public bool Redo()
        {
            if (redoStack.Count == 0)
            {
                return false;
            }

            ICommand command = redoStack.Peek();

            if (!command.Execute())
            {
                return false;
            }

            redoStack.Pop();
            history.Add(command);

            return true;
        }

        public ICommand[] SnapshotHistory()
        {
            return history.ToArray();
        }

        public void ClearHistory()
        {
            history.Clear();
            redoStack.Clear();
        }
    }
}
