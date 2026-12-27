
using Game.Core.States;
using Game.Core.Utils;
using UnityEngine;

namespace Game.Core.Player
{
    public class PlayerIdleState : State<PlayerStateMachine>
    {
        public override void Enter()
        {
            GameLogger.LogInfo(
                $"{typeof(PlayerIdleState).Name.ToUpper()}",
                "Enter to Idle State"
                );
        }

        public override void Exit()
        {
            GameLogger.LogInfo(
                $"{typeof(PlayerIdleState).Name.ToUpper()}",
                "Exit to Idle State"
                );
        }

        public override void ToFixedUpdate()
        {

        }

        public override void ToLateUpdate()
        {

        }

        public override void ToUpdate()
        {

        }
    }
}

