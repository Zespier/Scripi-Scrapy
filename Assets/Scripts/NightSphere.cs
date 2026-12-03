using UnityEngine;

public class NightSphere : MonoBehaviour {

    public bool followPlayer;
    public float speed = 1;
    public float scaleSpeed = 5;

    private void Update() {
        if (followPlayer) {
            transform.localScale = Vector3.MoveTowards(transform.localScale, Vector3.one * 10000, Time.deltaTime * scaleSpeed);
            transform.position += (Interactor.instance.transform.position - transform.position).normalized * Time.deltaTime * speed;
        }
    }
}
