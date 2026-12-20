using System.Collections;
using Unity.Mathematics;
using UnityEngine;
// using UnityEngine.UI;
using TMPro;



public class playerController : MonoBehaviour
{
    private TextMeshProUGUI _timer;
    [SerializeField] private float moveSpeed;
    [SerializeField] private Transform movePoint;         // Вспомогательная точка-таргет
    private LayerMask obstaclesLayer;    // Слои объектов, через которые нельзя пройти
    private LayerMask floorLayer;  

    private bool isMoving = false;
    private bool firstStep = false; 
    private float tileSize; 

    private void Start()
    {
        floorLayer = SharedVariables.floorLayer;
        obstaclesLayer = SharedVariables.stoneLayer;
        tileSize = SharedVariables.sellSize; 
        moveSpeed = SharedVariables.playerSpeed;

        movePoint.parent = null;
        movePoint.position = transform.position;

        GameObject timer = GameObject.Find("Timer");
        _timer = timer.GetComponent<TextMeshProUGUI>();

        GameManager.ResetReason();
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, movePoint.position) <= 0.05f && !isMoving)
        {
            if (!IsOnFloor(transform.position))
            {
                GameManager.FallPlayer();
                return;
            }

            float inputX = Input.GetAxisRaw("Horizontal"); 
            float inputY = Input.GetAxisRaw("Vertical"); 
            if (inputX != 0) inputY = 0;

            if (inputX != 0 || inputY != 0)
            {
                Vector3 targetPosition = movePoint.position + new Vector3(inputX * tileSize, inputY * tileSize, 0f);
                if (!IsObstacleAt(targetPosition))
                    StartCoroutine(MoveToGrid(targetPosition));


                if (firstStep)
                    StartCoroutine(StartTimer());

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
        isMoving = false;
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
        }
    }

}
