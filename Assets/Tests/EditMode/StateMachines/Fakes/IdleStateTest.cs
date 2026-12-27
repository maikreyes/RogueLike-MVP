using Game.Core.States;
using Game.Core.Utils;

namespace Game.Tests.States
{
    public class IdleStateTest : State<StateMachineTest>
    {
        public int EnterCount { get; private set; }
        public int ExitCount { get; private set; }

        public override void Enter()
        {
            GameLogger.LogInfo($"{typeof(IdleStateTest).Name.ToUpper()}", $"Enter to {typeof(IdleStateTest).Name.ToUpper()}");
            EnterCount++;
        }

        public override void Exit()
        {
            GameLogger.LogInfo($"{typeof(IdleStateTest).Name.ToUpper()}", $"Exit to {typeof(IdleStateTest).Name.ToUpper()}");
            ExitCount++;
        }

        public override void ToUpdate() { }
        public override void ToFixedUpdate() { }

        public override void ToLateUpdate() { }
    }
}