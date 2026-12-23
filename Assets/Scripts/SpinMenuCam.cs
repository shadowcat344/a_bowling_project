using UnityEngine;

public class SpinMenuCam : MonoBehaviour
{
    //public float rotationSpeed = 3;
    public float X_speed = 0;
    public float Y_speed = 0;
    public float Z_speed = 0;
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(X_speed, Y_speed, Z_speed) * Time.deltaTime);
    }
}
