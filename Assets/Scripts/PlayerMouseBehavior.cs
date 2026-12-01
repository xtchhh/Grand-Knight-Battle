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

    [Header("Mouse Properties")]
    public Vector3 mouseWorldPos;
    public bool isDestinationValid;
    public GameObject mouseHitObject;
    private float cooldownTimer;
    public float cooldownTime = 3f;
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
        canPress = true;
        hitRadiusObject = FindAnyObjectByType<HitRadiusObject>();
    }

    void Update()
    {
        GetMousePosition();
        HandleStateTransition();
        TestRayCast();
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
            HandleClickCoolDown();
        }
    }

    void HandleClickCoolDown()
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
            if (hit.transform.CompareTag("Clickable"))
            {
                mouseWorldPos = hit.point;
                isDestinationValid = true;
                var hitRadius = Instantiate(mouseHitObject, mouseWorldPos, Quaternion.identity);
            }
            else
            {
                isDestinationValid = false;
            }
        }
    }

    void TestRayCast()
    {
        float distance = 10f;

        if (Physics.Raycast(mouseWorldPos, Vector3.up, out RaycastHit hit, distance))
        {
            if (hit.transform.GetComponent<Army>())
            {
                isDestinationValid = false;
            }
        }
    }

    #endregion

    #region Mouse State
    void HandleStateTransition()
    {
        bool pressingRightButton = mouse.rightButton.isPressed;

        if (pressingRightButton)
            HandlePressingState();
        else
            HandleNotPressingState();
    }

    void HandlePressingState()
    {
        currentMouseState = MouseState.PressingRightClick;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void HandleNotPressingState()
    {
        currentMouseState = MouseState.NotPressingRightClick;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
    }
    #endregion
}
