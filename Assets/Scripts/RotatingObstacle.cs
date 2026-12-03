using UnityEngine;
using DG.Tweening;

public class RotatingObstacle : MonoBehaviour
{
    [Header("Rotation")]
    [Tooltip("Grados que rota en cada eje (X, Y, Z) en cada ciclo, sumados a su rotación inicial")]
    [SerializeField] private Vector3 rotation = new Vector3(0f, 360f, 0f);
    [SerializeField] private float duration = 2f;
    [SerializeField] private float delay = 0f;

    [Header("Loop")]
    [Tooltip("-1 = infinito")]
    [SerializeField] private int loops = -1;
    [Tooltip("Restart: repite el giro desde el inicio | Yoyo: va y vuelve | Incremental: suma el giro en cada ciclo")]
    [SerializeField] private LoopType loopType = LoopType.Restart;
    [SerializeField] private Ease ease = Ease.Linear;

    private void Start()
    {
        transform.DOLocalRotate(rotation, duration, RotateMode.FastBeyond360)
            .SetRelative(true)
            .SetEase(ease)
            .SetLoops(loops, loopType)
            .SetDelay(delay)
            .SetLink(gameObject);
    }
}
