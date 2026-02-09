#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;

public class PlaygroundFixer : MonoBehaviour
{
    [MenuItem("Tools/🔧 Arreglar Playground (2D Top-Down)")]
    static void FixScene()
    {
        // 1. ARREGLAR LA CÁMARA
        Camera cam = Camera.main;
        if (cam != null)
        {
            Undo.RecordObject(cam.transform, "Fix Camera Position");
            Undo.RecordObject(cam, "Fix Camera Settings");

            cam.transform.position = new Vector3(0, 0, -10);
            cam.transform.rotation = Quaternion.identity; // Rotación 0,0,0
            cam.orthographic = true;
            cam.orthographicSize = 5; // Un buen zoom por defecto

            Debug.Log("✅ Cámara ajustada a 2D estricto.");
        }

        // 2. ARREGLAR EL GRID (MUNDO)
        Grid grid = FindObjectOfType<Grid>();
        if (grid != null)
        {
            Undo.RecordObject(grid.transform, "Fix Grid Rotation");

            // Quitamos esa rotación de 90 grados que causaba problemas
            grid.transform.position = Vector3.zero;
            grid.transform.rotation = Quaternion.identity; // Rotación 0,0,0

            Debug.Log("✅ Grid (Suelo/Paredes) enderezado a 0,0,0.");
        }

        // 3. ARREGLAR LA GRAVEDAD
        // Esto cambia la configuración del proyecto para que no caigas al vacío
        if (Physics2D.gravity != Vector2.zero)
        {
            Physics2D.gravity = Vector2.zero;
            Debug.Log("✅ Gravedad desactivada (ahora es Top-Down).");
        }

        // 4. LIMPIEZA DE TILES FANTASMA (Intento automático)
        GameObject paredes = GameObject.Find("Paredes");
        if (paredes != null)
        {
            Tilemap tilemapParedes = paredes.GetComponent<Tilemap>();
            if (tilemapParedes != null)
            {
                tilemapParedes.CompressBounds();
                Debug.Log("✅ Límites del mapa de paredes comprimidos.");
            }
        }

        Debug.Log("🎉 ¡LISTO! Tu escena ahora es 100% 2D compatible.");
    }
}
#endif