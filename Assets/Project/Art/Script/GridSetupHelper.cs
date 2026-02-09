using UnityEngine;

public class GridSetupHelper : MonoBehaviour
{
    public float gridSize = 1f;

    void Start()
    {
        // Asegurar que todos los objetos estén alineados al grid en X-Z
        Vector3 pos = transform.position;
        pos.x = Mathf.Round(pos.x / gridSize) * gridSize;
        pos.z = Mathf.Round(pos.z / gridSize) * gridSize; // Cambiado de Y a Z
        transform.position = pos;

        Debug.Log($"Objeto {name} alineado a grid: {pos}");
    }

    void OnDrawGizmos()
    {
        // Dibujar grid en el editor
        Gizmos.color = new Color(1, 1, 1, 0.1f);

        Vector3 currentPos = transform.position;
        currentPos.x = Mathf.Round(currentPos.x / gridSize) * gridSize;
        currentPos.z = Mathf.Round(currentPos.z / gridSize) * gridSize; // Cambiado de Y a Z

        Gizmos.DrawWireCube(currentPos, new Vector3(gridSize, 0.1f, gridSize)); // Ajustado para X-Z
    }
}