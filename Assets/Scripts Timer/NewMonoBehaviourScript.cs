
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UITimer : MonoBehaviour
{
    public Image clockImage;
    public Image lineTimer;

    public Button startButton;

    public TMP_Text startCountText;
    public TMP_Text resourceText;

    public float timerDuration = 5f;
    public float lineDuration = 5f;

    private float timer;
    private float lineTimerValue;

    private int startCount = 0;
    private int resource = 0;

    private bool isRunning = false;

    void Start()
    {
        clockImage.fillAmount = 1;
        lineTimer.fillAmount = 0;

        startButton.onClick.AddListener(StartTimer);

        UpdateUI();
    }

    void Update()
    {
        if (isRunning)
        {
            timer += Time.deltaTime;

            clockImage.fillAmount = 1 - timer / timerDuration;

            if (timer >= timerDuration)
            {
                timer = 0;
                isRunning = false;
                startCount++;

                clockImage.fillAmount = 1;
                UpdateUI();
            }
        }

        lineTimerValue += Time.deltaTime;

        lineTimer.fillAmount = lineTimerValue / lineDuration;

        if (lineTimerValue >= lineDuration)
        {
            lineTimerValue = 0;
            resource += 3;
            UpdateUI();
        }

        startButton.interactable = resource >= 5 && !isRunning;
    }

    void StartTimer()
    {
        if (resource >= 5 && !isRunning)
        {
            resource -= 5;
            timer = 0;
            isRunning = true;

            UpdateUI();
        }
    }

    void UpdateUI()
    {
        startCountText.text = "Запуски: " + startCount;
        resourceText.text = "Ресурс: " + resource;
    }
}
