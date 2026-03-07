using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCam : MonoBehaviour
{
    public float cameraSpeed = 5.0f;

    public GameObject player;
    private Vector2 minCameraPos = new Vector2(1, 0);
    private Vector2 maxCameraPos = new Vector2(2000, 0);

    private void Update()
    {
        Vector3 dir = new Vector3(player.transform.position.x, this.transform.position.y, this.transform.position.z);
        dir.x += 1f;
        dir.x = Mathf.Clamp(dir.x, minCameraPos.x, maxCameraPos.x);

        transform.position = Vector3.Lerp(transform.position, dir, cameraSpeed);
    }
}
