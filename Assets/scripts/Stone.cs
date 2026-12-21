using System.Collections;
using UnityEngine;

public class Stone : MonoBehaviour
{
    private const float FallSpeed = 6f;
    private const float FloorCheckRadius = 0.2f;

    private float gridSize;
    private float fallDelay;
    private LayerMask floorLayer;
    private bool isFalling;

    private void Awake()
    {
        if (TryGetComponent(out Rigidbody2D body))
        {
            body.useFullKinematicContacts = true;
        }
    }

    private void Start()
    {
        gridSize = SharedVariables.cellSize;
        fallDelay = SharedVariables.timeToStoneFall;
        floorLayer = SharedVariables.floorLayer;
    }

    private void Update()
    {
        if (isFalling || !IsCellBelowEmpty()) return;
        StartCoroutine(FallRoutine());
    }

    private bool IsCellBelowEmpty()
    {
        Vector2 below = (Vector2)transform.position + Vector2.down * gridSize;
        return Physics2D.OverlapCircle(below, FloorCheckRadius, floorLayer) == null;
    }

    private IEnumerator FallRoutine()
    {
        isFalling = true;
        yield return new WaitForSeconds(fallDelay);

        LevelGenerator level = LevelGenerator.Instance;

        while (IsCellBelowEmpty())
        {
            Vector3 start = transform.position;
            Vector3 end = start + Vector3.down * gridSize;
            Vector2Int from = level.WorldToGrid(start);
            Vector2Int to = level.WorldToGrid(end);

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * FallSpeed / gridSize;
                transform.position = Vector3.Lerp(start, end, t);
                yield return null;
            }
            transform.position = end;

            level.OnStoneMoved(from, to);

            if (!level.IsInsideGrid(to))
            {
                Destroy(gameObject);
                yield break;
            }
        }

        isFalling = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector2 checkPos = (Vector2)transform.position + Vector2.down * gridSize;
        Gizmos.DrawWireSphere(checkPos, FloorCheckRadius);
    }
}
