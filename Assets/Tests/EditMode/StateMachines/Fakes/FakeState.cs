using Game.Core.States;
using Game.Core.Utils;
namespace Game.Tests.States
{
    public class FakeState : State<StateMachineTest>
    {
        public int EnterCount { get; private set; }
        public int ExitCount { get; private set; }

        public override void Enter()
        {

            GameLogger.LogInfo($"{typeof(FakeState).Name.ToUpper()}", $"Enter to {typeof(FakeState).Name.ToUpper()}");

            EnterCount++;
        }

        public override void Exit()
        {
            GameLogger.LogInfo($"{typeof(FakeState).Name.ToUpper()}", $"Exit to {typeof(FakeState).Name.ToUpper()}");
            ExitCount++;
        }

        public override void ToUpdate() { }
        public override void ToFixedUpdate() { }
        public override void ToLateUpdate() { }
    }
}