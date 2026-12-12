using UnityEngine;
using TMPro; 

public class UIManager : Singleton<UIManager>
{
  [SerializeField] TextMeshProUGUI health;
  [SerializeField] TextMeshProUGUI time;
  [SerializeField] TextMeshProUGUI debug;

  public void SetHealth(string value)
    => health.text = value;

  public void SetTime(string value)
    => time.text = value;

  public void SetDebug(string value)
    => debug.text = value;
}
