using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;


public class GameManagerWeek12 : MonoBehaviour
{
    [Header("Audio")]

    public AudioSource sfxSource;
    public AudioClip lockClickClip;
    public AudioSource rollLoopSource;

    public ScoreCounter SC;
    public bool confirmationText;
    public float textDelay = 2f;
    private float delayTimer = 0f;
    private cameraFollow camScript;

    public float minSpeedThreshold = 0.5f;
    public float autoResetDelay = 3f;
    private float stuckTimer = 0f;

    public Quaternion Aim;
    public Vector3 
        grownSize = new Vector3(0.25f, 0.25f, 0.25f), 
        shrunkSize = new Vector3(0, 0, 0), 
        startingPosition;
    private List<Action> gameSequence;

    public Vector3 rotationAxis = new Vector3(0, 0, 1);
    public float
        topSpinLeft = 0f;

    public GameObject
           continueText,
            SaveText,
            target,
            PowerGuide,
            AimGuide,
            AimArrow,
            PowerArrow,
            FinalGuide,
            FinalArrow,
            RotationGuide,
            RotationArrow;
            

    public Rigidbody targetRB;
    public float
        sequence = 0,
        shotPower = 0,
        shrinkSpeed = .01f,
        shotMultiplier,
        minShotPower = 5f;

    public int
        shotCount = 1;

    private IEnumerator ShowSaveTextBriefly(float duration)
    {
        if (SaveText == null) yield break;
        SaveText.SetActive(true);
        yield return new WaitForSeconds(duration);
        SaveText.SetActive(false);
    }
    void Start()
    {
        //scoreScript = script.main.GetComponent<ScoreCounter>();
        if (SC == null)
        {
            GameObject scoreObj = GameObject.Find("Score");
            if (scoreObj != null)
            {
                SC = scoreObj.GetComponent<ScoreCounter>();
            }
        }
        
        int currentBuildIndex = SceneManager.GetActiveScene().buildIndex;
        LevelCounter.level = currentBuildIndex;

        if (SaveText != null) SaveText.SetActive(false);

        if (currentBuildIndex > 1)
        {
            SavePlayer();
            Debug.Log("save complete. Level = " + LevelCounter.level + ", totalScore = " + ScoreCounter.totalScore);
            SaveText.SetActive(true);
            StartCoroutine(ShowSaveTextBriefly(2f));
            
        }
         

       


        camScript = Camera.main.GetComponent<cameraFollow>();
        target = GameObject.FindGameObjectWithTag("Player");
        startingPosition = target.transform.position;
        
        Debug.Log("starting Position: " + startingPosition);
        Debug.Log("target/player position: " + target.transform.position);

        //Debug.Log("the arrow's position: " + AimArrow.transform.position);
        //Debug.Log("the power arrow's position: " + PowerArrow.transform.position);
        PowerGuide = GameObject.Find("PowerGuide");
        AimGuide = GameObject.Find("AimGuide");

        AimArrow = GameObject.Find("AimArrow");
        PowerArrow = GameObject.Find("PowerArrow");

        FinalGuide = GameObject.Find("FinalGuide");

        FinalArrow = GameObject.Find("FinalArrow");

        RotationGuide = GameObject.Find("RotationGuide");
        RotationArrow = GameObject.Find("RotationArrow");

        targetRB = target.GetComponent<Rigidbody>();

        gameSequence = new List<Action>
        {
            () => ChangeArrowSize(AimArrow, grownSize),    // 0
            () => TakeAim(),                               // 1
            () => ChangeArrowSize(AimArrow, shrunkSize),    // 2
            () => ChangeArrowSize(FinalArrow, grownSize),   // 3
            () => ChangeArrowSize(PowerArrow, grownSize),   // 4
            () => TakePower(),                              // 5
            () => ChangeArrowSize(PowerArrow, shrunkSize),  // 6
            () => Shoot(),                                  // 7
            () => ChangeArrowSize(FinalArrow, shrunkSize), //8
            () => WaitForPlayer() //9
        };
    }

    //private void ResetCamera()
    //{
    //    transform.position = ball.transform.position + offset;
    //    transform.LookAt(ball.transform.position);
    //}

    private void PlayLockClick()
    {
        
        {
            sfxSource.PlayOneShot(lockClickClip);
        }
    }



