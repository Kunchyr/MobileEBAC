using UnityEngine;

public class Lerp : MonoBehaviour
{
    public Transform target;
    public float lerpSpeed = 1f;

    public void Update()
    {
        transform.position = Vector3.Lerp(transform.position, target.position, Time.deltaTime * lerpSpeed);
    }
}
