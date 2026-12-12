using UnityEngine;

enum GameState{
  Menu,
  End
}

public enum WinState{
  Vacuum,
  Dust
}

public delegate void DeathEvent(WinState winner);

public class GameManager : Singleton<GameManager>
{
  [SerializeField] Vacuum _vacuum; 
  [SerializeField] Dust _dust;

  [SerializeField] public Vector2 bottomBounds;
  [SerializeField] public Vector2 topBounds;

  public Vacuum Vacuum { get => _vacuum; }
  public Dust Dust { get => _dust; }

  GameState state = GameState.Menu;

  void Start()
  {
    Vacuum.deathEvent = TriggerGameOver;
    Dust.deathEvent = TriggerGameOver;
  }

  public void TriggerGameOver(WinState winner)
  {
    state = GameState.End;
  }
}
