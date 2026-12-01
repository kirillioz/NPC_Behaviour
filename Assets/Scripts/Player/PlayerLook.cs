using UnityEngine;

public class PlayerLook : MonoBehaviour, IAimProvider
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float sensitivity = 0.15f;
    [SerializeField] private float maxPitch = 85f;
    [SerializeField] private float minPitch = -85f;

    private float pitch = 0f; // Угол наклона вверх/вниз

    // Реализация IAimProvider для ИИ напарника
    public Ray AimRay => new Ray(
        cameraTransform != null ? cameraTransform.position : transform.position,
        cameraTransform != null ? cameraTransform.forward : transform.forward
    );

    public void Rotate(Vector2 deltaMouse)
    {
        // 1. Поворот всего тела влево-вправо (Yaw)
        float yaw = deltaMouse.x * sensitivity;
        transform.Rotate(Vector3.up * yaw);

        // 2. Наклон камеры вверх-вниз (Pitch) с фиксацией углов
        pitch -= deltaMouse.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    private void OnDrawGizmos()
    {
        // Отрисовка линии огня в окне редактора (красный луч на 15м)
        Gizmos.color = Color.red;
        Gizmos.DrawRay(AimRay.origin, AimRay.direction * 15f);
    }

}
