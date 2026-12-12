using UnityEngine;

public class Dust: MonoBehaviour
{
  [SerializeField] private int Health;
  DustController controller;

  public DeathEvent deathEvent;

  void Start(){
    controller = GetComponent<DustController>();
    Spawn();
  }

  public void Spawn()
  {
    float x = UnityEngine.Random.Range(0, 30);
    float z = UnityEngine.Random.Range(0, 20);

    transform.position = new(x, 0, z);  
  }

  void OnTriggerEnter(){
    if(Health == 1){
      deathEvent(WinState.Dust);
      return;
    }

    if(Health == 5) 
      Health=4;

    Health--;

    UIManager.I.SetHealth(Health.ToString());
    Spawn();
  }
}
