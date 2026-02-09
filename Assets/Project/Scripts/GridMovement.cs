using UnityEngine;

public class GridMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Velocidad visual
    public Transform movePoint;  // El punto invisible que perseguimos
    public LayerMask obstacles;  // Qué capas son paredes

    void Start()
    {
        // Soltamos el punto guía para que no se mueva pegado al jugador
        movePoint.parent = null;
    }

    void Update()
    {
        // 1. Mover al jugador hacia el punto guía
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, moveSpeed * Time.deltaTime);

        // 2. Comprobar si ya hemos llegado (o estamos muy cerca)
        if (Vector3.Distance(transform.position, movePoint.position) <= .05f)
        {
            // Solo nos movemos si pulsamos teclas
            if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) == 1f)
            {
                // Comprobamos si hay pared en la siguiente casilla horizontal
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f), .2f, obstacles))
                {
                    movePoint.position += new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f);
                }
            }
            else if (Mathf.Abs(Input.GetAxisRaw("Vertical")) == 1f)
            {
                // Comprobamos si hay pared en la siguiente casilla vertical
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0f, Input.GetAxisRaw("Vertical"), 0f), .2f, obstacles))
                {
                    movePoint.position += new Vector3(0f, Input.GetAxisRaw("Vertical"), 0f);
                }
            }
        }
    }
}