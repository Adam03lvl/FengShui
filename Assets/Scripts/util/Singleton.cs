using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
  public static T I { get; private set; }

  private void Awake()
  {
    if (I != null && I != this)
    {
      Destroy(this);
      return;
    }

    I = this as T;
    OnAwake();
  }

  protected virtual void OnAwake() { }
}
