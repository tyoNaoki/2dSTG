using UnityEngine;
using UnityEngine.InputSystem;
using Unity.STG.Game;

namespace Unity.STG.Player
{
    public struct InputInfo
    {
        public bool inputDown;
        public bool inputUp;
        public bool inputHeld;
    }

    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerInputHandler : MonoBehaviour
    {
        public static PlayerInputHandler s_InputHandler { get; private set; }

        private GameInputs m_GameInputs;
        private Vector2 m_MoveInputValue;

        private InputInfo m_InputLeft;
        private InputInfo m_InputRight;

        public bool m_CanInput { get; set; }

        private void Awake()
        {
            // Actionスクリプトのインスタンス生成
            m_GameInputs = new GameInputs();

            // Actionイベント登録
            m_GameInputs.Game.MoveAxis.started += OnMove;
            m_GameInputs.Game.MoveAxis.performed += OnMove;
            m_GameInputs.Game.MoveAxis.canceled += OnMove;

            m_GameInputs.Game.LeftButton.performed += OnPressLeftButton;
            m_GameInputs.Game.LeftButton.canceled += OnPressLeftButton;

            m_GameInputs.Game.RightButton.performed += OnPressRightButton;
            m_GameInputs.Game.RightButton.canceled += OnPressRightButton;

            //有効化
            m_GameInputs.Enable();

            m_CanInput = true;
            s_InputHandler = this;
        }

        // Start is called before the first frame update
        void Start()
        {
            
            //Cursor.lockState = CursorLockMode.Confined;
            //Cursor.visible = false;
        }

        private void Update()
        {
            if (!m_InputLeft.inputHeld && m_InputLeft.inputDown)
            {
                m_InputLeft.inputHeld = true;
            }else if (m_InputLeft.inputHeld && m_InputLeft.inputDown)
            {
                m_InputLeft.inputDown = false;
            }

            if (!m_InputRight.inputHeld && m_InputRight.inputDown)
            {
                m_InputRight.inputHeld = true;
            }
            else if (m_InputRight.inputHeld && m_InputRight.inputDown)
            {
                m_InputRight.inputDown = false;
            }
        }

        public bool CanProcessInput()
        {
            return m_CanInput;
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            // Moveアクションの入力取得
            m_MoveInputValue = context.ReadValue<Vector2>();
        }

        private void OnPressLeftButton(InputAction.CallbackContext context)
        {

            if (context.performed) {
                m_InputLeft.inputDown = true;
                m_InputLeft.inputHeld = false;
                m_InputLeft.inputUp = false;
            }
            if (context.canceled) {
                m_InputLeft.inputDown = false;
                m_InputLeft.inputHeld = false;
                m_InputLeft.inputUp = true;
            }
        }

        private void OnPressRightButton(InputAction.CallbackContext context)
        {

            if (context.performed)
            {
                m_InputRight.inputDown = true;
                m_InputRight.inputHeld = false;
                m_InputRight.inputUp = false;
            }
            if (context.canceled)
            {
                m_InputRight.inputDown = false;
                m_InputRight.inputHeld = false;
                m_InputRight.inputUp = true;
            }
        }

        public Vector3 GetAxisInput()
        {
            if (CanProcessInput())
            {
                // constrain move input to a maximum magnitude of 1, otherwise diagonal movement might exceed the max move speed defined
                return Vector3.ClampMagnitude(m_MoveInputValue, 1);
            }

            return Vector3.zero;
        }

        public InputInfo GetInputLeft()
        {
            return m_InputLeft;
        }

        public InputInfo GetInputRight()
        {
            return m_InputRight;
        }

    }
}
