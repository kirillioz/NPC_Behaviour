using UnityEngine;

public class PlayerRoot : MonoBehaviour
{
    [SerializeField] private PlayerController mover;
    [SerializeField] private PlayerLook look;

    private IInputService inputService;

    private void Awake()
    {
        inputService = new NewInputSystemReader();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        mover.Move(inputService.MoveAxis);
        look.Rotate(inputService.LookAxis);
    }

    // Предоставляем наружу доступ к IAimProvider
    public IAimProvider AimProvider => look;
}