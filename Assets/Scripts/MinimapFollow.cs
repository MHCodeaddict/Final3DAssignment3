using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    public Transform target;
    public bool rotateWithPlayer = false;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 newPos = target.position;
        newPos.y = transform.position.y;
        transform.position = newPos;

        if (rotateWithPlayer)
            transform.rotation = Quaternion.Euler(90f, target.eulerAngles.y, 0f);
        else
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }
}
