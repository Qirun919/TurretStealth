using UnityEngine;

public class CameraFollow : MonoBehaviour {

    public Transform player;
    public float followSpeed = 5f;

    void LateUpdate() {
        // check where the player is
        Vector3 target = new Vector3(player.position.x, player.position.y, transform.position.z);
        // throw it lerp to let camera know where is the target 
        transform.position = Vector3.Lerp(transform.position, target, followSpeed * Time.deltaTime);
    }
}