using UnityEngine;
using UnityEngine.UI;
using TMPro; 
using System.Collections.Generic;

public class UIManager : Singleton<UIManager>
{
  [SerializeField] TextMeshProUGUI health;
  [SerializeField] TextMeshProUGUI time;
  [SerializeField] TextMeshProUGUI debug;
  [SerializeField] Button startButton;
  [SerializeField] Button restartButton;
  [SerializeField] Image startMenu;
  [SerializeField] Dictionary<WinState, Image> endScreens;

  void Start()
  {
    startButton.onClick.AddListener(onStartButtonClick);
    restartButton.onClick.AddListener(onRestartButtonClick);
  }

  public void SetHealth(string value)
    => health.text = value;

  public void SetTime(string value)
    => time.text = value;

  public void SetDebug(string value)
    => debug.text = value;

  public void SetStartMenu(bool on)
  {
    startMenu.enabled = on;
    startButton.gameObject.SetActive(on);
  }

  public void SetEndScreen(WinState winner, bool on)
  {
    endScreens[winner].enabled = on;
    restartButton.gameObject.SetActive(on);
  }

  public void onStartButtonClick()
    => GameManager.I.SetState(GameState.Start);

  public void onRestartButtonClick()
    => GameManager.I.SetState(GameState.Restart);
}
