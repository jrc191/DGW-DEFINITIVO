using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DimensionalCamera : MonoBehaviour
{
    [Header("Configuración")]
    public float transitionDuration = 1.0f;

    [Header("Referencias de Posición")]
    // La posición de la cámara para el modo 3D (más cercana/angulada)
    public Transform perspectivePoint;
    // La posición de la cámara para el modo 2D (más lejana/cenital)
    public Transform orthographicPoint;

    [Header("Ajustes de Lente")]
    public float fieldOfView = 60f;
    public float orthoSize = 5f;

    private Camera cam;
    private bool is3D = true; // Empezamos en 3D por defecto (plantilla URP 3D)
    private Matrix4x4 orthoMatrix;
    private Matrix4x4 perspMatrix;

    void Start()
    {
        cam = GetComponent<Camera>();

        // 1. Pre-calculamos las matrices objetivo para no gastar CPU en runtime
        // Matriz Ortográfica (mantiene el tamaño constante)
        orthoMatrix = Matrix4x4.Ortho(
            -orthoSize * cam.aspect, orthoSize * cam.aspect,
            -orthoSize, orthoSize,
            cam.nearClipPlane, cam.farClipPlane);

        // Matriz de Perspectiva (tronco piramidal)
        perspMatrix = Matrix4x4.Perspective(
            fieldOfView,
            cam.aspect,
            cam.nearClipPlane, cam.farClipPlane);

        // Aseguramos el estado inicial
        cam.orthographic = false;
        is3D = true;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            StopAllCoroutines();
            StartCoroutine(SwitchDimension());
        }
    }

    private IEnumerator SwitchDimension()
    {
        is3D = !is3D; // Invertimos el estado

        // Definimos origen y destino de la matriz
        Matrix4x4 fromMatrix = cam.projectionMatrix;
        Matrix4x4 toMatrix = is3D ? perspMatrix : orthoMatrix;

        // Definimos origen y destino de la posición física (Dolly Zoom)
        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        Transform targetTransform = is3D ? perspectivePoint : orthographicPoint;

        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            float t = elapsed / transitionDuration;
            // Suavizado no lineal (SmoothStep) para evitar sensación robótica
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            // 1. Interpolación de Matrices (Matrix Lerp)
            Matrix4x4 newMatrix = new Matrix4x4();
            for (int i = 0; i < 16; i++)
            {
                newMatrix[i] = Mathf.Lerp(fromMatrix[i], toMatrix[i], smoothT);
            }
            cam.projectionMatrix = newMatrix;

            // 2. Interpolación Física (Posición y Rotación)
            transform.position = Vector3.Lerp(startPos, targetTransform.position, smoothT);
            transform.rotation = Quaternion.Lerp(startRot, targetTransform.rotation, smoothT);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Finalizar asegurando los valores exactos
        cam.projectionMatrix = toMatrix;
        transform.position = targetTransform.position;
        transform.rotation = targetTransform.rotation;
    }
}