using Game.Core.Utils;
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

        private bool m_changeState = false;
        private bool m_changeToFacke = false;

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


            m_stateMachine.Initialize();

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

            m_stateMachine.Initialize();

            Assert.AreEqual(2, m_stateMachine.GetStatesCount());

        }

        [Test]
        public void ChangeState_FromDefaultStateToFakeState_CallsEnterAndExitOnBoth()
        {

            m_stateMachine.states.Add(m_idleStateTest);
            m_stateMachine.states.Add(m_fakeState);

            m_stateMachine.Initialize();

            m_stateMachine.ChangeState(m_fakeState.GetType());
            m_stateMachine.ChangeState(m_idleStateTest.GetType());

            Assert.AreEqual(1, m_fakeState.EnterCount);
            Assert.AreEqual(1, m_fakeState.ExitCount);
            Assert.AreEqual(2, m_idleStateTest.EnterCount);
            Assert.AreEqual(1, m_idleStateTest.ExitCount);
        }

        [Test]
        public void ChangeState_UsingTransitions_CallsEnterAndExitOnBoth()
        {
            m_stateMachine.states.Add(m_idleStateTest);
            m_stateMachine.states.Add(m_fakeState);

            m_stateMachine.Initialize();

            m_stateMachine.AddTransition(typeof(IdleStateTest), typeof(FakeState), () => m_changeState == true);
            m_stateMachine.AddTransition(typeof(FakeState), typeof(IdleStateTest), () => m_changeState == false);

            m_changeState = !m_changeState;
            m_stateMachine.Update();
            Assert.AreEqual(m_fakeState, m_stateMachine.GetCurrentState());

            m_changeState = !m_changeState;
            m_stateMachine.Update();
            Assert.AreEqual(m_idleStateTest, m_stateMachine.GetCurrentState());

            Assert.AreEqual(1, m_fakeState.EnterCount);
            Assert.AreEqual(1, m_fakeState.ExitCount);
            Assert.AreEqual(2, m_idleStateTest.EnterCount);
            Assert.AreEqual(1, m_idleStateTest.ExitCount);
        }

        [Test]
        public void ChangeState_UsingAnyState_ChangeCurrentState()
        {
            m_stateMachine.states.Add(m_idleStateTest);
            m_stateMachine.states.Add(m_fakeState);

            m_stateMachine.Initialize();

            m_stateMachine.AddAnyTransition(typeof(FakeState), () => m_changeToFacke != false);

            Assert.AreEqual(m_idleStateTest, m_stateMachine.GetCurrentState());

            m_changeToFacke = !m_changeToFacke;
            m_stateMachine.Update();

            Assert.AreEqual(m_fakeState, m_stateMachine.GetCurrentState());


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
