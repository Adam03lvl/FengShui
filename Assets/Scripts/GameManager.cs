using UnityEngine;
using UnityEngine.InputSystem;

public enum GameState{
  Menu,
  Start,
  Playing,
  Restart,
  End
}

public enum WinState{
  None,
  Vacuum,
  Dust
}

public delegate void DeathEvent(WinState winner);

public class GameManager : Singleton<GameManager>
{
  [SerializeField] GameObject vacuumPrefab; 
  [SerializeField] GameObject dustPrefab;
  [SerializeField] AudioSource vacuumAudio;
  [SerializeField] public AudioSource dustAudio;

  [SerializeField] public MeshRenderer[] rooms;

  MultiTargetCamera multTargetCam;

  GameObject vacuumObj;
  GameObject dustObj;

  Vacuum _vacuum; 
  Dust _dust;

  InputAction restartAction;

  public Vacuum Vacuum { get => _vacuum; }
  public Dust Dust { get => _dust; }

  GameState state = GameState.Menu;
  WinState winner = WinState.None;

  public void SetState(GameState newState)
    => state = newState;

  public void SetControls(bool on)
  {
    Dust.ToggleController(on);
    Vacuum.ToggleController(on);
  }

  protected override void OnAwake()
  {
    base.OnAwake();
    restartAction = InputSystem.actions.FindAction("Restart");
    multTargetCam = Camera.main.GetComponent<MultiTargetCamera>();
  }

  void Start()
  {
    Init();
    SetControls(false);
  }

  void Update()
  {
    switch(state)
    {
      case GameState.Menu:
        HandleMenu();
        break;
      case GameState.Start:
        HandleGameStart();
        break;
      case GameState.Restart:
        HandleRestart();
        break;
      case GameState.End:
        HandleEnd();
        break;
      default:
        break;
    }
  }

  void HandleMenu()
    => UIManager.I.SetStartMenu(true);

  void HandleGameStart()
  {
    SetState(GameState.Playing);
    UIManager.I.SetStartMenu(false);
    SetControls(true);
    vacuumAudio.Play();
  }

  void HandleEnd()
  {
    multTargetCam.targets.Clear();
    Destroy(vacuumObj);
    Destroy(dustObj);
    UIManager.I.SetEndScreen(winner, true);
  }

  void HandleRestart()
  {
    SetState(GameState.Start);
    Init();
    UIManager.I.SetEndScreen(winner, false);
  }

  void Init()
  {
    vacuumObj = Instantiate(vacuumPrefab);
    dustObj = Instantiate(dustPrefab);

    _vacuum = vacuumObj.GetComponent<Vacuum>();
    _dust = dustObj.GetComponent<Dust>();

    Vacuum.deathEvent = TriggerGameOver;
    Dust.deathEvent = TriggerGameOver;

    multTargetCam.targets.Add(Dust.transform);
    multTargetCam.targets.Add(Vacuum.transform);
  }

  public void TriggerGameOver(WinState w)
  {
    vacuumAudio.Stop();
    SetState(GameState.End);
    winner = w;
  }
}
