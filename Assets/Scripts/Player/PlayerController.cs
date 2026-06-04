using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float suavidad = 0.1f;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 velocidadActual = Vector2.zero;
    private Vector2 inputMovimiento;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        inputMovimiento.x = Input.GetAxisRaw("Horizontal");
        inputMovimiento.y = Input.GetAxisRaw("Vertical");

        inputMovimiento = inputMovimiento.normalized;
    }

    void FixedUpdate()
    {
        Vector2 objetivo = inputMovimiento * velocidad;

        rb.velocity = Vector2.SmoothDamp(rb.velocity, objetivo, ref velocidadActual, suavidad);
    }
}