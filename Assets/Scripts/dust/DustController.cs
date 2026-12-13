using UnityEngine;
using UnityEngine.InputSystem;

public class DustController : MonoBehaviour
{
  [SerializeField] float movSpeed;
  [SerializeField] float MassFactor;
  [SerializeField] float InitMass;
  [SerializeField] float attractionSpeed;

  InputAction movementAction;

  float mass;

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

  public void Attract(Vector3 direction)
  {
    Vector3 attraction = direction * attractionSpeed * Time.deltaTime;
    transform.position += attraction;
  }

  public void AccumulateMass()
  {
    mass += MassFactor;
    if(transform.localScale.magnitude<3f){
      transform.localScale += MassFactor * new Vector3(1f, 0f, 1f) * Time.deltaTime; 
    }
  }

  public void Reset()
  {
    mass = InitMass;
    transform.localScale = Vector3.one;
  }
}
