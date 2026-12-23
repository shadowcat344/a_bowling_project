using System.Collections;
using Unity.Burst.CompilerServices;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


public class cameraFollow : MonoBehaviour
{
    public float hitDistance, tooClose = 3;
    public RaycastHit hit;

    public bool confirmationText;

    private bool hitWall = false;


    public void ResetCamera()
    {
        transform.position = ball.transform.position + offset;
        transform.LookAt(ball.transform.position);
        hitWall = false;
    }
    void shootRaycast()
    {
        Vector3 origin = transform.position;
        Vector3 direction = Vector3.forward;
        float maxDistance = 100f;
        RaycastHit hit;

        if (Physics.Raycast(origin, direction, out hit, maxDistance))
        {
            Debug.DrawLine(origin, hit.point, Color.green);
            hitDistance = hit.distance;
            //hitDistance = hit.distance;
            //Debug.Log("Hit detected at distance: " + hitDistance);
            if (hit.collider.CompareTag("wall") && hitDistance <= tooClose)
            {
                hitWall = true;
            }
            else
            {
                hitWall = false;
            }

        }
        else
        {
            //hitDistance = 0;
            Debug.DrawLine(origin, origin + direction * maxDistance, Color.green);
            //Debug.Log("No hit detected.");
            hitDistance = 0f;
            //hitWall = false;
        }
        //hitDistance = hit.distance;
        //Color debugColor = Color.green;
        //Debug.DrawRay(origin, direction * hitDistance, debugColor);
    }

    public GameObject ball;
    //public Transform ballTransform;
    public Vector3 offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ball = GameObject.Find("Ball");
    }

    // Update is called once per frame

    

        
    public Transform target;
    void Update()
    {
        shootRaycast();
        if (!hitWall) 
        {
            
     
            //Debug.Log ("we hit the wall");
            transform.position = ball.transform.position + offset;
            transform.LookAt(ball.transform.position);
            confirmationText = false;
        }
        else
        { 
            confirmationText = true; 
        }

        //transform.position = ball.transform.position + offset;
        //transform.LookAt(target);

    }
}
///THE LOOKAT FUNCTION
public class ExampleClass : MonoBehaviour
{
    public Transform target;

    void Update()
    {

        // Rotate the camera every frame so it keeps looking at the target
        //transform.LookAt(target); 
    }
}
