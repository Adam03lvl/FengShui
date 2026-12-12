using UnityEngine;

public class ConeAttraction : MonoBehaviour
{
  [SerializeField] float radius;
  [SerializeField] float angle;

  Transform target;
  float cosAngle;

  void Start()
  {
    target = GameManager.I.Dust.transform;
    cosAngle = Mathf.Cos(angle);
  }

  void Update()
  {
    Vector3 direction = target.position - transform.position; 
    float dot = Vector3.Dot(direction.normalized, transform.forward);
    float distance = Vector3.Distance(target.position, transform.position);

    if(dot > cosAngle && distance < radius)
    {
      UIManager.I.SetDebug("IN IN IN");
    }else 
      UIManager.I.SetDebug("OUT OUT OUT");
  }
}
