using UnityEngine;

public class Dust: MonoBehaviour
{
  [SerializeField] int Health;
  [SerializeField] float MassFactor;
  [SerializeField] float InitMass;
  Camera camera;

  float mass;
  DustController controller;

  public DeathEvent deathEvent;

  void Start(){
    controller = GetComponent<DustController>();
    UIManager.I.SetHealth(Health.ToString());
    camera = Camera.main;
    Spawn();
  }

  void Update()
  {
    HandleCutout();
  }

  public void Spawn()
  {
    float x = UnityEngine.Random.Range(0, 30);
    float z = UnityEngine.Random.Range(0, 20);

    transform.position = new(x, 0, z);  
    transform.localScale = Vector3.one;
    mass = InitMass;
  }

  void HandleCutout()
  {
    Vector2 screenPos = camera.WorldToViewportPoint(transform.position);
    float radius = 1/(2f*camera.transform.position.y);
    Shader.SetGlobalVector("_CutoutCenter", screenPos);
    Shader.SetGlobalFloat("_CutoutRadius", radius);
  }

  void SiphonTrigger()
  {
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


  void AccumulateMass()
  {
    mass += MassFactor;
    if(transform.localScale.magnitude<3f){
      transform.localScale += .1f*MassFactor * new Vector3(1f, 0f, 1f) * Time.deltaTime; 
    }
  }

  void OnTriggerEnter(Collider other)
  {
    if (other.CompareTag("Siphon"))
      SiphonTrigger();
  }

  void OnTriggerStay(Collider other)
  {
    if(other.CompareTag("Furniture"))
    {
      AccumulateMass();
    }
  }
}
