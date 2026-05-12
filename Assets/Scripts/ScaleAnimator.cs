using UnityEngine;

public class ScaleAnimator : MonoBehaviour
{
    [Header("Налаштування анімації")]
    public float animationSpeed = 2f; 

    private Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        float scaleMultiplier = 1f + Mathf.PingPong(Time.time * animationSpeed, 1f);

        
        transform.localScale = new Vector3(
            baseScale.x * scaleMultiplier,
            baseScale.y * scaleMultiplier,
            baseScale.z
        );
    }
}