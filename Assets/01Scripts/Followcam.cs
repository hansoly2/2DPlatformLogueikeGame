using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCam : MonoBehaviour
{
    [Header("카메라 설정")]
    public float cameraSpeed = 5.0f;

    [Header("대상 및 경계 설정")]
    public GameObject player;
    public Transform leftBoundary;
    public Transform rightBoundary;

    private void Update()
    {
        Vector3 dir = new Vector3(player.transform.position.x, this.transform.position.y, this.transform.position.z);
        dir.x += 1f;
        dir.x = Mathf.Clamp(dir.x, leftBoundary.position.x, rightBoundary.position.x);

        transform.position = Vector3.Lerp(transform.position, dir, cameraSpeed);
    }
}
