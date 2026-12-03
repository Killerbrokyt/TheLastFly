using UnityEngine;

public class IdleCameraZoom : MonoBehaviour
{
    [SerializeField] private PlayerMovement player;
    [Tooltip("Cámara de Cinemachine más cercana y con mayor prioridad que la normal. Debe empezar desactivada")]
    [SerializeField] private GameObject closeCamera;
    [SerializeField] private float idleSeconds = 3f;

    private void Update()
    {
        bool shouldZoom = player.IdleTime >= idleSeconds;

        if (closeCamera.activeSelf != shouldZoom)
        {
            closeCamera.SetActive(shouldZoom);
        }
    }
}
