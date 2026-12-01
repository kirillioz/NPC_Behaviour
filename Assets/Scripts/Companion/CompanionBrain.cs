using UnityEngine;
using UnityEngine.AI;

public enum CompanionState
{
    EvadeFire,     // Правило 1: Уйти с линии огня
    ClearDoorway, // Правило 2: Очистить дверной проем
    YieldSpace,   // Правило 3: Уступаем дорогу (игрок слишком близко)
    IdleComfort,  // Правило 4: Зона комфорта, стоим
    Follow,       // Правило 5: Обычное следование
    Sprint,       // Правило 6: Догоняем бегом
}

[RequireComponent(typeof(NavMeshAgent))]
public class CompanionBrain : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private CompanionSensors sensors;
    [SerializeField] private Transform playerTransform;

    [Header("Speeds")]
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float sprintSpeed = 6.5f;
    [SerializeField] private float evadeSpeed = 5f;

    [Header("Follow Settings")]
    [SerializeField] private float followOffsetSide = 1.5f;   // Смещение вбок от игрока
    [SerializeField] private float followOffsetBehind = 2.5f; // Смещение позади игрока

    [Header("Debug Info")]
    [SerializeField] private CompanionState currentState;

    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        // Инициализируем сенсоры через интерфейс IAimProvider игрока
        if (playerTransform != null)
        {
            var aimProvider = playerTransform.GetComponent<PlayerRoot>()?.AimProvider;
            sensors.Initialize(playerTransform, aimProvider);
        }
    }

    private void Update()
    {
        if (playerTransform == null) return;

        EvaluateRules();
    }

    private void EvaluateRules()
    {
        float dist = sensors.DistanceToPlayer;

        // ПРАВИЛО 1: Уход с линии огня (высший приоритет безопасности)
        if (sensors.IsInLineOfFire)
        {
            SetState(CompanionState.EvadeFire);
            EvadeLineOfFire();
            return;
        }

        // ПРАВИЛО 2: Не стоять в дверях (если внутри двери — обязаны двигаться)
        if (sensors.IsInDoorway)
        {
            SetState(CompanionState.ClearDoorway);
            MoveTo(GetDesiredFollowPosition(), sprintSpeed);
            return;
        }

        // ПРАВИЛО 3: Игрок подошел вплотную (< 2м) — уступаем место
        if (dist < 2.0f)
        {
            SetState(CompanionState.YieldSpace);
            YieldPersonalSpace();
            return;
        }

        // ПРАВИЛО 4: Зона комфорта (2м - 3.5м) — отдыхаем
        if (dist >= 2.0f && dist <= 3.5f)
        {
            SetState(CompanionState.IdleComfort);
            agent.isStopped = true;
            return;
        }

        // ПРАВИЛО 5: Обычное следование (3.5м - 8м)
        if (dist > 3.5f && dist <= 8.0f)
        {
            SetState(CompanionState.Follow);
            MoveTo(GetDesiredFollowPosition(), walkSpeed);
            return;
        }

        // ПРАВИЛО 6: Сильное отставание (> 8м) — спринт
        if (dist > 8.0f)
        {
            SetState(CompanionState.Sprint);
            MoveTo(GetDesiredFollowPosition(), sprintSpeed);
        }
    }

    // Идеальная точка позади и сбоку от игрока (чтобы не упираться в затылок)
    private Vector3 GetDesiredFollowPosition()
    {
        return playerTransform.position
               - playerTransform.forward * followOffsetBehind
               + playerTransform.right * followOffsetSide;
    }

    private void MoveTo(Vector3 target, float speed)
    {
        agent.isStopped = false;
        agent.speed = speed;
        agent.SetDestination(target);
    }

    // Логика уступки места: делаем шаг назад/вбок от игрока
    private void YieldPersonalSpace()
    {
        agent.isStopped = false;
        agent.speed = walkSpeed;

        Vector3 pushDirection = (transform.position - playerTransform.position).normalized;
        Vector3 yieldTarget = transform.position + pushDirection * 2f;

        agent.SetDestination(yieldTarget);
    }

    // Логика ухода от прицела: делаем резкий отскок вбок
    private void EvadeLineOfFire()
    {
        agent.isStopped = false;
        agent.speed = evadeSpeed;

        // Выбираем сторону (вправо относительно взгляда игрока)
        Vector3 evadeDirection = playerTransform.right;

        // Если справа препятствие или стена, можно шагнуть влево
        Vector3 evadeTarget = transform.position + evadeDirection * 2.5f;

        agent.SetDestination(evadeTarget);
    }

    private void SetState(CompanionState newState)
    {
        currentState = newState;
    }
}