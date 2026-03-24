using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    void LateUpdate()
    {
        if (Camera.main == null) return;

        // ƒJƒƒ‰‚Ì•û‚ğŒü‚­
        transform.LookAt(Camera.main.transform);

        // Quad‚Í— Œü‚«‚È‚Ì‚Å180“x‰ñ‚·
        transform.Rotate(0, 180f, 0);
    }
}

