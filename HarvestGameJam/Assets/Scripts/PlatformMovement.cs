using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlatformMovement : MonoBehaviour
{
    [SerializeField] float minX = -7.5f, maxX = 7.5f;
    [SerializeField] float followSpeed = 22f;

    Rigidbody2D rb;
    Camera cam;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }

    void FixedUpdate()
    {
        float target = cam.ScreenToWorldPoint(Input.mousePosition).x;
        target = Mathf.Clamp(target, minX, maxX);

        float x = Mathf.MoveTowards(rb.position.x, target, followSpeed * Time.fixedDeltaTime);
        rb.MovePosition(new Vector2(x, rb.position.y));
    }

}
