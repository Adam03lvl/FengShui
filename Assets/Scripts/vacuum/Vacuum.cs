using UnityEngine;

public class Vacuum : MonoBehaviour
{
  [SerializeField] float batteryTime;
  float timer;

  public DeathEvent deathEvent;

  void Start()
  {
    timer = batteryTime;
  }

  void Update()
  {
    timer -= Time.deltaTime;

    UIManager.I.SetTime(timer.ToString("0"));

    if(timer <= 0){
      deathEvent(WinState.Dust);
    }
  }

}
