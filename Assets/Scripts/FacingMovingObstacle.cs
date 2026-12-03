using UnityEngine;
using DG.Tweening;

/// <summary>
/// Igual que MovingObstacle (va y vuelve con un tween), pero el obstáculo
/// se orienta hacia donde se está moviendo en cada momento.
/// </summary>
public class FacingMovingObstacle : MonoBehaviour
{
    // OJO: los valores nuevos se añaden al final para no cambiar los ya guardados en la escena
    public enum FacingMode
    {
        RotateToDirection, // 2D: gira en Z hacia donde va (solo usa los ejes X e Y)
        FlipHorizontal,    // Se da la vuelta 180° en Y según vaya a izquierda o derecha (solo usa X)
        LookAtDirection    // 3D: mira hacia donde va en cualquier eje (X, Y y Z)
    }

    [Header("Movement")]
    [SerializeField] private Vector3 movement = new Vector3(0, 3f, 0);
    [SerializeField] private float duration = 2f;
    [SerializeField] private float delay = 0f;

    [Header("Facing")]
    [SerializeField] private FacingMode facingMode = FacingMode.RotateToDirection;
    // RotateToDirection: hacia dónde mira el modelo sin girar (+X = 0, +Y = 90, -X = 180, -Y = -90)
    [SerializeField] private float modelFacingAngle = 0f;
    // FlipHorizontal: si el modelo mira a la derecha por defecto
    [SerializeField] private bool modelFacesRight = true;
    // LookAtDirection: eje local del modelo que es su "frente" (adelante = 0,0,1 | derecha = 1,0,0 | arriba = 0,1,0)
    [SerializeField] private Vector3 modelFrontAxis = Vector3.forward;
    // Grados por segundo al girar (0 = giro instantáneo)
    [SerializeField] private float turnSpeed = 720f;

    private Quaternion initialRotation;
    private Quaternion targetRotation;
    private Vector3 lastPosition;

    private void Start()
    {
        initialRotation = transform.rotation;
        targetRotation = initialRotation;
        lastPosition = transform.position;

        // Empieza ya mirando hacia donde va a ir
        Vector3 firstDirection = transform.parent ? transform.parent.TransformVector(movement) : movement;
        targetRotation = GetRotationFor(firstDirection);
        transform.rotation = targetRotation;

        transform.DOLocalMove(transform.localPosition + movement, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetDelay(delay)
            .SetLink(gameObject);
    }

    private void LateUpdate()
    {
        Vector3 delta = transform.position - lastPosition;
        lastPosition = transform.position;

        // Si está casi parado (extremos del recorrido o delay) se mantiene la orientación anterior
        if (delta.sqrMagnitude > 1e-6f)
        {
            targetRotation = GetRotationFor(delta);
        }

        transform.rotation = turnSpeed > 0f
            ? Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime)
            : targetRotation;
    }

    private Quaternion GetRotationFor(Vector3 direction)
    {
        switch (facingMode)
        {
            case FacingMode.FlipHorizontal:
                {
                    // Si va casi en vertical (o en Z), conserva el lado al que ya miraba
                    if (Mathf.Abs(direction.x) < 1e-3f) return targetRotation;

                    bool goingRight = direction.x > 0f;
                    return goingRight == modelFacesRight
                        ? initialRotation
                        : Quaternion.Euler(0f, 180f, 0f) * initialRotation;
                }

            case FacingMode.LookAtDirection:
                {
                    Vector3 dir = direction.normalized;

                    // Si va justo en vertical, "arriba" no sirve de referencia: usamos Z
                    Vector3 up = Mathf.Abs(Vector3.Dot(dir, Vector3.up)) > 0.999f ? Vector3.forward : Vector3.up;

                    // LookRotation apunta el eje Z local hacia dir; la segunda rotación
                    // lleva el "frente" real del modelo hasta ese eje Z
                    return Quaternion.LookRotation(dir, up) * Quaternion.FromToRotation(modelFrontAxis, Vector3.forward);
                }

            default: // RotateToDirection
                {
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - modelFacingAngle;
                    return Quaternion.Euler(0f, 0f, angle) * initialRotation;
                }
        }
    }
}