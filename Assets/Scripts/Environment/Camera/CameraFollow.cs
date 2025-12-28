using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Alvo a seguir")]
    public Transform target;       // Player
    public float smoothSpeed = 0.15f;
    public Vector3 offset;

    [Header("Limites da câmera")]
    public bool limitCamera = true;
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;

    [Header("Controle de eixo vertical")]
    public bool followY = false;   // Seguir o Player na vertical (Fase 2)
    public float verticalFollowSmooth = 0.05f;

    private float halfCamWidth;
    private float halfCamHeight;
    private float currentY;

    void Start()
    {
        Camera cam = GetComponent<Camera>();
        halfCamHeight = cam.orthographicSize;
        halfCamWidth = halfCamHeight * cam.aspect;

        // Guarda posição inicial da câmera no eixo Y
        currentY = transform.position.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        // Suavização horizontal
        float smoothX = Mathf.Lerp(transform.position.x, desiredPosition.x, smoothSpeed);

        // Suavização vertical apenas se followY estiver ligado
        if (followY)
            currentY = Mathf.Lerp(currentY, desiredPosition.y, verticalFollowSmooth);

        // Limites da câmera
        if (limitCamera)
        {
            smoothX = Mathf.Clamp(smoothX, minX + halfCamWidth, maxX - halfCamWidth);

            if (followY)
                currentY = Mathf.Clamp(currentY, minY + halfCamHeight, maxY - halfCamHeight);
        }

        // Aplica posição final da câmera
        transform.position = new Vector3(
            smoothX,
            followY ? currentY : transform.position.y,
            transform.position.z
        );
    }
}
