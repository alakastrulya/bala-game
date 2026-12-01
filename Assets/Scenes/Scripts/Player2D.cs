using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Player2D : MonoBehaviour
{
    [SerializeField] PlayerStats stats;
    [SerializeField] ItemStats items;
    public PlayerStats Stats => stats;
    public ItemStats Items => items;

    public float fallThresholdY = -10f;

    private Animator animator;
    private Rigidbody2D rb;
    private Shooter shooter;
    private bool onGround;

    private Vector2 move;

    private int coins;
    private int coinsTotal;

    private Health health;
    public TMP_Text coinText;
    public bool finishOnAllCoins = false;
    public float finishDelay = 1f;
    private bool levelFinished;
    public WinMenu winMenu;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        shooter = GetComponent<Shooter>();
        health = GetComponent<Health>();
    }

    void Start()
    {
        if (winMenu == null) winMenu = FindAnyObjectByType<WinMenu>();
        coinsTotal = GameObject.FindGameObjectsWithTag("Coin").Length;
        Debug.Log("Coins in this level: " + coinsTotal);
        UpdateCoinUI();
    }


    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    public void OnJump()
    {
        if (!onGround) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.jumpForce);
        onGround = false;
        if (animator != null) animator.SetBool("isJumping", true);
        AudioManager.Play(Sfx.Jump);
    }

    public void OnFire()
    {
        if (shooter != null) shooter.Shoot();
    }


    void Update()
    {
        if (transform.position.y < fallThresholdY)
        {
            RestartLevel();
        }
    }

    public void onLanding()
    {
        if (animator != null) animator.SetBool("isJumping", false);
    }

    void FixedUpdate()
    {
        float x = move.x;
        rb.linearVelocity = new Vector2(x * stats.speed, rb.linearVelocity.y);

        bool isMoving = Mathf.Abs(x) > 0.01f;
        if (animator != null)
        {
            animator.SetBool("Move", isMoving);
        }

        if (x > 0.01f)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (x < -0.01f)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            AudioManager.Play(Sfx.Coin);
            JuiceManager.Pickup(other.transform.position);
            Destroy(other.gameObject);
            coins++;
            Debug.Log("Coins: " + coins + " / " + coinsTotal);
            UpdateCoinUI();

            if (finishOnAllCoins && coinsTotal > 0 && coins >= coinsTotal && !levelFinished)
            {
                levelFinished = true;
                Invoke(nameof(CompleteLevelAndLoadNext), finishDelay);
            }
        }

        if (other.CompareTag("Exit"))
        {
            if (levelFinished) return;

            if (LevelLoader.Instance != null)
            {
                if (LevelLoader.Instance.GoalDone(coins, coinsTotal))
                {
                    levelFinished = true;
                    LevelLoader.Instance.Complete(coins);
                }
                else Debug.Log("Goal not done yet: " + LevelLoader.Instance.Data.goal);
                return;
            }

            if (coins >= coinsTotal)
            {
                levelFinished = true;
                CompleteLevelAndLoadNext();
            }
            else
            {
                Debug.Log("Collect all coins first! " + coins + " / " + coinsTotal);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            // dust only after a real landing, not when walking over the ground seams
            JuiceManager.Land(other.GetContact(0).point, Mathf.Abs(other.relativeVelocity.y));
            onGround = true;
            onLanding();
        }

        if (other.gameObject.CompareTag("Enemy"))
        {
            if (health != null) health.TakeDamage(items.hazardDamage);
        }
    }

    void RestartLevel()
    {
        Debug.Log("Game Over / Restart");
        AudioManager.Play(Sfx.Lose);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void CompleteLevelAndLoadNext()
    {
        int score = LevelCatalog.ScoreForCurrent(coins);
        if (winMenu != null)
        {
            winMenu.FinishWithScore(score);
            return;
        }

        LevelCatalog.CompleteCurrent(score);
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings) SceneManager.LoadScene(next);
        else SceneManager.LoadScene(0);
    }

    void UpdateCoinUI()
    {
        if (coinText != null) coinText.text = coins + " / " + coinsTotal;
    }
}