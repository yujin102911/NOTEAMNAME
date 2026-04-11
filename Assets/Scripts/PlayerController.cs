using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 5f;
    private Vector2 moveInput;
    private Vector2 lastFacingDirection = Vector2.down;
    private Rigidbody2D rb;

    [Header("상호작용 설정")]
    public float interactRange = 0.5f;
    public float interactOffset = 0.7f;
    public LayerMask interactableLayer;
    private InteractableObject currentInteractable;

    [Header("입력 설정")]
    public InputActionReference moveAction;
    public InputActionReference interactAction;

    #region Unity Lifecycle
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void Update()
    {
        // 이동 입력 처리
        moveInput = moveAction.action.ReadValue<Vector2>();
        if (moveInput.sqrMagnitude > 0.01)
            lastFacingDirection = moveInput.normalized;

        // 상호작용 오브젝트 감지
        CheckForInteractable();

        // 상호작용 버튼 입력 확인
        if (interactAction.action.WasPressedThisFrame())
            PerformInteraction();

    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * moveSpeed;
    }

    private void OnEnable()
    {
        if (moveAction != null)
        {
            moveAction.action.Enable();
        }
        if (interactAction != null)
        {
            interactAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.action.Disable();
        }
        if (interactAction != null)
        {
            interactAction.action.Disable();
        }
    }
    #endregion

    #region Private Methods
    private void CheckForInteractable()
    {
        Vector2 checkPoint = (Vector2)transform.position + (lastFacingDirection * interactOffset);

        Collider2D hit = Physics2D.OverlapCircle(checkPoint, interactRange, interactableLayer);

        if (hit != null)
        {
            InteractableObject newInteractable = hit.GetComponent<InteractableObject>();
            if (newInteractable != null && newInteractable != currentInteractable)
            {
                if (currentInteractable != null) currentInteractable.ShowUI(false);
                currentInteractable = newInteractable;
                currentInteractable.ShowUI(true);
            }
        }
        else
        {
            if (currentInteractable != null)
            {
                currentInteractable.ShowUI(false);
                currentInteractable = null;
            }
        }
    }

    private void PerformInteraction()
    {
        if (currentInteractable != null)
        {
            currentInteractable.Interact();
        }
        else
        {
            Debug.Log("상호작용을 할 대상이 없습니다");
        }
    }

    private void OnDrawGizmos()
    {
        Vector2 direction = Application.isPlaying ? lastFacingDirection : Vector2.down;
        Vector2 checkPoint = (Vector2)transform.position + (direction *  interactOffset);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(checkPoint, interactRange);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, checkPoint);
    }
    #endregion

}