    private void AdvanceShotCount()
    {
        delayTimer = 0f;
        stuckTimer = 0f;
        if (continueText != null) continueText.SetActive(false);
        if (SaveText != null) SaveText.SetActive(false);
        if (camScript != null) camScript.confirmationText = false;
        Debug.Log("sequence: " + sequence);
        continueText.SetActive(true);
        if (Input.GetKeyDown(KeyCode.R))

        {
            continueText.SetActive(false);
            ResetBall();
            camScript.ResetCamera();
            
            if (shotCount == 1)
            {
                topSpinLeft = 0f;
                if (SC.score == 10)
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
                    //SavePlayer();
                    //Debug.Log("save complete. Level = " + LevelCounter.level + ", totalScore = " + ScoreCounter.totalScore);
                    //SaveText.SetActive(true);
                }
                else
                {
                    shotCount = 2;
                }
            }
            else if (shotCount == 2 && SceneManager.GetActiveScene().name == "Level10")
            {

                shotCount = 3;
            }
            else
            {
                //continueText.SetActive(true);
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
                //SavePlayer();
                //Debug.Log("save complete. Level = " + LevelCounter.level + ", totalScore = " + ScoreCounter.totalScore);
                //SaveText.SetActive(true);
            }

        }
        


    }

    public void SavePlayer ()
    {
        SaveSystem.SavePlayerData();
    }
    private void WaitForPlayer()
    {
        if (camScript != null && camScript.confirmationText)
        {
            //Debug.Log("waiting to show text");
            //Debug.Log("deltatime: " + Time.deltaTime);
            delayTimer += Time.deltaTime;
            if (delayTimer >= textDelay)
            {
                Debug.Log("showing continue text");
                continueText.SetActive(true);
            }
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            AdvanceShotCount();
            return;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            IncreaseSpin();
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            DecreaseSpin();
        }
        //if the ball shoots backwards or goes very slowly for a few seconds, automatically reset the ball
        bool isMovingBackwards = targetRB.linearVelocity.z < -0.1f;
        bool isTooSlow = targetRB.linearVelocity.magnitude < minSpeedThreshold;

        if (isMovingBackwards || isTooSlow)
        {
            stuckTimer += 1;
            if (stuckTimer >= autoResetDelay)
            {
                Debug.Log("Ball stuck or moving backwards. Auto-resetting...");
                AdvanceShotCount();

            }
        }
        else
        {
            // Reset the timer if the ball regains speed or moves forward again
            stuckTimer = 0f;
        }
        

    }

    private void ResetBall()
    {
        // Stop the ball's movement
        targetRB.linearVelocity = Vector3.zero;
        targetRB.angularVelocity = Vector3.zero;

        // Reset its position and rotation
        target.transform.position = startingPosition;

        // Reset the game sequence
        sequence = 0;

        // Reset shot power
        shotPower = 0;

    }
    public void IncreaseSpin()
    {
        topSpinLeft += 0.5f;
    }

    public void DecreaseSpin()
    {
        topSpinLeft -= 0.5f;
    }
    private void AcceptRotation()
    {
        RotationGuide.transform.localScale = new Vector3(topSpinLeft, topSpinLeft, topSpinLeft);
        targetRB.AddTorque(rotationAxis.normalized * topSpinLeft, ForceMode.Force);
    }

    private void ResetPins()
    {

    }
    private void Tally()
    {
     
    }
    private void ChangeArrowSize(GameObject arrow, Vector3 scale)
    {
        if (arrow.transform.localScale != scale)
        {
            arrow.transform.localScale = Vector3.Lerp(arrow.transform.localScale, scale, shrinkSpeed * Time.deltaTime); //scale, arrow.transform.localScale,
            //Debug.Log("changing scale");
            //Debug.Log(arrow.transform.localScale);
        }
        if (arrow.transform.localScale == scale)
        {
            sequence += 1;
            //Debug.Log("the arrow changed size");
        }
    }
    private void TakeAim()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PlayLockClick();
            Aim = AimGuide.transform.rotation;
            FinalGuide.transform.rotation = AimGuide.transform.rotation;
            FinalGuide.transform.position = AimArrow.transform.position;
            sequence += 1;
            Debug.Log("direction saved");
        }
    }
    private void TakePower()
    {
        //PowerArrow.GetComponent<MeshRenderer>().enabled = true;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            PlayLockClick();
            float dotProduct = Vector3.Dot(Vector3.forward, PowerGuide.transform.forward);
            shotPower = dotProduct * shotMultiplier;
            sequence += 1;
            Debug.Log("power saved");
        }
        
    }
    private void Shoot()
    {
        
        Vector3 shootDirection = Aim * Vector3.forward;


        if (Input.GetKeyDown(KeyCode.Space))
        {
            PlayLockClick();
            float finalPower = Mathf.Max(shotPower, minShotPower);
            targetRB.AddForce(shootDirection.normalized * finalPower, ForceMode.VelocityChange);
            if (rollLoopSource != null)
            {
                float speed = targetRB.linearVelocity.magnitude;
                if (speed > 0.2f && !rollLoopSource.isPlaying)
                {
                    rollLoopSource.Play();
                }
                else if (speed <= 0.2f && rollLoopSource.isPlaying)
                {
                    rollLoopSource.Stop();
                }
                rollLoopSource.volume = Mathf.Clamp01(speed / 10f); 
            }

            sequence += 1;

        }
        //sequence += 1;
        //Debug.Log("ball shot");
    }

    // Update is called once per frame

    void Update()
    {
        //Debug.Log("the arrow's position: " + AimArrow.transform.position);
        //Debug.Log("the power arrow's position: " + PowerArrow.transform.position);
        AcceptRotation();
        transform.position = target.transform.position;

        //topSpinLeft = Mathf.MoveTowards(topSpinLeft, 0f, 1f * Time.deltaTime);
        
        
        
        
        //if (topSpinLeft > 0)
        //{
        //    DecreaseSpin() 1f;


        //}
        //if (topSpinLeft < 0)
        //{
        //    IncreaseSpin() 1f;


        //}
        //Debug.Log("transform.position: " + transform.position);
        if (sequence < gameSequence.Count)
        {
            
            //Debug.Log("sequence: " + sequence);
            //Debug.Log("gameSequence.Count: " + gameSequence.Count);
            gameSequence[(int)sequence]();
        }


    }

}
