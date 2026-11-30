using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] private float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    private float _time;

    // Reset the timer whenever the kick is activated.
    private void OnEnable()
    {
        _time = _lifetime;
    }

    // Disable this GameObject when time runs out.
    private void Update()
    {
        _time -= Time.deltaTime;

        if (_time <= 0.0f)
        {
            gameObject.SetActive(false);
        }
    }

    // Check if the colliding object is kickable.
    private void OnTriggerEnter2D(Collider2D other)
    {
        Kickable item = other.GetComponentInParent<Kickable>();

        if (item == null)
            return;

        item.Kick(_kickAmount);
    }
}