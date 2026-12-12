
using UnityEngine;
using UnityEngine.UI;

public class Vacuum : MonoBehaviour
{
    [SerializeField] float batteryTime = 100f;
    [SerializeField] Image batteryImage;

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
        timer = Mathf.Max(0, timer - Time.deltaTime);

        float charge = Mathf.Clamp01(timer / batteryTime);

        batteryImage.fillAmount = charge / 2;

        batteryImage.color = Color.Lerp(Color.red, Color.green, charge);

        UIManager.I.SetTime(timer.ToString("0"));

        if (timer <= 0)
        {
            deathEvent(WinState.Dust);
        }
    }
}
