using UnityEngine;

public class GridMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Transform movePoint;
    public LayerMask obstacles; // Aquí asignaste "Paredes"

    // --- NUEVO: Variables para la mecánica de Pared ---
    public bool isMerged = false; // ¿Estamos hechos pintura?
    private Vector2 wallDirection; // ¿Hacia dónde está la pared? (Arriba, Abajo, etc.)

    void Start()
    {
        movePoint.parent = null;
        // Asegurar que el Z sea consistente (para 2D)
        movePoint.position = new Vector3(movePoint.position.x, movePoint.position.y, transform.position.z);
    }

    void Update()
    {
        // Movimiento suave hacia el punto destino
        transform.position = Vector3.MoveTowards(
            transform.position,
            movePoint.position,
            moveSpeed * Time.deltaTime
        );

        // Solo actuamos si ya estamos en el destino (Grid)
        if (Vector3.Distance(transform.position, movePoint.position) <= .05f)
        {
            // --- NUEVO: Detectar Input para Fusionarse (Tecla E) ---
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (isMerged)
                {
                    DetachFromWall(); // Salir de la pared
                }
                else
                {
                    TryMergeWall(); // Intentar entrar
                }
            }

            // --- Lógica de Movimiento ---
            if (!isMerged)
            {
                HandleNormalMovement(); // Caminar normal
            }
            else
            {
                HandleWallMovement(); // Caminar como pintura
            }
        }
    }

    void HandleNormalMovement()
    {
        // Obtener input en 2D (sin Z)
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Evitar movimiento diagonal (prioridad horizontal)
        if (Mathf.Abs(horizontal) > 0.1f)
        {
            Vector3 movement = new Vector3(horizontal, 0f, 0f);

            // Comprobar colisión con OverlapCircle
            Collider2D hit = Physics2D.OverlapCircle(
                movePoint.position + movement,
                .2f,
                obstacles
            );

            if (hit == null)
            {
                // Mantener Z constante (importante para 2D)
                Vector3 newPos = movePoint.position + movement;
                newPos.z = transform.position.z; // Mantener Z original
                movePoint.position = newPos;
            }
        }
        // Movimiento Vertical (solo si no hay movimiento horizontal)
        else if (Mathf.Abs(vertical) > 0.1f)
        {
            Vector3 movement = new Vector3(0f, vertical, 0f);

            Collider2D hit = Physics2D.OverlapCircle(
                movePoint.position + movement,
                .2f,
                obstacles
            );

            if (hit == null)
            {
                Vector3 newPos = movePoint.position + movement;
                newPos.z = transform.position.z; // Mantener Z original
                movePoint.position = newPos;
            }
        }
    }

    // --- NUEVO: Lógica de Pared ---
    void TryMergeWall()
    {
        // Lanzamos rayitos pequeños en cruz para ver si tenemos una pared pegada
        if (CheckWall(Vector2.up)) Merge(Vector2.up);
        else if (CheckWall(Vector2.down)) Merge(Vector2.down);
        else if (CheckWall(Vector2.right)) Merge(Vector2.right);
        else if (CheckWall(Vector2.left)) Merge(Vector2.left);
    }

    bool CheckWall(Vector2 dir)
    {
        // Convertir dirección Vector2 a Vector3 para el cálculo
        Vector3 dir3D = new Vector3(dir.x, dir.y, 0);

        // Comprueba si hay obstáculo a 1 casilla de distancia
        return Physics2D.OverlapCircle(
            movePoint.position + dir3D,
            0.2f,
            obstacles
        );
    }

    void Merge(Vector2 dir)
    {
        isMerged = true;
        wallDirection = dir;

        // VISUAL: Cambiar color para indicar que somos pintura (luego pondremos sprite)
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = new Color(1, 1, 1, 0.5f);
        }
        Debug.Log("¡Fusionado con pared en dirección: " + dir + "!");
    }

    void DetachFromWall()
    {
        isMerged = false;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.white; // Color normal
        }
        Debug.Log("¡Despegado de la pared!");
    }

    void HandleWallMovement()
    {
        // Si la pared está Arriba o Abajo, solo nos movemos Izquierda/Derecha
        if (wallDirection == Vector2.up || wallDirection == Vector2.down)
        {
            float horizontal = Input.GetAxisRaw("Horizontal");

            if (Mathf.Abs(horizontal) > 0.1f)
            {
                Vector3 nextStep = new Vector3(horizontal, 0f, 0f);

                // Comprobar que SIGUE habiendo pared a la que agarrarse
                Vector3 checkPosition = movePoint.position + nextStep;
                Vector3 wallCheckPos = checkPosition + new Vector3(wallDirection.x, wallDirection.y, 0);

                if (Physics2D.OverlapCircle(wallCheckPos, 0.2f, obstacles))
                {
                    // Mantener Z constante
                    Vector3 newPos = movePoint.position + nextStep;
                    newPos.z = transform.position.z;
                    movePoint.position = newPos;
                }
            }
        }
        // Si la pared está a los lados, solo nos movemos Arriba/Abajo
        else if (wallDirection == Vector2.right || wallDirection == Vector2.left)
        {
            float vertical = Input.GetAxisRaw("Vertical");

            if (Mathf.Abs(vertical) > 0.1f)
            {
                Vector3 nextStep = new Vector3(0f, vertical, 0f);

                // Comprobar que SIGUE habiendo pared a la que agarrarse
                Vector3 checkPosition = movePoint.position + nextStep;
                Vector3 wallCheckPos = checkPosition + new Vector3(wallDirection.x, wallDirection.y, 0);

                if (Physics2D.OverlapCircle(wallCheckPos, 0.2f, obstacles))
                {
                    // Mantener Z constante
                    Vector3 newPos = movePoint.position + nextStep;
                    newPos.z = transform.position.z;
                    movePoint.position = newPos;
                }
            }
        }
    }

    bool CheckWallAtPosition(Vector3 pos, Vector2 dir)
    {
        // Verifica si en la posición a la que voy, sigue existiendo la pared
        Vector3 wallCheckPos = pos + new Vector3(dir.x, dir.y, 0);
        return Physics2D.OverlapCircle(wallCheckPos, 0.2f, obstacles);
    }

    // --- Método para debug visual ---
    void OnDrawGizmosSelected()
    {
        if (movePoint != null)
        {
            // Dibujar el punto de movimiento
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(movePoint.position, 0.2f);

            // Dibujar dirección de la pared si estamos fusionados
            if (isMerged)
            {
                Gizmos.color = Color.cyan;
                Vector3 wallPos = movePoint.position + new Vector3(wallDirection.x, wallDirection.y, 0);
                Gizmos.DrawLine(movePoint.position, wallPos);
                Gizmos.DrawWireSphere(wallPos, 0.1f);
            }
        }
    }
}