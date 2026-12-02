using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Camera mainCamera;
    private Rigidbody2D rb;

    private Vector2 mousePosition;

    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -4f;
    public float maxY = 4f;

    void Start()
    {
        mainCamera = Camera.main;

        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Mouse.current != null)
        {
            Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

            Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);

            float x = Mathf.Clamp(
                mouseWorldPosition.x,
                minX,
                maxX
            );

            float y = Mathf.Clamp(
                mouseWorldPosition.y,
                minY,
                maxY
            );

            mousePosition = new Vector2(x, y);
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(mousePosition);
    }
}