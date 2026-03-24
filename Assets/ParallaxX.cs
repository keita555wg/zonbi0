using UnityEngine;

public class ParallaxX : MonoBehaviour
{
    public Transform cameraTransform;
    public float parallaxSpeed = 0.5f;

    private float startX;
    private float startCamX;

    void Start()
    {
        startX = transform.position.x;
        startCamX = cameraTransform.position.x;
    }

    void LateUpdate()
    {
        float distance = cameraTransform.position.x - startCamX;
        float newX = startX + distance * parallaxSpeed;

        transform.position = new Vector3(
            newX,
            transform.position.y,
            transform.position.z
        );
    }
}