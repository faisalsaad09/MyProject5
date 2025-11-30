using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;

    private Rigidbody rb;

    public int jumps = 2;   
    private int jump1 = 0;
    private int Coin = 0;

    private Collider tempCoin;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, -0.5f, vertical);
        rb.linearVelocity = new Vector3(movement.x * speed, rb.linearVelocity.y, movement.z * speed);

        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (jump1 < jumps)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                jump1++;
            }
        }


         
        // Rotate player to face movement direction
        //if (movement != Vector3.zero)
       // { transform.rotation = Quaternion.LookRotation(new Vector3(movement.x, 0f, movement.z) ); }
          


    }

    void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, -0.5f, rb.linearVelocity.z);

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        jump1++;  
    }

    private void OnCollisionEnter(Collision GR)
    {
        if (GR.gameObject.CompareTag("Ground"))
        {
            jump1 = 0;

        }
        if (GR.gameObject.name == "Cube"){
         print(GR.gameObject.name);
    AudioSource playSuond =GR.gameObject.GetComponent<AudioSource>();
    playSuond.UnPause();
        }

        if (GR.gameObject.name == "Cube2"){
          print(GR.gameObject.name);
    AudioSource StopSound = GameObject.Find("Cube").GetComponent<AudioSource>();
    StopSound.Pause();
        }

        if (GR.gameObject.CompareTag("Level"))
        {
            SceneManager.LoadScene("Test_Map");
        }
        
    }

          public TMP_Text coinText;

          private void OnTriggerEnter(Collider other)
          {
              
              if (other.CompareTag("Coins") && tempCoin != other)
              {
                  tempCoin = other;
                  Coin++;
                  coinText.text = "Coin: " + Coin;
                    Debug.Log(Coin);
                  print(other.gameObject.name);
                  AudioSource coins = other.GetComponent<AudioSource>();
                  coins.Play();
                  other.gameObject.GetComponent<MeshFilter>().mesh = null;

                  Destroy(other.gameObject, 10f);

              }
          }

}

