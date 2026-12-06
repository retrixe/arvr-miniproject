using UnityEngine;

public class LazyFollowUI : MonoBehaviour
{
    [Header("Tracking Target")]
    [Tooltip("Drag your XR Main Camera here")]
    public Transform headCamera; 

    [Header("Follow Settings")]
    public float distanceFromFace = 2.0f; // How many meters away it floats
    public float heightOffset = -0.5f; // Negative drops it below eye-level (good for subtitles)
    public float followSpeed = 4.0f; // Higher number = faster catch-up

    void Update()
    {
        if (headCamera == null) return;

        // 1. Calculate exactly where the UI should sit in front of the player
        Vector3 targetPosition = headCamera.position + (headCamera.forward * distanceFromFace);
        targetPosition.y += heightOffset; // Adjust height so it isn't blocking their main view

        // 2. Smoothly glide the UI to that target position
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);

        // 3. Smoothly rotate the UI to face the same direction the camera is facing
        //transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(transform.position - headCamera.position), Time.deltaTime * followSpeed);
        // 3. Calculate the exact direction to the camera
        Vector3 directionToFace = transform.position - headCamera.position;

        // Optional: Uncomment the line below if you want the text to stay perfectly vertical and not tilt up/down
        // directionToFace.y = 0; 

        // 4. Rotate to face the camera, explicitly telling Unity that the sky is "Up"
        Quaternion targetRotation = Quaternion.LookRotation(directionToFace, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * followSpeed);
    }
}
