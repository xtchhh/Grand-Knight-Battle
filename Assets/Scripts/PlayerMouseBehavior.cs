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
    private string target = "Clickable";

    [Header("Mouse Properties")]
    public Vector3 mouseWorldPos { get; private set; }
    public bool isDestinationValid { get; private set; }
    public bool isAttackValid {get; private set; }
    private bool canPress = true;
    private float cooldownTimer;
    public float cooldownTime = 3f;

    [Header("Mouse Misc")]
    public GameObject mouseHitObject;
    public HitRadiusObject hitRadiusObject;
    private Crusader_Army playerArmy;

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
        hitRadiusObject = FindAnyObjectByType<HitRadiusObject>();
        playerArmy = FindAnyObjectByType<Crusader_Army>();
    }

    void Update()
    {
        GetMousePosition();
        HandleStateTransition();
        Foo();
    }

    #region Mouse Checks

    void GetMousePosition()
    {
        if (mouse.leftButton.wasPressedThisFrame && canPress)
        {
            CheckInput(target);
            CheckAttackInput(target);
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

    void CheckInput(string target)
    {
        Vector2 mousePosition = mouse.position.ReadValue();
        Ray testRay = cam.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(testRay, out RaycastHit hit))
        {
            if (hit.transform.CompareTag(target))
            {
                mouseWorldPos = hit.point;
                isDestinationValid = true;
                isAttackValid = false;
                canPress = false;
                var hitRadius = Instantiate(mouseHitObject, mouseWorldPos, Quaternion.identity);
            }
        }
    }

    void CheckAttackInput(string target)
    {
        Vector2 mousePosition = mouse.position.ReadValue();
        Ray testRay = cam.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(testRay, out RaycastHit hit))
        {
            if (hit.transform.GetComponent<Skeleton_Army>())
            {
                mouseWorldPos = new Vector3(hit.point.x, 0f, hit.point.z);
                isAttackValid = true;
                isDestinationValid = false;
                //canPress = false;
            }
        }
    }

    void Foo()
    {
        float distance = Vector3.Distance(mouseWorldPos, playerArmy.transform.position);

        if (distance < 10f || playerArmy.currentState == Crusader_Army.ArmyState.Attacking)
        {
            isDestinationValid = false;
            isAttackValid = false;
        }

        if (playerArmy.currentState == Crusader_Army.ArmyState.Attacking)
        {
            canPress = false;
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
