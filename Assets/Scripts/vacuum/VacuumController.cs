using UnityEngine;
using UnityEngine.InputSystem;

public class VacuumController : MonoBehaviour
{
  InputAction movement;
  Vector2 vacPos;

  Rigidbody rigidBody;
  LayerMask groundLayer;

  [SerializeField] private float rotationSpeed;
  [SerializeField] private float maxRadius;
  [SerializeField] private float mouseXRadius;
  [SerializeField] private float mouseYRadius;
  [SerializeField] private float minDistance;
  [SerializeField] private float velocity;

  Vector3 mousePos;

  void Start()
  {
    movement = InputSystem.actions.FindAction("VacuumMovement");
    groundLayer = LayerMask.GetMask("Ground");
    rigidBody = GetComponent<Rigidbody>();
  }

  void Update()
  {
    Vector3 mouseDirection = GetMouseDirection();
    if(mouseDirection.magnitude > minDistance){
      followMouse(mouseDirection);
    }
  }

  private void followMouse(Vector3 mouseDirection)
  {
    transform.rotation = Quaternion.Slerp(
        transform.rotation,
        Quaternion.LookRotation(mouseDirection),
        rotationSpeed * Time.deltaTime);

    rigidBody.position += transform.forward * Mathf.Max(velocity, 0) * Time.deltaTime;
  }

  private Vector3 GetMouseDirection()
  {
    Vector2 mouse = movement.ReadValue<Vector2>();
    Ray camCastPoint = Camera.main.ScreenPointToRay(mouse);
    RaycastHit hit;
    if (Physics.Raycast(camCastPoint, out hit, Mathf.Infinity, groundLayer))
    {
      mousePos = hit.point;
      return new Vector3(mousePos.x, transform.position.y, mousePos.z) - transform.position;
    }
    return Vector3.zero;
  }
}
