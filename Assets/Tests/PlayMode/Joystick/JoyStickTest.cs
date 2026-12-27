using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.TestTools;

namespace Game.Tests
{
    public class JoyStickTest
    {

        //Necesary Components
        private GameObject m_canvasGo;
        private OnScreenStick m_stick;
        private InputAction m_move;

        [UnitySetUp]
        public IEnumerator SetUp()
        {

            m_canvasGo = new GameObject("Canvas", typeof(Canvas));

            var stickGo = new GameObject("Stick", typeof(RectTransform));
            stickGo.transform.SetParent(m_canvasGo.transform, false);

            m_stick = stickGo.AddComponent<OnScreenStick>();
            m_stick.movementRange = 50f;
            m_stick.controlPath = "<Gamepad>/leftStick";

            m_move = new InputAction(binding: "<Gamepad>/leftStick");
            m_move.Enable();

            yield return null;
        }

        [UnityTest]
        public IEnumerator Drag_ToTheRight_MovesRight()
        {

            var pointer = new PointerEventData(EventSystem.current)
            {
                position = new Vector2(100f, 100f)
            };

            m_stick.OnPointerDown(pointer);
            pointer.position += new Vector2(200f, 0f);
            m_stick.OnDrag(pointer);
            yield return null;

            Vector2 value = m_move.ReadValue<Vector2>();
            Assert.That(value.x, Is.EqualTo(1f).Within(0.01f));
            Assert.That(value.y, Is.EqualTo(0f).Within(0.01f));
        }

        [TearDown]
        public void TearDown()
        {
            m_move.Dispose();
            Object.Destroy(m_canvasGo);
        }
    }
}
