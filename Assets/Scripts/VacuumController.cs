using UnityEngine;
using UnityEngine.InputSystem;

public class VacuumController : MonoBehaviour
{

  InputAction movement;
  Vector2 vacPos;

  LayerMask groundLayer;

  void Start()
  {
    movement = InputSystem.actions.FindAction("VacuumMovement");
    groundLayer = LayerMask.GetMask("Ground");
  }

  void Update()
  {
    MoveToMousePos();
  }

  private void MoveToMousePos()
  {
    Vector2 mouse = movement.ReadValue<Vector2>();
    Ray camCastPoint = Camera.main.ScreenPointToRay(mouse);
    RaycastHit hit;
    if (Physics.Raycast(camCastPoint, out hit, Mathf.Infinity, groundLayer))
    {
      transform.position = hit.point;
    }
  }
}
