using UnityEngine;

public class Vacuum : MonoBehaviour
{
  [SerializeField] float batteryTime;
  float timer;
  VacuumController controller;

  public DeathEvent deathEvent;

  public void ToggleController(bool on)
    => controller.enabled = on;

  void Start()
  {
    controller = GetComponent<VacuumController>();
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
