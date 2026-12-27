using UnityEngine;

namespace Game.Core.States
{
    public abstract class State<T> : MonoBehaviour where T : StateMachine<T>
    {

        protected T m_stateMachine;

        public void Initialize(T stateMachine)
        {
            m_stateMachine = stateMachine;
        }

        public abstract void Enter();
        public abstract void ToLateUpdate();
        public abstract void ToUpdate();
        public abstract void ToFixedUpdate();
        public abstract void Exit();

    }
}
