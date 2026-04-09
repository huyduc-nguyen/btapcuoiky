using UnityEngine;

public class KnifeHit : MonoBehaviour
{
    public AudioClip sound;
    public GameObject appleeffect;

    Rigidbody2D _rb;
    Process _process;
    AudioSource _source;

    void Start()
    {
        _rb = GetComponentInParent<Rigidbody2D>();
        _process = GameObject.Find("Process").GetComponent<Process>();
        _source = GetComponentInParent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null || other.transform.root == transform.root)
        {
            return;
        }

        if (other.CompareTag("under") || other.CompareTag("trap"))
        {
            if (_source != null && sound != null)
            {
                _source.PlayOneShot(sound);
            }

            if (_rb != null)
            {
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, -20f);
            }

            _process.gameover = true;
        }

        if (!other.CompareTag("apple"))
        {
            return;
        }

        if (appleeffect != null)
        {
            appleeffect.SetActive(true);
            Destroy(appleeffect, 2f);
        }

        int reward = KnifeHitProgress.RecordAppleCollected();
        _process.OnAppleCollected(reward);
        Destroy(other.gameObject);
    }
}
