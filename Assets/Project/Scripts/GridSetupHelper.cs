using UnityEngine;

public class GridSetupHelper : MonoBehaviour
{
    public float gridSize = 1f;

    void Start()
    {
        // Asegurar que todos los objetos con este script estén alineados al grid
        Vector3 pos = transform.position;
        pos.x = Mathf.Round(pos.x / gridSize) * gridSize;
        pos.y = Mathf.Round(pos.y / gridSize) * gridSize;
        transform.position = pos;

        Debug.Log($"Objeto {name} alineado a grid: {pos}");
    }

    void OnDrawGizmos()
    {
        // Dibujar grid en el editor
        Gizmos.color = new Color(1, 1, 1, 0.1f);

        Vector3 currentPos = transform.position;
        currentPos.x = Mathf.Round(currentPos.x / gridSize) * gridSize;
        currentPos.y = Mathf.Round(currentPos.y / gridSize) * gridSize;

        Gizmos.DrawWireCube(currentPos, new Vector3(gridSize, gridSize, 0.1f));
    }
}