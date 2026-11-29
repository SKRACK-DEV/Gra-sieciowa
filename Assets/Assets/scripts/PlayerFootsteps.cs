using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip stepClip;
    [SerializeField] private float stepInterval = 0.35f;
    [SerializeField] private float minSpeed = 0.5f;

    private Vector3 lastPos;
    private float timer;

    private void Start() => lastPos = transform.position;

    private void Update()
    {
        if (Time.deltaTime <= 0f) return;

        float speed = (transform.position - lastPos).magnitude / Time.deltaTime;
        lastPos = transform.position;

        timer -= Time.deltaTime;
        if (speed > minSpeed && timer <= 0f && stepClip != null)
        {
            source.PlayOneShot(stepClip);
            timer = stepInterval;
        }
    }
}