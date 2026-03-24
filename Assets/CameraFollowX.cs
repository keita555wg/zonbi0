using UnityEngine;

public class CameraFollowX : MonoBehaviour
{
    public Transform target;
    public float smooth = 6f;
    public float y = 13.77f;   // ŒÅ’è‚µ‚½‚¢‚‚³
    public float z = -15.87f;  // ŒÅ’è‚µ‚½‚¢‰œs‚«

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 p = transform.position;
        p.x = Mathf.Lerp(p.x, target.position.x, Time.deltaTime * smooth);
        p.y = y;
        p.z = z;
        transform.position = p;
    }
}
