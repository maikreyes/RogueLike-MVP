using Game.Core.States;

namespace Game.Tests.States
{
    public class FakeState : State<StateMachineTest>
    {
        public int EnterCount { get; private set; }
        public int ExitCount { get; private set; }

        public override void Enter()
        {
            EnterCount++;
        }

        public override void Exit()
        {
            ExitCount++;
        }

        public override void ToUpdate() { }
        public override void ToFixedUpdate() { }
        public override void ToLateUptade() { }
    }
}