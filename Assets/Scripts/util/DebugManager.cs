using UnityEngine;

public class DebugManager : Singleton<DebugManager>
{
  public Material DebugMat;
  private GameObject debugSphere;

  public void DebugSphere(Vector3 position){
    if(debugSphere == null){
      debugSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
      debugSphere.GetComponent<MeshRenderer>().material = DebugMat;
    }

    debugSphere.transform.position = position;
  }
}
