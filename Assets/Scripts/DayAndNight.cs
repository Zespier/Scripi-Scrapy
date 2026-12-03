using System.Collections;
using UnityEngine;

public class DayAndNight : MonoBehaviour {

    public float totalDayTime = 60;
    public float totalNightTime = 30;
    public float timer;
    public float debugTimer;
    public Transform sun;
    public Transform nightTransformHelper;
    public float sunMovementTime = 2f;
    public NightSphere nightSphere;

    private void Update() {
        if (Time.time - timer >= totalDayTime) {
            FinishDay();
        }
        debugTimer = Time.time - timer;
    }

    public void StartTimer() {
        timer = Time.time;
    }

    public void FinishDay() {
        AudioManager.instance.PlayGoodNight();
        StartCoroutine(C_SunGoodNight());
        nightSphere.followPlayer = true;
    }

    private IEnumerator C_SunGoodNight() {
        float _timer = Time.time;

        while (Time.time - _timer < sunMovementTime) {
            sun.forward = Vector3.Slerp(sun.forward, nightTransformHelper.forward, (Time.time - _timer) / sunMovementTime);
            yield return null;
        }
    }
}
