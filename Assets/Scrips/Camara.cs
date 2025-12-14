using UnityEngine;
using UnityEngine.Jobs;

public class Camera : MonoBehaviour
{
    public float sensibilidad = 100;
    public Transform Player;

    public float RotacionHorizontal;
    public float RotacionVertical;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float ValorX = Input.GetAxis("Mouse X") * sensibilidad * Time.deltaTime;
        float ValorY = Input.GetAxis("Mouse Y") * sensibilidad * Time.deltaTime;

        RotacionHorizontal += ValorX;
        RotacionVertical -= ValorY;

        transform.localRotation = Quaternion.Euler(RotacionVertical, 0f, 0f);

        Player.Rotate(Vector3.up * ValorX);
    }
}