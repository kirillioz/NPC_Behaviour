using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem; // Подключаем New Input System!

public class SessionMetricsTracker : MonoBehaviour
{
    [Header("Observed Objects")]
    [SerializeField] private CompanionSensors sensors;
    [SerializeField] private NavMeshAgent agent;

    [Header("Run Info")]
    [SerializeField] private int currentRun = 1;
    [SerializeField] private const int TotalRuns = 5;

    // Метрики
    private float sessionTimer = 0f;
    private int doorwayBlockCount = 0;
    private int stuckCount = 0;
    private int fireEvasionCount = 0;

    // Внутренние таймеры для фиксации аномалий
    private float timeStoppedInDoorway = 0f;
    private float timeStuckMoving = 0f;
    private bool wasInLineOfFire = false;

    private void Update()
    {
        sessionTimer += Time.deltaTime;

        CheckDoorwayBlocking();
        CheckIfStuck();
        CheckFireEvasions();

        // New Input System: проверка нажатия клавиши R за текущий кадр
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            FinishAndNextRun();
        }
    }

    // Метрика 1: Блокировка дверного проема
    private void CheckDoorwayBlocking()
    {
        if (sensors.IsInDoorway && agent.velocity.magnitude < 0.2f)
        {
            timeStoppedInDoorway += Time.deltaTime;
            // Если стоит в дверях дольше 0.5 сек — это косяк
            if (timeStoppedInDoorway > 0.5f)
            {
                doorwayBlockCount++;
                timeStoppedInDoorway = 0f;
                Debug.LogWarning($"[Метрика] Зафиксирована блокировка двери! Всего: {doorwayBlockCount}");
            }
        }
        else
        {
            timeStoppedInDoorway = 0f;
        }
    }

    // Метрика 2: Застревание (агент хочет идти, но физически не двигается)
    private void CheckIfStuck()
    {
        if (!agent.isStopped && agent.hasPath && agent.velocity.magnitude < 0.1f)
        {
            timeStuckMoving += Time.deltaTime;
            // Если пытается идти, но стоит на месте больше 1.5 сек — застрял в геометрии
            if (timeStuckMoving > 1.5f)
            {
                stuckCount++;
                timeStuckMoving = 0f;
                Debug.LogError($"[Метрика] Бот застрял в стене! Всего: {stuckCount}");
            }
        }
        else
        {
            timeStuckMoving = 0f;
        }
    }

    // Метрика 3: Успешное распознавание попадания под прицел
    private void CheckFireEvasions()
    {
        if (sensors.IsInLineOfFire && !wasInLineOfFire)
        {
            fireEvasionCount++;
            wasInLineOfFire = true;
        }
        else if (!sensors.IsInLineOfFire)
        {
            wasInLineOfFire = false;
        }
    }

    // Переход к следующему прогону
    private void FinishAndNextRun()
    {
        Debug.Log($"=== РЕЗУЛЬТАТЫ ПРОГОНА {currentRun}/{TotalRuns} ===");
        Debug.Log($"Время прогона: {sessionTimer:F1} сек");
        Debug.Log($"Блокировок дверей: {doorwayBlockCount}");
        Debug.Log($"Застреваний: {stuckCount}");
        Debug.Log($"Уклонений от огня: {fireEvasionCount}");

        if (currentRun < TotalRuns)
        {
            currentRun++;
            doorwayBlockCount = 0;
            stuckCount = 0;
            fireEvasionCount = 0;
            sessionTimer = 0f;
        }
        else
        {
            Debug.Log("Все 5 прогонов успешно завершены! Данные собраны для отчета.");
        }
    }

    // Отрисовка красивой панели статистики прямо в игре
    private void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 320, 200), $"<b>ТЕСТИРОВАНИЕ ИИ (Прогон {currentRun}/{TotalRuns})</b>");

        GUI.Label(new Rect(20, 40, 300, 25), $"Время сессии: {sessionTimer:F1} сек");
        GUI.Label(new Rect(20, 65, 300, 25), $"Блокировок дверей: <color=yellow>{doorwayBlockCount}</color>");
        GUI.Label(new Rect(20, 90, 300, 25), $"Застреваний в стенах: <color=red>{stuckCount}</color>");
        GUI.Label(new Rect(20, 115, 300, 25), $"Уходов с линии огня: <color=green>{fireEvasionCount}</color>");

        GUI.Label(new Rect(20, 150, 300, 25), "<i>Нажми [R] для завершения прогона</i>");

        if (GUI.Button(new Rect(20, 175, 180, 25), "След. прогон (Reset)"))
        {
            FinishAndNextRun();
        }
    }
}