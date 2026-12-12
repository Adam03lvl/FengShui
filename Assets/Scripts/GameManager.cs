using UnityEngine;

enum State{
  Menu,
  Death
}

public class GameManager : Singleton<GameManager>
{
  [SerializeField] Vacuum _vacuum; 
  [SerializeField] Dust _dust;

  [SerializeField] public Vector2 bottomBounds;
  [SerializeField] public Vector2 topBounds;

  public Vacuum Vacuum { get => _vacuum; }
  public Dust Dust { get => _dust; }

  State state = State.Menu;

  void Start()
  {
  }

  void Update()
  {
  }

  public void TriggerDeath()
  {
    state = State.Death;
  }
}
