using Game.Core.States;
using Game.Core.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Game.Core.Player
{
    public class PlayerStateMachine : StateMachine<PlayerStateMachine>
    {

        public static PlayerStateMachine Instance { get; private set; }

        [Header("Player Configurations")]
        public PlayerSO playerSO;

        [Header("Player Stats")]
        private int m_maxHealth;
        private float m_currentHealth;
        private int m_armor;
        private int m_force;

        [Header("Physics Player Components")]
        [SerializeField]
        private Rigidbody2D m_rb;
        private Vector2 m_movement;

        protected override void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                Instance = this;
                DontDestroyOnLoad(this);
                base.Awake();
                if (!TryInitializePhysicsComponents()) return;
                InitializeFromSO(playerSO);

                AddAnyTransition(typeof(PlayerWalkState), () => m_movement != Vector2.zero);
                AddAnyTransition(typeof(PlayerIdleState), () => m_movement == Vector2.zero);

            }
        }

        //Initializers

        public void InitializeFromSO(PlayerSO playerSo)
        {
            playerSO = playerSo;

            if (playerSO == null)
            {
                Debug.LogError("Don't have a Player Scriptable Object");
                return;
            }

            m_maxHealth = playerSO.MaxHealth;
            m_armor = playerSO.Armor;
            m_force = playerSO.Force;

            m_currentHealth = m_maxHealth;

        }

        private bool TryInitializePhysicsComponents()
        {
            if (m_rb == null && !gameObject.TryGetComponent(out m_rb))
            {
                GameLogger.LogError(
                   $"{nameof(PlayerStateMachine).ToUpper()}",
                   "Don't have a RigidBody 2D"
               );
#if UNITY_EDITOR
                EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                return false;
            }

            return true;
        }

        //Getters

        public int GetArmor() => m_armor;
        public int GetForce() => m_force;
        public int GetHealth() => m_maxHealth;
        public float GetCurrentHealth() => m_currentHealth;
        public Rigidbody2D GetRb() => m_rb;
        public Vector2 GetMovement() => m_movement;

        public void TakeDamage(int damage)
        {
            int currentArmor = GetArmor();

            float realDamage = damage * (1f - (currentArmor / (currentArmor + 5f)));

            m_currentHealth -= realDamage;

            if (m_currentHealth < 0) m_currentHealth = 0;
        }

        public void OnMove(InputAction.CallbackContext ctx)
        {
            m_movement = ctx.ReadValue<Vector2>();
        }


        void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }


    }
}
