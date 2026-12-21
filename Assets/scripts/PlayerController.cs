using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;



public class playerController : MonoBehaviour
{
    private TextMeshProUGUI _timer;
    private TextMeshProUGUI _name;

    [SerializeField] private float moveSpeed;
    [SerializeField] private Transform movePoint;         // Вспомогательная точка-таргет
    private LayerMask obstaclesLayer;    // Слои объектов, через которые нельзя пройти
    private LayerMask floorLayer;  
    private int heartsCount;
    private int currentScore;
    private bool isMoving = false;
    private bool firstStep = true; 
    private float tileSize; 
    private bool isLose = false;

    private void Start()
    {
        currentScore = 0;
        heartsCount = SharedVariables.heartsCount;
        floorLayer = SharedVariables.floorLayer;
        obstaclesLayer = SharedVariables.stoneLayer;
        tileSize = SharedVariables.сellSize; 
        moveSpeed = SharedVariables.playerSpeed;

        movePoint.parent = null;
        movePoint.position = transform.position;

        _name = GameObject.Find("Name").GetComponent<TextMeshProUGUI>();
        _name.text = SharedVariables.PlayerName;
        _timer = GameObject.Find("Timer").GetComponent<TextMeshProUGUI>();

        GameManager.ResetReason();
        LevelGenerator.Instance.OnTileStepped(transform.position, transform.position);
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f && !isMoving)
        {
            if (!IsOnFloor(transform.position) && !isLose)
            {
                isLose = true;
                GameManager.FallPlayer();
                return;
            }

            float inputX = Input.GetAxisRaw("Horizontal"); 
            float inputY = Input.GetAxisRaw("Vertical"); 
            if (inputX != 0) inputY = 0;

            if (inputX != 0 || inputY != 0)
            {
                Vector3 targetPosition = movePoint.position + new Vector3(inputX * tileSize, inputY * tileSize, 0f);
                if (!IsObstacleAt(targetPosition)) StartCoroutine(MoveToGrid(targetPosition));
                if (firstStep) StartCoroutine(StartTimer());
            }
        }
    }
    private IEnumerator StartTimer()
    {
        firstStep = false;
        int seconds = 0;
        while (true)
        {
            yield return new WaitForSeconds(1f);
            _timer.text = GameManager.FormatTime(++seconds);
        }
    }
    private IEnumerator MoveToGrid(Vector3 targetPos)
    {
        isMoving = true;
        movePoint.position = targetPos;

        while (Vector3.Distance(transform.position, movePoint.position) > 0.001f)
        {
            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;

        // Ждём конец кадра, чтобы сработал OnTriggerEnter2D (если на этой клетке было сердце)
        yield return new WaitForEndOfFrame();

        // Если игра ещё не окончена (игрок не выиграл и не умер от камня)
        if (!isLose && LevelGenerator.Instance != null)
        {
            LevelGenerator.Instance.OnTileStepped(transform.position, transform.position);
        }
    }

    private bool IsOnFloor(Vector3 pos)
    {
        return Physics2D.OverlapPoint(pos, floorLayer) != null;
    }

    private bool IsObstacleAt(Vector3 targetPos)
    {
        return Physics2D.OverlapCircle(targetPos, tileSize*0.45f, obstaclesLayer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Stone"))
        {
            GameManager.SmashPlayer();
            // Debug.Log("тут должна быть ваша смерть");
        }
        if (collision.CompareTag("Heart"))
        {
            Debug.Log(++currentScore);
            Destroy(collision.gameObject);
            if(currentScore >= heartsCount)
            {
                GameManager.WinPlayer(_timer.text);
            }
        }
        
    }

}
