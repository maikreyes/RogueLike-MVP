using System;
using UnityEngine;

namespace Game.Core.Player
{
    public class Player : MonoBehaviour
    {
        public PlayerSO PlayerSo;

        private int m_maxHealt;
        private int m_armor;
        private int m_force;
        private float m_currentHealth;

        private void Awake()
        {
            InitializeFromSO(PlayerSo);
        }

        public void InitializeFromSO(PlayerSO playerSo)
        {
            PlayerSo = playerSo;

            if (PlayerSo == null)
            {
                Debug.LogError("Don't have a Player Scriptable Object");
                return;
            }

            m_maxHealt = PlayerSo.MaxHealth;
            m_armor = PlayerSo.Armor;
            m_force = PlayerSo.Force;

            m_currentHealth = m_maxHealt;
        }

        public int GetArmor() => m_armor;
        public int GetForce() => m_force;
        public int GetHealth() => m_maxHealt;
        public float GetCurrentHealth() => m_currentHealth;

        public void TakeDamage(int damage)
        {

            int currentArmor = GetArmor();

            float realDamage = damage * (1f - (currentArmor / (currentArmor + 5f)));

            m_currentHealth -= realDamage;
        }


        private void Start()
        {

        }
    }
}
