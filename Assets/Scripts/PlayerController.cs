using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // VARIABLES PÚBLICAS

    [Header("Velocidades")]
    public float rotationSpeed = 110f;      // Velocidad de giro
    public float moveSpeed = 9f;        // Velocidad de avance

    // VARIABLES PRIVADAS
    
    private CharacterController cc;         // Guardar el componente 'CharacterController' del 'Player'


    // EN EL INICIO

    void Start()
    {
        cc = GetComponent<CharacterController>();      // Buscar el 'CharacterController' y guardarlo en la variable 'cc'
    }


    void Update()
    {
        // INPUT JUGADOR

        float h = Input.GetAxis("Horizontal");      // Giro: A/D o flechas izquierda/derecha
        float v = Input.GetAxis("Vertical");        // Desplazamiento: W/S o flechas arriba/abajo

        
        // ROTACION DEL PERSONAJE

        float yaw = h * rotationSpeed * Time.deltaTime;        // Valor de giro independiente de los FPS (deltaTime)
        transform.Rotate(0f, yaw, 0f);                         // Rotación sobre eje Y


        // MOVIMIENTO DEL PERSONAJE

        Vector3 localMove = Vector3.forward * v * moveSpeed * Time.deltaTime;     // Movimiento según velocidad e independiente de los FPS (deltaTime)
        Vector3 worldMove = transform.TransformDirection(localMove);              // Conversión del movimiento para que siga la dirección en la que mira el jugador


        // MOVIMIENTO CON CHARACTERCONTROLLER

        cc.Move(worldMove);       // Pedir al 'CharacterController' que mueva al 'Player' según el vector calculado
    }
}