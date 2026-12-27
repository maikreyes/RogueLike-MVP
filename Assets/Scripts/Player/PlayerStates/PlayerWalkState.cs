using Game.Core.States;
using Game.Core.Utils;
using UnityEngine;

namespace Game.Core.Player
{
    public class PlayerWalkState : State<PlayerStateMachine>
    {

        private Rigidbody2D m_rb;
        private float m_speed = 5f;

        public override void Enter()
        {
            GameLogger.LogInfo(
                $"{nameof(PlayerWalkState).ToUpper()}",
                "Enter to Idle State"
                );

            m_rb = m_stateMachine.GetRb();
        }

        public override void Exit()
        {
            GameLogger.LogInfo(
                $"{nameof(PlayerWalkState).ToUpper()}",
                "Exit to Idle State"
                );
        }

        public override void ToFixedUpdate()
        {

            Vector2 movment = m_stateMachine.GetMovement() * m_speed * Time.fixedDeltaTime;

            m_rb.MovePosition(m_rb.position + movment);
        }

        public override void ToLateUpdate()
        {

        }

        public override void ToUpdate()
        {

        }
    }
}