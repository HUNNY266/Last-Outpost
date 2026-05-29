using UnityEngine;

public class TitlePulse : MonoBehaviour
{
    public float speed = 2f;
    public float amount = 0.05f;

    Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        float pulse = 1 + Mathf.Sin(Time.time * speed) * amount;
        transform.localScale = startScale * pulse;
    }
}