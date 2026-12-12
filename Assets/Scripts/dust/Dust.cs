using UnityEngine;

public class Dust: MonoBehaviour
{
  [SerializeField] private int Health;

  void Start(){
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
      GameManager.Instance.TriggerDeath();
      return;
    }

    if(Health == 5) 
      Health=4;

    Health--;

    UI.Instance.SetHealth(Health.ToString());
    Spawn();
  }
}
