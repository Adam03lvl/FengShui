using UnityEngine;
using System.Collections;

public class Dust: MonoBehaviour
{
  [SerializeField] int Health;
  [SerializeField] int spawnOffset;
  AudioSource deathAudio;

  Camera camera;

  float mass;
  DustController controller;

  public DeathEvent deathEvent;

  public void Attract(Vector3 direction) 
    => controller.Attract(direction);

  public void ToggleController(bool on) 
    => controller.enabled = on;

  void Start(){
    deathAudio = GameManager.I.dustAudio;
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
    int room = UnityEngine.Random.Range(0, 2);
    Bounds roomBounds = GameManager.I.rooms[room].bounds;

    float xMin = roomBounds.min.x + spawnOffset;
    float xMax = roomBounds.max.x - spawnOffset;
    float zMin = roomBounds.min.z + spawnOffset;
    float zMax = roomBounds.max.z - spawnOffset;

    float x = UnityEngine.Random.Range(xMin, xMax);
    float z = UnityEngine.Random.Range(zMin, zMax);

    controller.Reset();
    transform.position = new(x, 0, z);  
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
  }

  void OnTriggerEnter(Collider other)
  {
    if (other.CompareTag("Siphon"))
      StartCoroutine(DelaySpawn());
  }

  IEnumerator DelaySpawn()
  {
    deathAudio.Play();
    transform.Translate(new(0, -5f, 0));
    ToggleController(false);
    yield return new WaitForSeconds(.5f);
    SiphonTrigger();
    ToggleController(true);
    Spawn();
  }

  void OnTriggerStay(Collider other)
  {
    if(other.CompareTag("Furniture"))
      controller.AccumulateMass();
  }
}
