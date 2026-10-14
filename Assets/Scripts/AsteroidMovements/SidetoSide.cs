using UnityEngine;
using System.Collections;

public class SidetoSide : MonoBehaviour {
    public float distance = 7f;
    public float speed = 4f;
    private Vector3 startPos;

    void Start() {
        startPos = transform.position;
    }

    void Update() {
        float newPosX = startPos.x + Mathf.PingPong(Time.time * speed, distance);
        transform.position = new Vector3(newPosX, transform.position.y, transform.position.z);
    }
}