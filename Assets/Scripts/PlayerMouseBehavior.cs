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
    public GameObject hitObject;
    private float cooldownTimer;
    public float cooldownTime = 2f;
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
            cooldownTimer += Time.deltaTime;

            if (cooldownTimer > cooldownTime)
            {
                canPress = true;
                cooldownTimer = 0f;
            }
        }
    }

    void CheckInput()
    {
        var mousePosition = mouse.position.ReadValue();
        GameObject hitRadius = null;
        float rayDistance = 3f;

        Ray testRay = cam.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(testRay, out RaycastHit hit))
        {
            if (hit.transform.CompareTag("Clickable"))
            {
                mouseWorldPos = hit.point;
                isDestinationValid = true;
                hitRadius = Instantiate(hitObject, mouseWorldPos, Quaternion.identity);
            }
        }
        else if (Physics.Raycast(hitRadius.transform.position, Vector3.up, out RaycastHit hitInfo, rayDistance))
        {
            if (hitInfo.transform.GetComponent<Army>())
            {
                isDestinationValid = false;
                Destroy(hitRadius);
            }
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
