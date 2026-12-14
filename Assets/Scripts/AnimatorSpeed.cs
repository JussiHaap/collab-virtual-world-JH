using UnityEngine;

public class AnimatorSpeed : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Transform tracked;   // the object that actually moves (player root)
    [SerializeField] float damping = 0.1f;

    static readonly int SpeedHash = Animator.StringToHash("Speed");
    Vector3 lastPos;

    void Awake()
    {
        if (!animator) animator = GetComponent<Animator>();
        if (!tracked) tracked = transform;
        lastPos = tracked.position;
    }

    void LateUpdate()
    {
        Vector3 delta = tracked.position - lastPos;
        delta.y = 0f;                                  // ignore vertical movement
        float speed = delta.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPos = tracked.position;

        animator.SetFloat(SpeedHash, speed, damping, Time.deltaTime);
    }
}