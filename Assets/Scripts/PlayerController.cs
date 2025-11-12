using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{

    public int score = 0;

    public TMP_Text timerText;
    public TMP_Text scoreText;

    public float timer = 30;

    //public float moveSpeed = 5f;

    AudioSource src;

    public AudioClip jumpSound;

    public AudioClip collectSound;

    public LayerMask ground;
    Rigidbody2D rb;
    Vector2 move;
    bool jump = false;

    public int ylimit = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        src = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            ScreenCapture.CaptureScreenshot("screenshot.png");
        }

        //transform.Translate(direction * moveSpeed * Time.deltaTime);
        var feet = new Vector2(transform.position.x, transform.position.y - 1.05f);
        var dimensions = new Vector2(0.9f, 0.35f);
        var grounded = Physics2D.OverlapBox(feet, dimensions, 0, ground);
        timer -= Time.deltaTime;
        Debug.Log(timer);

        if ((transform.position.y < ylimit))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Lose");
        }
        move.x = Input.GetAxis("Horizontal");
        if (Input.GetButtonDown("Jump") && grounded)
        {
            //src.PlayOneShot(jumpSound);
            jump = true;
        }
        scoreText.text = "Score: " + score;
        timerText.text = "Timer: " + timer.ToString("0.");
        if(timer < 0)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Lose");
        }
        //if (timer < 0 || tansform.position.y < -10)
        //{
        //    var thisScene = UnityEngine.SceneManagement.SceneManager.GetActivityScene();
        //    UnityEngine.SceneManagement.SceneManager.LoadScene("Lose"); //NOT FINISHED
        //}
    }

    void FixedUpdate()
    {
        rb.AddForce(move * 12);
        if(jump)
        {
            jump = false;
            src.PlayOneShot(jumpSound);
            rb.AddForce(Vector2.up * 12, ForceMode2D.Impulse);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Crystal"))
        {
            src.PlayOneShot(collectSound);
            score++;
            Destroy(collision.gameObject);
        }
    }
}
