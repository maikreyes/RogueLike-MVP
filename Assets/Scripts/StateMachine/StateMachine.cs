using System;
using System.Collections.Generic;
using UnityEngine;
using Game.Core.Utils;

namespace Game.Core.States
{
    public class StateMachine<T> : MonoBehaviour where T : StateMachine<T>
    {

        [Header("States")]
        public State<T> defaultState;
        private State<T> m_currentState;
        public List<State<T>> states = new List<State<T>>();
        private Dictionary<Type, State<T>> m_statesDictionary = new Dictionary<Type, State<T>>();

        [Header("Transitions")]
        private Dictionary<Type, List<Transition<T>>> m_transitions = new Dictionary<Type, List<Transition<T>>>();
        private List<Transition<T>> m_anyTransitions = new List<Transition<T>>();


        protected virtual void Awake()
        {
            if (defaultState == null)
            {
                GameLogger.LogError(
                    $"{typeof(T).Name.ToUpper()}",
                    "Don´t have default state"
                );

                return;
            }

            if (states == null || states.Count == 0)
            {
                GameLogger.LogError(
                    $"{typeof(T).Name.ToUpper()}",
                    $"States array is empty on {gameObject.name}"
                );
                return;
            }

            Initialize();

        }

        internal void Initialize()
        {

            GameLogger.LogInfo(
                $"{typeof(T).Name.ToUpper()}",
                "Initialize State Machine"
                );

            foreach (var state in states)
            {

                if (m_statesDictionary.ContainsKey(state.GetType())) continue;

                m_statesDictionary.Add(state.GetType(), state);
                state.Initialize((T)this);
            }

            m_currentState = defaultState;
            m_currentState.Enter();
        }

        //Transitions
        public void AddTransition(Type from, Type to, Func<bool> condition)
        {
            if (!m_transitions.TryGetValue(from, out var stateTransition))
            {
                stateTransition = new List<Transition<T>>();
                m_transitions[from] = stateTransition;
            }
            stateTransition.Add(new Transition<T>(to, condition));
        }

        public void AddAnyTransition(Type to, Func<bool> condition)
        {
            m_anyTransitions.Add(new Transition<T>(to, condition));
        }

        public void ChangeState(Type newState)
        {
            if (m_currentState != null && m_statesDictionary.TryGetValue(newState, out State<T> nextState))
            {
                if (m_currentState.GetType() == newState) return;
                m_currentState.Exit();
                m_currentState = nextState;
                m_currentState.Enter();

            }
        }

        internal Type CheckTransitions()
        {
            foreach (var transition in m_anyTransitions)
                if (transition.Condition()) return transition.To;

            if (m_currentState != null && m_transitions.TryGetValue(m_currentState.GetType(), out var currentTransitions))
            {
                foreach (var transition in currentTransitions)
                    if (transition.Condition()) return transition.To;
            }

            return null;
        }

        public int GetStatesCount()
        {
            return m_statesDictionary.Count;
        }
        public State<T> GetCurrentState()
        {
            return m_currentState;
        }

        void LateUpdate() => m_currentState.ToLateUpdate();

        internal void Update()
        {
            Type nextState = CheckTransitions();

            if (nextState != null)
            {
                ChangeState(nextState);
            }

            m_currentState?.ToUpdate();
        }

        void FixedUpdate() => m_currentState.ToFixedUpdate();


    }
}
