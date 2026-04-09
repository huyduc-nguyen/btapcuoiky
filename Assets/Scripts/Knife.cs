using UnityEngine;

public class Knife : MonoBehaviour
{
    public float speed;
    public bool ready;
    public AudioClip woodsound;
    public GameObject woodeffect;

    Rigidbody2D _rb;
    Process _process;
    BoxCollider2D _col;
    AudioSource _source;
    SpriteRenderer _spriteRenderer;
    BoxCollider2D _frontTrigger;
    BoxCollider2D _underTrigger;

    void Start()
    {
        KnifeHitProgress.Initialize();

        _rb = GetComponent<Rigidbody2D>();
        _process = GameObject.Find("Process").GetComponent<Process>();
        _col = GetComponent<BoxCollider2D>();
        _source = GetComponent<AudioSource>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _frontTrigger = transform.Find("front")?.GetComponent<BoxCollider2D>();
        _underTrigger = transform.Find("under")?.GetComponent<BoxCollider2D>();

        ready = true;
        ConfigureHitboxes();

        if (_rb != null)
        {
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        KnifeHitProgress.ApplySelectedSkin(_spriteRenderer);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && ready)
        {
            Throw();
        }
    }

    void Throw()
    {
        _rb.linearVelocity = new Vector2(0f, speed);
        ready = false;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.name != "Trunk")
        {
            return;
        }

        KnifeHitProgress.RecordKnifeLanded();

        if (woodeffect != null)
        {
            woodeffect.SetActive(true);
            Destroy(woodeffect, 2f);
        }

        if (_source != null && woodsound != null)
        {
            _source.PlayOneShot(woodsound);
        }

        _rb.isKinematic = true;
        _rb.linearVelocity = Vector2.zero;
        transform.SetParent(other.transform);

        if (_col != null)
        {
            _col.enabled = false;
        }

        _process.throwtrueknife++;
        if (_process.throwtrueknife == _process.target)
        {
            _process.toplam++;
            PlayerPrefs.SetInt("toplam", _process.toplam);
            PlayerPrefs.Save();
            _process.Smash();
        }
        else
        {
            _process.Spawn();
        }
    }

    void ConfigureHitboxes()
    {
        if (_col != null)
        {
            _col.offset = new Vector2(0f, -0.3f);
            _col.size = new Vector2(0.34f, 1.08f);
        }

        if (_frontTrigger != null)
        {
            _frontTrigger.offset = new Vector2(0f, 0.48f);
            _frontTrigger.size = new Vector2(0.2f, 0.34f);
        }

        if (_underTrigger != null)
        {
            _underTrigger.offset = new Vector2(0f, -0.46f);
            _underTrigger.size = new Vector2(0.2f, 0.42f);
        }
    }
}
