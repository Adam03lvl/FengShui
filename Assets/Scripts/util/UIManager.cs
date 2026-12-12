using UnityEngine;
using TMPro; 

public class UIManager : Singleton<UIManager>
{
  [SerializeField] TextMeshProUGUI healthText;
  [SerializeField] TextMeshProUGUI timeText;

  public void SetHealth(string value)
    => healthText.text = value;

  public void SetTime(string value)
    => timeText.text = value;
}
