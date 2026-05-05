using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    private float screenBoundsX = 8.5f;

    public int maxLives = 3;
    private int currentLives;
    private bool isInvulnerable = false;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentLives = maxLives;
    }

    public void ResetLives()
    {
        currentLives = maxLives;
        isInvulnerable = false;
        StopAllCoroutines();
        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = 1f;
            spriteRenderer.color = c;
        }
        if (GameManager.Instance != null)
            GameManager.Instance.UpdateLives(currentLives);
    }

    void Update()
    {
        float moveX = 0f;
        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            if (UnityEngine.InputSystem.Keyboard.current.leftArrowKey.isPressed || UnityEngine.InputSystem.Keyboard.current.aKey.isPressed)
                moveX = -1f;
            else if (UnityEngine.InputSystem.Keyboard.current.rightArrowKey.isPressed || UnityEngine.InputSystem.Keyboard.current.dKey.isPressed)
                moveX = 1f;
        }

        Vector3 newPos = transform.position + new Vector3(moveX, 0, 0) * speed * Time.deltaTime;
        
        // Limitar movimiento a la pantalla
        newPos.x = Mathf.Clamp(newPos.x, -screenBoundsX, screenBoundsX);
        transform.position = newPos;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") && !isInvulnerable)
        {
            currentLives--;
            
            if (GameManager.Instance != null)
                GameManager.Instance.UpdateLives(currentLives);

            Destroy(collision.gameObject); // Destruir el obstáculo que nos golpeó

            if (currentLives <= 0)
            {
                GameManager.Instance.GameOver();
                gameObject.SetActive(false);
            }
            else
            {
                StartCoroutine(InvulnerabilityRoutine());
            }
        }
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;
        float duration = 2f;
        float blinkInterval = 0.15f;

        while (elapsed < duration)
        {
            // Parpadear: alternar la visibilidad
            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                c.a = c.a > 0.5f ? 0.2f : 1f;
                spriteRenderer.color = c;
            }
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        // Restaurar visibilidad completa
        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = 1f;
            spriteRenderer.color = c;
        }
        isInvulnerable = false;
    }
}
