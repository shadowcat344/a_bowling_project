using System.Xml.Linq;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class SomethingCool : MonoBehaviour


{
    public ScoreCounter SC;
    //public ScoreCounter TSC;
    bool transform_finished = false;
    public bool knocked = false;

    [Header("Raycast Settings")]
    public float rayLength = 50f;


    //private Vector3 noRotation = (0,0,0);  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        GameObject scoreObj = GameObject.Find("Score");
        if (scoreObj != null)
        {
            SC = scoreObj.GetComponent<ScoreCounter>();
        }
        //if (TSC == null) TSC = found;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Pin"))
        {
            //collision.gameObject.GetComponent<Rigidbody>().useGravity = true;
            if (knocked == false) //transform_finished
            {
                //transform.localScale = transform.localScale * 3f;
                //transform_finished = true;
                //SC.score += 1;
                //knocked = true;
                Debug.Log(name + " is knocked over");
                //activate pin gravity when the ball hits it
                //collision.gameObject.GetComponent<Rigidbody>().useGravity = true;
            }
        }
        if (collision.gameObject.CompareTag("Pin"))
        {
            if (transform_finished == false)
            {
                //transform.localScale = transform.localScale * 3f;
                //transform_finished = true;
                //SC.score += 1;
                Debug.Log(name + " is knocked over");
            }
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        //if (collision.gameObject.CompareTag("Player"));
        //{
        //    Time.timeScale = 0.2f;
        //    Time.fixedDeltaTime *= Time.timeScale;
        //    Debug.Log(collision.collider.name);
        //}
        // Debug.Log("Colliding with Player");

    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Stopped colliding with Player");
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (knocked == false)
            CheckIfKnockedOver();

    }
    void CheckIfKnockedOver()
    {
        // 1. Set origin at the pin's position and direction along the pin's local UP axis
        Vector3 origin = transform.position;
        Vector3 direction = transform.up;

        RaycastHit hit;

        // 2. Shoot the raycast
        if (Physics.Raycast(origin, direction, out hit, rayLength))
        {
            // 3. Check if the ray hit an object tagged "Wall"
            if (hit.collider.CompareTag("Wall")) 
            {
                knocked = true;
                SC.score += 1;
                ScoreCounter .totalScore += 1;
                
                //Debug.Log("the pin succeeded in dying");
                //OnPinKnockedDown();

            }
        }

        // 4. Debug line visible in the Scene view (Green = upright/safe, Red = hitting wall)
        Color debugColor = knocked ? Color.red : Color.green;
        Debug.DrawRay(origin, direction * rayLength, debugColor);
    }
}
//Time.timeScale = 0.2f;
//Time.fixedDeltaTime *= Time.timeScale;
//Debug.Log(collision.collider.name);

//if Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, LayerMask.GetMask("Pin")))
//{
//    Debug.Log(name + " is standing");
//}
//else
//{
//    Debug.Log(name + " is knocked over");
//    knocked = true;
//    SC.score += 1;
//}