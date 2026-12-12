using UnityEngine;
using TMPro; 

public class UI : Singleton<UI>
{
  [SerializeField] TextMeshProUGUI healthText;

  public void SetHealth(string value)
    => healthText.text = value;
}
