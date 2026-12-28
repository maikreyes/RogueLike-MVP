using NUnit.Framework;
using UnityEngine;
using Game.Core.Player;
using UnityEngine.TestTools;

namespace Game.Tests.PlayerTest
{
    public class PlayerTest
    {
        private GameObject m_playerGo;
        private PlayerSO m_playerSo;
        private PlayerStateMachine m_player;

        [SetUp]
        public void Setup()
        {
            m_playerGo = new GameObject("Player");


            m_player = m_playerGo.AddComponent<Game.Core.Player.PlayerStateMachine>();

        }

        [Test]
        public void PlayerInitStatsTest()
        {
            m_playerSo = ScriptableObject.CreateInstance<PlayerSO>();
            m_playerSo.MaxHealth = 100;
            m_playerSo.Armor = 0;
            m_playerSo.Force = 10;

            m_player.InitializeFromSO(m_playerSo);

            Assert.AreEqual(m_playerSo.MaxHealth, m_player.GetHealth());
            Assert.AreEqual(m_playerSo.Armor, m_player.GetArmor());
            Assert.AreEqual(m_playerSo.Force, m_player.GetForce());
        }

        [Test]
        public void InitializeFromSO_WhenNull_LogsErrorAndKeepsStatsAtZero()
        {
            const string expectedError = "Don't have a Player Scriptable Object";

            LogAssert.Expect(LogType.Error, expectedError);

            m_player.InitializeFromSO(null);

            Assert.AreEqual(0, m_player.GetHealth());
            Assert.AreEqual(0, m_player.GetArmor());
            Assert.AreEqual(0, m_player.GetForce());
        }

        [Test]
        public void PlayerTakeDamage_Without_Armor()
        {

            m_playerSo = ScriptableObject.CreateInstance<PlayerSO>();
            m_playerSo.MaxHealth = 100;
            m_playerSo.Armor = 0;
            m_playerSo.Force = 10;

            m_player.InitializeFromSO(m_playerSo);

            m_player.TakeDamage(20);

            Assert.AreEqual(80, m_player.GetCurrentHealth());

        }

        [Test]
        public void PlayerTakeDamage_With_Armor()
        {
            m_playerSo = ScriptableObject.CreateInstance<PlayerSO>();
            m_playerSo.MaxHealth = 100;
            m_playerSo.Armor = 10;
            m_playerSo.Force = 10;

            m_player.InitializeFromSO(m_playerSo);

            m_player.TakeDamage(20);

            Assert.AreEqual(93, Mathf.RoundToInt(m_player.GetCurrentHealth()));

        }

        [Test]
        public void PlayerTakeDamage_test_if_life_never_less_than_zero()
        {
            m_playerSo = ScriptableObject.CreateInstance<PlayerSO>();
            m_playerSo.MaxHealth = 100;
            m_playerSo.Armor = 0;
            m_playerSo.Force = 10;

            m_player.InitializeFromSO(m_playerSo);

            m_player.TakeDamage(110);

            Assert.AreEqual(0, Mathf.RoundToInt(m_player.GetCurrentHealth()));

        }

        [TearDown]
        public void TearDown()
        {
            if (m_playerGo != null)
            {
                Object.DestroyImmediate(m_playerGo);
            }

        }
    }
}