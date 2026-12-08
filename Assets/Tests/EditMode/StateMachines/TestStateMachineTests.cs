using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.States
{
    public class TestStateMachineTests
    {

        private GameObject m_stateMachineGameObject;

        private StateMachineTest m_stateMachine;
        private IdleStateTest m_idleStateTest;
        private FakeState m_fakeState;

        [SetUp]
        public void SetUp()
        {
            m_stateMachineGameObject = new GameObject("StateMachineTest");

            m_stateMachine = m_stateMachineGameObject.AddComponent<StateMachineTest>();

            m_idleStateTest = m_stateMachineGameObject.AddComponent<IdleStateTest>();

            m_fakeState = m_stateMachineGameObject.AddComponent<FakeState>();

            m_stateMachine.defaultState = m_idleStateTest;



        }

        [Test]
        public void Initialize_WithDefaultState_CallsEnterOnce()
        {

            m_stateMachine.states.Add(m_idleStateTest);


            m_stateMachine.Initialice();

            Assert.AreEqual(1, m_idleStateTest.EnterCount);
        }

        [Test]
        public void Initialize_DontSaveDuplicates_CountStates()
        {
            m_stateMachine.states.Add(m_idleStateTest);
            m_stateMachine.states.Add(m_fakeState);

            //Duplicates
            m_stateMachine.states.Add(m_idleStateTest);
            m_stateMachine.states.Add(m_fakeState);

            m_stateMachine.Initialice();

            Assert.AreEqual(2, m_stateMachine.GetStatesCount());

        }

        [Test]
        public void ChangeState_FromDefaultStateToFakeState_CallsEnterAndExitOnBoth()
        {

            m_stateMachine.states.Add(m_idleStateTest);
            m_stateMachine.states.Add(m_fakeState);

            m_stateMachine.Initialice();

            m_stateMachine.ChangeState(m_fakeState.GetType().Name);
            m_stateMachine.ChangeState(m_idleStateTest.GetType().Name);

            Assert.AreEqual(1, m_fakeState.EnterCount);
            Assert.AreEqual(1, m_fakeState.ExitCount);
            Assert.AreEqual(2, m_idleStateTest.EnterCount);
            Assert.AreEqual(1, m_idleStateTest.ExitCount);
        }


        [TearDown]
        public void TearDown()
        {
            if (m_stateMachineGameObject != null)
            {
                Object.DestroyImmediate(m_stateMachineGameObject);
            }
        }

    }
}
