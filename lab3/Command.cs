// для отмены последней команды нужно хранить историю команд в стеке и вызывать метод Undo() у последней выполненной команды
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    interface ICommand
    {
        bool Execute();
        void Undo();
    }

    class Lift
    {
        public int Floor { get; private set; } = 1;
        public bool DoorOpen { get; private set; } = false;

        public void MoveUp()
        {
            if (DoorOpen)
            {
                Console.WriteLine("С открытыми дверями лифт не едет");
                return;
            }

            Floor++;
            Console.WriteLine($"Лифт поднялся на этаж {Floor}");
        }

        public void MoveDown()
        {
            if (DoorOpen)
            {
                Console.WriteLine("С открытыми дверями лифт не едет");
                return;
            }

            if (Floor == 1)
            {
                Console.WriteLine("Лифт уже на первом этаже");
                return;
            }

            Floor--;
            Console.WriteLine($"Лифт опустился на этаж {Floor}");
        }

        public void OpenDoor()
        {
            if (!DoorOpen)
            {
                DoorOpen = true;
                Console.WriteLine("Двери открыты");
            }
            else
            {
                Console.WriteLine("Двери уже были открыты.");
            }
        }

        public void CloseDoor()
        {
            if (DoorOpen)
            {
                DoorOpen = false;
                Console.WriteLine("Двери закрыты");
            }
            else
            {
                Console.WriteLine("Двери уже были закрыты");
            }
        }
    }

    class MoveUpCommand : ICommand
    {
        private Lift lift;

        public MoveUpCommand(Lift lift)
        {
            this.lift = lift;
        }

        public bool Execute()
        {
            if (lift.DoorOpen)
            {
                Console.WriteLine("Команда не выполнена");
                return false;
            }

            lift.MoveUp();
            return true;
        }

        public void Undo()
        {
            lift.MoveDown();
        }
    }

    class MoveDownCommand : ICommand
    {
        private Lift lift;

        public MoveDownCommand(Lift lift)
        {
            this.lift = lift;
        }

        public bool Execute()
        {
            if (lift.DoorOpen || lift.Floor == 1)
            {
                Console.WriteLine("Команда не выполнена");
                return false;
            }

            lift.MoveDown();
            return true;
        }

        public void Undo()
        {
            lift.MoveUp();
        }
    }

    class OpenDoorCommand : ICommand
    {
        private Lift lift;

        public OpenDoorCommand(Lift lift)
        {
            this.lift = lift;
        }

        public bool Execute()
        {
            if (lift.DoorOpen)
            {
                Console.WriteLine("Команда не выполнена");
                return false;
            }

            lift.OpenDoor();
            return true;
        }

        public void Undo()
        {
            lift.CloseDoor();
        }
    }

    class CloseDoorCommand : ICommand
    {
        private Lift lift;

        public CloseDoorCommand(Lift lift)
        {
            this.lift = lift;
        }

        public bool Execute()
        {
            if (!lift.DoorOpen)
            {
                Console.WriteLine("Команда не выполнена");
                return false;
            }

            lift.CloseDoor();
            return true;
        }

        public void Undo()
        {
            lift.OpenDoor();
        }
    }

    class CommandHistory
    {
        private Stack<ICommand> history = new Stack<ICommand>();

        public void SaveCommand(ICommand command)
        {
            history.Push(command);
        }

        public ICommand GetCommand()
        {
            if (history.Count == 0)
                return null;

            return history.Pop();
        }

        public void ClearHistory()
        {
            history.Clear();
        }
    }

    class LiftControl
    {
        private CommandHistory history = new CommandHistory();

        public void ExecuteCommand(ICommand command)
        {
            if (command.Execute())
            {
                history.SaveCommand(command);
            }
        }

        public void UndoLastCommand()
        {
            ICommand command = history.GetCommand();

            if (command == null)
            {
                Console.WriteLine("История пуста");
                return;
            }

            command.Undo();
            Console.WriteLine("Последняя команда отменена");
        }
    }

    class Command
    {
        public static void Run()
        {
            Lift lift = new Lift();
            LiftControl control = new LiftControl();

            control.ExecuteCommand(new MoveUpCommand(lift));
            control.ExecuteCommand(new MoveUpCommand(lift));
            control.ExecuteCommand(new OpenDoorCommand(lift));
            control.ExecuteCommand(new MoveUpCommand(lift));
            control.ExecuteCommand(new CloseDoorCommand(lift));

            Console.WriteLine("Отмена последней команды:");
            control.UndoLastCommand();

            Console.WriteLine("Отмена следующей команды:");
            control.UndoLastCommand();
        }
    }
}
