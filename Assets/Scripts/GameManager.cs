using UnityEngine;
using UnityEngine.InputSystem;

enum GameState{
  Menu,
  Playing,
  End
}

public enum WinState{
  Vacuum,
  Dust
}

public delegate void DeathEvent(WinState winner);

public class GameManager : Singleton<GameManager>
{
  [SerializeField] GameObject vacuumPrefab; 
  [SerializeField] GameObject dustPrefab;
  [SerializeField] MultiTargetCamera Camera;

  GameObject vacuumObj;
  GameObject dustObj;

  Vacuum _vacuum; 
  Dust _dust;

  InputAction restartAction;

  public Vacuum Vacuum { get => _vacuum; }
  public Dust Dust { get => _dust; }

  GameState state = GameState.Playing;

  protected override void OnAwake()
  {
    base.OnAwake();
    restartAction = InputSystem.actions.FindAction("Restart");
  }

  void Start()
  {
    Init();
  }

  void Update()
  {
    if(state == GameState.End && restartAction.WasPressedThisFrame())
      Init();
  }

  void Init()
  {
    vacuumObj = Instantiate(vacuumPrefab);
    dustObj = Instantiate(dustPrefab);

    _vacuum = vacuumObj.GetComponent<Vacuum>();
    _dust = dustObj.GetComponent<Dust>();

    Vacuum.deathEvent = TriggerGameOver;
    Dust.deathEvent = TriggerGameOver;

    Camera.targets.Add(Dust.transform);
    Camera.targets.Add(Vacuum.transform);
    state = GameState.Playing;
  }

  public void TriggerGameOver(WinState winner)
  {
    state = GameState.End;
    Camera.targets.Clear();
    Destroy(vacuumObj);
    Destroy(dustObj);
  }
}
