

using UnityEngine;

namespace Game.Core.States
{
    public abstract class State<T> : MonoBehaviour where T : StateMachine<T>
    {

        private StateMachine<T> m_stateMachine;

        public void Initialice(StateMachine<T> stateMachine)
        {
            m_stateMachine = stateMachine;
            Enter();
        }

        public abstract void Enter();
        public abstract void ToLateUptade();
        public abstract void ToUpdate();
        public abstract void ToFixedUpdate();
        public abstract void Exit();

    }
}
