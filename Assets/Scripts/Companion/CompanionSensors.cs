using UnityEngine;

public class CompanionSensors : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float fireLineDangerRadius = 1.2f; // Насколько близко к прицелу считается опасным
    [SerializeField] private float maxFireCheckDistance = 20f;  // Максимальная дальность учета выстрела

    private IAimProvider playerAim;
    private Transform playerTransform;

    public bool IsInDoorway { get; private set; }
    public bool IsInLineOfFire { get; private set; }
    public float DistanceToPlayer => playerTransform != null
        ? Vector3.Distance(transform.position, playerTransform.position)
        : 0f;

    public void Initialize(Transform player, IAimProvider aimProvider)
    {
        playerTransform = player;
        playerAim = aimProvider;
    }

    private void Update()
    {
        CheckLineOfFire();
    }

    private void CheckLineOfFire()
    {
        if (playerAim == null) return;

        Ray ray = playerAim.AimRay;
        Vector3 companionPos = transform.position + Vector3.up; // Проверяем на уровне груди

        // Вектор от игрока к напарнику
        Vector3 toCompanion = companionPos - ray.origin;

        // Проекция вектора на направление взгляда (насколько напарник "впереди" игрока)
        float projection = Vector3.Dot(toCompanion, ray.direction);

        // Если напарник позади игрока или слишком далеко — он не на линии огня
        if (projection <= 0 || projection > maxFireCheckDistance)
        {
            IsInLineOfFire = false;
            return;
        }

        // Ближайшая точка на линии прицела к напарнику
        Vector3 closestPointOnRay = ray.origin + ray.direction * projection;

        // Расстояние от напарника до линии прицела
        float distanceToRay = Vector3.Distance(companionPos, closestPointOnRay);

        IsInLineOfFire = distanceToRay < fireLineDangerRadius;
    }

    // Фиксация нахождения в дверном проеме через триггер
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Doorway"))
        {
            IsInDoorway = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Doorway"))
        {
            IsInDoorway = false;
        }
    }
}