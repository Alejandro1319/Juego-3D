using UnityEngine;

public class EnemigoMovimiento : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadCorrer = 4f;
    public float velocidadRotacion = 250f;

    [Header("Deteccion")]
    public Transform jugador;
    public float distanciaDeteccion = 8f;

    [Header("Gravedad")]
    public CharacterController controlador;
    public float gravedad = -9f;

    private Vector3 velocidadVertical;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (controlador == null)
            controlador = GetComponent<CharacterController>();

        Debug.Log("Animator Controller: " + animator.runtimeAnimatorController);
    }

    void Update()
    {
        // GRAVEDAD
        if (controlador.isGrounded && velocidadVertical.y < 0)
        {
            velocidadVertical.y = -2f;
        }

        velocidadVertical.y += gravedad * Time.deltaTime;
        controlador.Move(velocidadVertical * Time.deltaTime);

        // LOGICA DE PERSECUCION
        if (jugador == null)
        {
            PonerIdle();
            return;
        }

        float distancia = Vector3.Distance(transform.position, jugador.position);
        Debug.Log("Distancia: " + distancia);

        if (distancia <= distanciaDeteccion)
        {
            PerseguirJugador();
        }
        else
        {
            PonerIdle();
        }
    }

    void PerseguirJugador()
    {
        Vector3 dir = (jugador.position - transform.position).normalized;
        dir.y = 0;

        Quaternion rotFinal = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            rotFinal,
            velocidadRotacion * Time.deltaTime
        );

        float angulo = Vector3.Angle(transform.forward, dir);
        Debug.Log("Ángulo: " + angulo);

        if (angulo > 10f)
        {
            Debug.Log("ROTANDO - Speed = 0.5");
            animator.SetFloat("Speed", 0.5f);
        }
        else
        {
            Debug.Log("CORRIENDO - Speed = 1.0");
            animator.SetFloat("Speed", 1f);

            Vector3 movimiento = transform.forward * velocidadCorrer * Time.deltaTime;
            controlador.Move(movimiento);
        }

        Debug.Log("Speed actual: " + animator.GetFloat("Speed"));
    }

    void PonerIdle()
    {
        Debug.Log("IDLE - Speed = 0");
        animator.SetFloat("Speed", 0f);
    }
}