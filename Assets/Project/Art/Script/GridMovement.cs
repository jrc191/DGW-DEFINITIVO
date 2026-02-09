using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem; // Necesario para el nuevo Input System
using System.Collections;

public class GridMovement : MonoBehaviour
{
    [Header("Configuración")]
    public float moveSpeed = 5f;
    public Tilemap floorTilemap; // Arrastra aquí tu Tilemap "Suelo"
    public LayerMask obstacleLayer; // Selecciona aquí la capa "Paredes"

    private bool isMoving = false;
    private Vector2 inputVector;
    private Vector3 targetPosition;

    // Referencias
    private Animator animator;
    private InputSystem_Actions controls; // Tu clase de Inputs generada

    void Awake()
    {
        animator = GetComponent<Animator>();
        controls = new InputSystem_Actions();
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();
    }

    void Start()
    {
        // Alineamos al jugador al centro de su celda inicial al empezar
        SnapToGrid();
    }

    void Update()
    {
        // 1. Si ya nos estamos moviendo, no leemos input nuevo hasta terminar
        if (isMoving) return;

        // 2. Leer input (WASD / Flechas)
        inputVector = controls.Player.Move.ReadValue<Vector2>();

        // 3. Si hay input, intentamos movernos
        if (inputVector.magnitude > 0)
        {
            // Convertimos el input (ej: 0.8, 0) a una dirección de Grid pura (1, 0)
            Vector3Int direction = GetGridDirection(inputVector);

            if (direction != Vector3Int.zero)
            {
                // Actualizamos animación para que mire al lado correcto
                UpdateAnimation(direction);

                // Calculamos la celda destino
                Vector3Int currentCell = floorTilemap.WorldToCell(transform.position);
                Vector3Int targetCell = currentCell + direction;

                // Verificamos si podemos pasar
                if (CanMove(targetCell))
                {
                    StartCoroutine(MoveRoutine(targetCell));
                }
            }
        }
        else
        {
            animator.SetBool("IsMoving", false);
        }
    }

    // Convierte el input analógico o digital en direcciones cardinales estrictas (Arriba, Abajo, Izq, Der)
    Vector3Int GetGridDirection(Vector2 input)
    {
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            return input.x > 0 ? Vector3Int.right : Vector3Int.left;
        }
        else
        {
            return input.y > 0 ? Vector3Int.up : Vector3Int.down;
        }
    }

    bool CanMove(Vector3Int targetCell)
    {
        // Obtenemos el centro del mundo de la celda destino (X, Y, 0)
        Vector3 targetWorldPos = floorTilemap.GetCellCenterWorld(targetCell);

        // Lanzamos un pequeño círculo sensor en esa posición
        // Radio 0.2f es suficiente para detectar si hay pared en el centro del tile
        Collider2D hit = Physics2D.OverlapCircle(targetWorldPos, 0.2f, obstacleLayer);

        // Si choca con algo (hit no es null), NO podemos movernos
        return hit == null;
    }

    IEnumerator MoveRoutine(Vector3Int targetCell)
    {
        isMoving = true;
        animator.SetBool("IsMoving", true);

        // Destino exacto en el mundo
        targetPosition = floorTilemap.GetCellCenterWorld(targetCell);

        while ((transform.position - targetPosition).sqrMagnitude > 0.001f)
        {
            // Movemos el transform suavemente hacia el destino
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null; // Esperar al siguiente frame
        }

        // Aseguramos posición final exacta
        transform.position = targetPosition;
        isMoving = false;
    }

    void UpdateAnimation(Vector3Int direction)
    {
        animator.SetFloat("MoveX", direction.x);
        animator.SetFloat("MoveY", direction.y);
    }

    public void SnapToGrid()
    {
        Vector3Int cell = floorTilemap.WorldToCell(transform.position);
        transform.position = floorTilemap.GetCellCenterWorld(cell);
    }
}