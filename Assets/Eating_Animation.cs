using UnityEngine;

public class Eating_Animation : MonoBehaviour
{
    private Rigidbody2D rb;
    public float movementStrength;
    public bool isGameOver = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

void Update()
{
    if (!isGameOver)
    {
        if (
            Input.GetKeyDown(KeyCode.Space) || 
            Input.GetMouseButtonDown(0)
        )
        {
            rb.linearVelocity = Vector2.up * movementStrength;
        }

        ClampToScreen();
    }
}

    void ClampToScreen()
    {
        float minY = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0)).y;
        float maxY = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0)).y;

        Vector3 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, minY + 1f, maxY - 1f);

        transform.position = pos;
    }

    public void TriggerGameOver()
    {
        isGameOver = true;

        rb.gravityScale = 2;
        rb.angularVelocity = 200;
    }
}