using System.Runtime.CompilerServices;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerMouseBehavior : MonoBehaviour
{
    [Header("Input")]
    private Mouse mouse = Mouse.current;
    private Camera cam;
    private FreeCamera freecam;

    [Header("Mouse Properties")]
    public Vector3 mouseWorldPos;
    public bool isDestinationValid;
    public GameObject mouseHitObject;
    private float cooldownTimer;
    public float cooldownTime = 2f;
    private HitRadiusObject hitRadiusObject;
    private bool canPress;

    [Header("Mouse State")]
    public MouseState currentMouseState;
    public enum MouseState
    {
        PressingRightClick,
        NotPressingRightClick
    }

    void Awake()
    {
        cam = FindAnyObjectByType<Camera>();
        freecam = FindAnyObjectByType<FreeCamera>();
        canPress = true;
        hitRadiusObject = FindAnyObjectByType<HitRadiusObject>();
    }

    void Update()
    {
        GetMousePosition();
        HandleMouseStateBehavior();
        HandleCursorStateTransition();
    }

    #region Mouse Checks

    void GetMousePosition()
    {
        if (mouse.leftButton.wasPressedThisFrame && canPress)
        {
            CheckInput();
            canPress = false; 
        }

        if (!canPress)
        {
            StartClickCoolDown();
        }
    }

    void StartClickCoolDown()
    {
        cooldownTimer += Time.deltaTime;

        if (cooldownTimer > cooldownTime)
        {
            canPress = true;
            cooldownTimer = 0f;
        }
    }

    void CheckInput()
    {
        Vector2 mousePosition = mouse.position.ReadValue();
        Ray testRay = cam.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(testRay, out RaycastHit hit))
        {
            if (hit.transform.CompareTag("Clickable") && !hitRadiusObject.isHitting)
            {
                mouseWorldPos = hit.point;
                isDestinationValid = true;
                var hitRadius = Instantiate(mouseHitObject, mouseWorldPos, Quaternion.identity);
            }
        }
        else if (hitRadiusObject.isHitting)
        {
            isDestinationValid = false;
        }
        else
        {
            isDestinationValid = false;
        }
    }

    #endregion

    #region Mouse State
    void HandleCursorStateTransition()
    {
        bool pressingRightButton = mouse.rightButton.isPressed;

        if (pressingRightButton)
            currentMouseState = MouseState.PressingRightClick;
        else
            currentMouseState = MouseState.NotPressingRightClick;
    }

    void HandlePressingState()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void HandleNotPressingState()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
    }

    void HandleMouseStateBehavior()
    {
        switch (currentMouseState)
        {
            case MouseState.PressingRightClick:
                HandlePressingState();
                break;

            case MouseState.NotPressingRightClick:
                HandleNotPressingState();
                break;
        }
    }
    #endregion
}
