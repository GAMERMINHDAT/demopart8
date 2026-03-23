using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 10f;

    [Header("Touch Settings")]
    [Tooltip("Offset above finger so the ship is visible while playing on phone")]
    public Vector2 fingerOffset = new Vector2(0, 1.5f);

    [Tooltip("How fast the ship follows the finger (higher = more responsive, prevents teleport)")]
    public float touchFollowSpeed = 15f;

    [Header("Screen Bounds")]
    public float boundaryPadding = 0.5f;

    private Camera mainCamera;
    private Vector3 targetPosition;
    private bool isDragging;

    void Start()
    {
        mainCamera = Camera.main;
        targetPosition = transform.position;

        // Auto-create sprite if missing
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite == null)
        {
            sr.sprite = SpriteFactory.CreateTriangle(Color.cyan, true);
            sr.sortingOrder = 10;
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        // Mobile touch input
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            HandleTouchInput();
        }
        // Mouse input (editor testing)
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            HandleMouseInput();
        }
        // Keyboard input
        else
        {
            HandleKeyboardInput();
        }

        // Clamp within screen bounds
        ClampPosition();
    }

    void HandleTouchInput()
    {
        Vector2 touchPos = Touchscreen.current.primaryTouch.position.ReadValue();

        if (Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            isDragging = true;
        }

        if (isDragging)
        {
            UpdateTargetFromScreen(touchPos);
        }

        if (Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        // Smoothly move towards target (prevents teleport!)
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            touchFollowSpeed * Time.deltaTime
        );
    }

    void HandleMouseInput()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        UpdateTargetFromScreen(mousePos);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            touchFollowSpeed * Time.deltaTime
        );
    }

    void UpdateTargetFromScreen(Vector2 screenPos)
    {
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0));
        worldPos.z = 0;

        // Apply offset so fighter appears above finger
        worldPos.x += fingerOffset.x;
        worldPos.y += fingerOffset.y;

        targetPosition = worldPos;
    }

    void HandleKeyboardInput()
    {
        Vector2 move = Vector2.zero;
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1;

        Vector3 movement = new Vector3(move.x, move.y, 0).normalized * moveSpeed * Time.deltaTime;
        transform.position += movement;
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;

        float screenLeft = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).x + boundaryPadding;
        float screenRight = mainCamera.ViewportToWorldPoint(new Vector3(1, 0, 0)).x - boundaryPadding;
        float screenBottom = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).y + boundaryPadding;
        float screenTop = mainCamera.ViewportToWorldPoint(new Vector3(0, 1, 0)).y - boundaryPadding;

        pos.x = Mathf.Clamp(pos.x, screenLeft, screenRight);
        pos.y = Mathf.Clamp(pos.y, screenBottom, screenTop);

        transform.position = pos;
    }
}
