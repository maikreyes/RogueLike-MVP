using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.States
{
    public class StateMachine<T> : MonoBehaviour where T : StateMachine<T>
    {

        [Header("States")]
        public State<T> defaultState;
        private State<T> m_currentState;
        public List<State<T>> states = new List<State<T>>();
        private string[] m_statesNames;
        private Dictionary<string, State<T>> m_statesDictionary = new Dictionary<string, State<T>>();


        private void Awake()
        {
            Initialice();
        }

        internal void Initialice()
        {
            m_statesNames = new string[states.Count];

            for (int i = 0; i < states.Count; i++)
            {

                if (states[i] == null) continue;

                m_statesNames[i] = states[i].GetType().Name;

                if (!m_statesDictionary.ContainsKey(m_statesNames[i]))
                {
                    m_statesDictionary.Add(m_statesNames[i], states[i]);
                }
            }

            m_currentState = defaultState;


            m_currentState.Initialice(this);
        }

        public void ChangeState(string stateName)
        {
            if (m_statesDictionary.TryGetValue(stateName, out State<T> s))
            {
                m_currentState.Exit();
                m_currentState = s;
                m_currentState.Enter();
            }
            else
            {
                Debug.LogError($"The state {stateName} don´t exists");
            }
        }

        public int GetStatesCount()
        {
            return m_statesDictionary.Count;
        }

        void LateUpdate()
        {
            m_currentState.ToLateUptade();
        }

        void Update()
        {
            m_currentState.ToUpdate();
        }

        void FixedUpdate()
        {
            m_currentState.ToFixedUpdate();
        }


    }
}
