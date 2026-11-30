using UnityEngine;

public class TouchController : MonoBehaviour
{
    public Vector2 pastPosition;
    public float velocity = 1f;
    public float speedFoward = 5f;

    void Update()
    {
        transform.Translate(transform.forward * speedFoward * Time.deltaTime * 1f);

        if (Input.GetMouseButton(0))
        {
            Move(Input.mousePosition.x - pastPosition.x);
        }

        pastPosition = Input.mousePosition;
    }

    public void Move(float speed)
    {
        transform.position += Vector3.right * speed * Time.deltaTime * velocity;
    }
}
