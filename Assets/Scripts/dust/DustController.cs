using UnityEngine;
using UnityEngine.InputSystem;

public class DustController : MonoBehaviour
{
  [SerializeField] float movSpeed;
  InputAction movementAction;

  void Start()
  {
    movementAction = InputSystem.actions.FindAction("DustMovement");
  }

  void Update()
  {
    Vector2 movInput = movementAction.ReadValue<Vector2>();

    Vector3 movDirection = new Vector3(movInput.x, 0f, movInput.y);
    Vector3 movement = movDirection * movSpeed * Time.deltaTime;

    transform.Translate(movement);
  }
}
