using UnityEngine;
using System.Collections.Generic;

public class MultiTargetCamera : MonoBehaviour
{
  public Vector3 offset;
  public float smoothTime;
  public float minHeight;
  public float maxHeight;

  public List<Transform> targets;

  private Vector3 velocity;
  private Camera cam;

  private float lastDistance;

  void Start()
  {
    cam = GetComponent<Camera>();
    targets.Add(GameManager.Instance.Dust.transform);
    targets.Add(GameManager.Instance.Vacuum.transform);
  }

  void LateUpdate()
  {
    if (targets.Count == 0)
      return;

    Move();
    Zoom();
  }

  void Zoom()
  {
    Vector3 pos = transform.position;
    float delta = GetGreatestDistance() - lastDistance; 
    lastDistance = GetGreatestDistance();


    float newHeight = pos.y + 2 * delta;
    if(newHeight < minHeight || newHeight > maxHeight)
      return;

    pos.y = Mathf.Lerp(pos.y, newHeight, smoothTime);
    transform.position = pos;
  }

  void Move()
  {
    Vector3 centerPoint = GetCenterPoint();
    Vector3 newPosition = new Vector3(centerPoint.x, transform.position.y, centerPoint.z) + offset;
    transform.position = Vector3.SmoothDamp(transform.position, newPosition, ref velocity, smoothTime);
  }

  float GetGreatestDistance()
  {
    if(targets.Count == 2){
      return Vector3.Distance(targets[0].position, targets[1].position);
    }

    var bounds = new Bounds(targets[0].position, Vector3.zero);
    for (int i = 1; i < targets.Count; i++)
    {
      bounds.Encapsulate(targets[i].position);
    }
    return bounds.size.x;
  }

  Vector3 GetCenterPoint()
  {
    if (targets.Count == 1)
      return targets[0].position;

    var bounds = new Bounds(targets[0].position, Vector3.zero);
    for (int i = 1; i < targets.Count; i++)
    {
      bounds.Encapsulate(targets[i].position);
    }
    return bounds.center;
  }

}
