using System.Collections;
using UnityEngine;

public class Stone : MonoBehaviour
{
    [Header("Настройки сетки и движения")]
    [Tooltip("Размер одной клетки в юнитах (обычно 1)")]
    private float gridSize;
    private float fallSpeed = 6f;
    private float fallDelay = 0.15f;
    private LayerMask obstacleLayers;

    private bool isFalling = false;

    private void Start() {
        gridSize = SharedVariables.сellSize;
        obstacleLayers = SharedVariables.floorLayer;
    }
    private void FixedUpdate()
    {
        if (isFalling) return;
        if (IsCellBelowEmpty())
        {
            StartCoroutine(FallRoutine());
        }
    }

    private bool IsCellBelowEmpty()
    { 
        Vector2 targetCellCenter = (Vector2)transform.position + Vector2.down * gridSize;
        Collider2D hit = Physics2D.OverlapCircle(targetCellCenter, 0.2f, obstacleLayers);
        return hit == null;
    }

    private IEnumerator FallRoutine()
    {
        isFalling = true;
        yield return new WaitForSeconds(fallDelay);

        while (IsCellBelowEmpty())
        {
            Vector3 startPos = transform.position;
            Vector3 endPos = startPos + Vector3.down * gridSize;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * (fallSpeed / gridSize);
                transform.position = Vector3.Lerp(startPos, endPos, t);
                yield return null;
                // break;
            }
        }
        Vector3 startPos2 = transform.position;
        Vector3 endPos2 = startPos2 + Vector3.down * gridSize;
        float t2 = 0f;
        while (t2 < 1f)
        {
            t2 += Time.deltaTime * (fallSpeed / gridSize);
            transform.position = Vector3.Lerp(startPos2, endPos2, t2);
            yield return null;
        }
        isFalling = false;
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector2 checkPos = (Vector2)transform.position + Vector2.down * gridSize;
        Gizmos.DrawWireSphere(checkPos, 0.2f);
    }
}
