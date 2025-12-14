using UnityEngine;

public class ControlPlayer2 : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadMovimiento = 5f;
    public float velocidadRotacion = 250f;

    [Header("Salto")]
    public CharacterController controlador;
    public Transform EnElPiso;
    public float DistanciaPiso = 0.2f;
    public LayerMask MascaraPiso;
    public float gravedad = -9f;
    public float salto = 2f;

    private Vector3 velocidadVertical;
    private bool EstaEnPiso;

    private Animator animator;
    private float x, y;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (controlador == null)
            controlador = GetComponent<CharacterController>();
    }

    void Update()
    {
        // INPUT
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");

        // ROTACION
        if (x != 0)
            transform.Rotate(0, x * velocidadRotacion * Time.deltaTime, 0);

        // MOVIMIENTO (solo Z)
        Vector3 movimiento = transform.forward * y * velocidadMovimiento * Time.deltaTime;

        // APLICAR movimiento horizontal con CharacterController
        controlador.Move(movimiento);

        // -----------------------------------
        // SALTO IGUAL QUE EL PRIMER CODIGO
        // -----------------------------------
        EstaEnPiso = Physics.CheckSphere(EnElPiso.position, DistanciaPiso, MascaraPiso);

        if (Input.GetButtonDown("Jump") && EstaEnPiso)
        {
            velocidadVertical.y = Mathf.Sqrt(salto * -2f * gravedad);
        }

        velocidadVertical.y += gravedad * Time.deltaTime;
        controlador.Move(velocidadVertical * Time.deltaTime);

        if (controlador.isGrounded && velocidadVertical.y < 0)
        {
            velocidadVertical.y = -2f;
        }

        // ANIMACIONES
        if (animator != null)
        {
            animator.SetFloat("VeX", x);
            animator.SetFloat("VeY", y);
        }
    }
}
