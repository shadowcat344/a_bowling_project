using UnityEngine;

public class MoveObjectBackAndForth : MonoBehaviour
{
    float myTimer = 0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float X_speed = 0;
    public float Y_speed = 0;
    public float Z_speed = 0;

    public float moveTime = 230;
    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(X_speed, Y_speed, Z_speed) * Time.deltaTime);
        //create a timer that starts when the game starts for consistentcy and use that timer to reverse the direction of movement after every 1 second to create a back and forth movement
        myTimer += 1;

        if (myTimer > moveTime)
        {
            myTimer = 0;
        }

        //after every 1 second, reverse the direction of movement to create a back and forth movement

        if (myTimer == moveTime)
        {
            X_speed = -X_speed;
            Y_speed = -Y_speed;
            Z_speed = -Z_speed;
        }

    }
}
