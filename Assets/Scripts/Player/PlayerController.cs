using UnityEngine;
using UnityEngine.InputSystem.XR;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _walkSpeed = 10f;
    [SerializeField] private float _gravityValue = -9.81f;

    private CharacterController _controller;
    private Vector3 _verticalVelocity;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    public void Move(Vector2 inputDirection)
    {
        // 1. Обработка нахождения на земле
        if (_controller.isGrounded && _verticalVelocity.y < 0)
        {
            _verticalVelocity.y = -2f;
        }

        // 2. Преобразуем 2D ввод относительно направления взгляда тела игрока
        Vector3 direction = transform.right * inputDirection.x + transform.forward * inputDirection.y;
        _controller.Move(direction * _walkSpeed * Time.deltaTime);

        // 3. Расчет гравитации
        _verticalVelocity.y += _gravityValue * Time.deltaTime;
        _controller.Move(_verticalVelocity * Time.deltaTime);
    }
}
