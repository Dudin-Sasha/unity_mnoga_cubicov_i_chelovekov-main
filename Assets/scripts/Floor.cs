using System.Collections;
using UnityEngine;

public class Floor : MonoBehaviour
{
    private float timeToDelete;
    private int steps;
    private SpriteRenderer spriteRenderer;
    private bool isDeleting;

    private void Start()
    {
        timeToDelete = SharedVariables.timeToDeleteFloor;
        steps = Mathf.Max(1, SharedVariables.oppSteps);
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (isDeleting || !collision.CompareTag("Player")) return;

        isDeleting = true;
        StartCoroutine(DeleteFloor());
    }

    private IEnumerator DeleteFloor()
    {
        float stepDuration = timeToDelete / steps;
        Color color = spriteRenderer.color;

        for (int i = 1; i <= steps; i++)
        {
            color.a = 1f - (float)i / steps;
            spriteRenderer.color = color;
            yield return new WaitForSeconds(stepDuration);
        }

        Destroy(gameObject);
    }
}
