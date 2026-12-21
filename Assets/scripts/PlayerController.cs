using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private const float ArriveThreshold = 0.001f;
    [SerializeField] private Transform movePoint;
    [SerializeField] private PlayerAnimator PA;
    private TextMeshProUGUI timerText;
    private TextMeshProUGUI scoreText;
    private LayerMask obstacleLayers;
    private LayerMask floorLayer;
    private int heartsCount;
    private int currentScore;
    private int displayedSecond;
    private float tileSize;
    private float moveSpeed;
    private float elapsedTime;
    private bool timerRunning;
    private bool firstStep = true;
    private bool needsTileCheck;

    private bool IsMoving => Vector3.Distance(transform.position, movePoint.position) > ArriveThreshold;

    private void Awake()
    {
        PA = GetComponent<PlayerAnimator>();
    }

    private void Start()
    {
        InitSettings();
        InitUI();

        GameManager.Reset();
        LevelGenerator.Instance.OnTileStepped(transform.position);
    }

    private void Update()
    {
        if (GameManager.IsGameOver)
        {
            PA.UpdateAnimation(Vector2.zero);
            return;
        }

        UpdateTimer();
        MoveToTargetPoint();

        if (IsMoving) return;

        ProcessArrivedTile();
        TryStartNextStep();
    }

    private void InitSettings()
    {
        tileSize = SharedVariables.cellSize;
        moveSpeed = SharedVariables.playerSpeed;
        heartsCount = LevelGenerator.Instance.HeartsCount;
        floorLayer = SharedVariables.floorLayer;
        obstacleLayers = SharedVariables.stoneLayer;

        movePoint.SetParent(null);
        movePoint.position = transform.position;
    }
    private void InitUI()
    {
        GameObject.Find("Name").GetComponent<TextMeshProUGUI>().text = SharedVariables.PlayerName;
        timerText = GameObject.Find("Timer").GetComponent<TextMeshProUGUI>();
        scoreText = GameObject.Find("Score").GetComponent<TextMeshProUGUI>();

        scoreText.text = $"собрано {currentScore} сердец";
        timerText.text = GameManager.FormatTime(0f);
    }

    private void MoveToTargetPoint()
    {
        Vector3 toTarget = movePoint.position - transform.position;

        if (toTarget.sqrMagnitude <= ArriveThreshold * ArriveThreshold)
        {
            transform.position = movePoint.position;
            PA?.UpdateAnimation(Vector2.zero);
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, moveSpeed * Time.deltaTime);
        PA?.UpdateAnimation(toTarget.normalized);
    }

    private void ProcessArrivedTile()
    {
        if (!IsOnFloor(transform.position))
        {
            GameManager.FallPlayer();
            return;
        }

        if (!needsTileCheck) return;

        needsTileCheck = false;
        LevelGenerator.Instance.OnTileStepped(transform.position);
    }

    private void TryStartNextStep()
    {
        if (GameManager.IsGameOver) return;

        Vector2 direction = ReadInputDirection();
        if (direction == Vector2.zero) return;

        if (firstStep)
        {
            firstStep = false;
            timerRunning = true;
        }

        Vector3 targetPosition = movePoint.position + (Vector3)(direction * tileSize);
        if (IsObstacleAt(targetPosition))
        {
            PA?.UpdateAnimation(direction);
            return;
        }

        movePoint.position = targetPosition;
        needsTileCheck = true;
    }

    private Vector2 ReadInputDirection()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        if (x != 0f) return new Vector2(Mathf.Sign(x), 0f);
        if (y != 0f) return new Vector2(0f, Mathf.Sign(y));
        return Vector2.zero;
    }

    private void UpdateTimer()
    {
        if (!timerRunning) return;

        elapsedTime += Time.deltaTime;
        int second = Mathf.FloorToInt(elapsedTime);
        if (second != displayedSecond)
        {
            displayedSecond = second;
            timerText.text = GameManager.FormatTime(elapsedTime);
        }
    }

    private bool IsOnFloor(Vector3 position) =>
        Physics2D.OverlapPoint(position, floorLayer) != null;

    private bool IsObstacleAt(Vector3 position) =>
        Physics2D.OverlapCircle(position, tileSize * 0.45f, obstacleLayers) != null;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (GameManager.IsGameOver) return;

        if (collision.CompareTag("Stone"))
        {
            GameManager.SmashPlayer();
        }
        else if (collision.CompareTag("Heart"))
        {
            CollectHeart(collision.gameObject);
        }
    }

    private void CollectHeart(GameObject heart)
    {
        currentScore++;
        scoreText.text = $"собрано {currentScore} сердец";
        Destroy(heart);

        if (currentScore >= heartsCount)
        {
            GameManager.WinPlayer(GameManager.FormatTime(elapsedTime));
        }
    }
}
