using UnityEngine;


public class controlPlayer : MonoBehaviour
{
    [SerializeField] private bool UsarGetAxisRaw = true;
    [SerializeField] private Transform camara;
    [SerializeField] private float VelocidadMovimiento = 5f;
    private CharacterController controlador;

    private Vector3 velocidadVertical;

    [SerializeField] private float gravedad = -9f;

    public Transform EnElPiso;
    public float DistanciaPiso;
    public LayerMask MascaraPiso;
    public bool EstaEnPiso;
    public float salto = 2f;
    void Start()
    {

    }

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
    }

    void Update()
    {
        float ValorHorizontal = UsarGetAxisRaw ? Input.GetAxisRaw("Horizontal") : Input.GetAxis("Horizontal");
        float ValorVertical = UsarGetAxisRaw ? Input.GetAxisRaw("Vertical") : Input.GetAxis("Vertical");

        Vector3 adelanteCamara = camara.forward;
        Vector3 derechaCamara = camara.right;

        adelanteCamara.y = 0f;
        derechaCamara.y = 0f;

        adelanteCamara.Normalize();
        derechaCamara.Normalize();

        Vector3 direccionplano = (derechaCamara * ValorHorizontal + adelanteCamara * ValorVertical);

        if (direccionplano.sqrMagnitude > 0.0001f)
            direccionplano.Normalize();

        Vector3 desplazamientoXZ = direccionplano * (VelocidadMovimiento * Time.deltaTime);

        controlador.Move(desplazamientoXZ);

        // Salto
        EstaEnPiso = Physics.CheckSphere(EnElPiso.position, DistanciaPiso, MascaraPiso);
        if (Input.GetButtonDown("Jump") && EstaEnPiso)
        {
            velocidadVertical.y = Mathf.Sqrt(salto * -2f * gravedad);
        }

        AplicarGravedad();
    }

    private void AplicarGravedad()
    {
        velocidadVertical.y += gravedad * Time.deltaTime;
        controlador.Move(velocidadVertical * Time.deltaTime);

        if (controlador.isGrounded && velocidadVertical.y > 0)
        {
            velocidadVertical.y = -2f;
        }
    }
}