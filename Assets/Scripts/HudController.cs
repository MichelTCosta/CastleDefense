using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    public Slider nextWaveTimerSlider;
    
    private float timeToUpdateSlider = .5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextWaveTimerSlider.minValue = 0f;
        nextWaveTimerSlider.maxValue = EnemyWaveSpawner.timeBetweenWavesCounter;
    }

    // Update is called once per frame
    void Update()
    {
        if(timeToUpdateSlider > 0)
        {
            timeToUpdateSlider -= Time.deltaTime;
            if(timeToUpdateSlider <= 0)
            {
                nextWaveTimerSlider.value = EnemyWaveSpawner.timeBetweenWavesCounter;
                timeToUpdateSlider = .1f;
            }
        }

    }
}
