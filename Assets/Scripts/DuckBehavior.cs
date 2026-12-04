using UnityEngine;
using System.Collections;

public class DuckBehavior : MonoBehaviour
{
    public AudioClip QuackSound;
    public AudioClip ShotSound;
    public AudioClip FallingSound;
    public AudioClip FlappingSound;
    public AudioClip DropSound;

    public float speed = 3f;
    public float amplitude = 0.5f; // Intensité du zig-zag
    public float frequency = 2f;   // Vitesse du zig-zag
    public float fallSpeed = 8f;   // Vitesse de chute après avoir été touché

    public GameManager gm;

    public SpriteRenderer background;

    private Vector2 direction;
    private bool isDead = false;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        direction = new Vector2(Random.Range(-1f, 1f), Random.Range(0.5f, 1f)).normalized;
        StartCoroutine(ChangeDirectionRoutine());

        GameObject bgObj = GameObject.Find("Background");
        if (bgObj != null) background = bgObj.GetComponent<SpriteRenderer>();

        GameObject gmObj = GameObject.Find("GameManager");
        if (gmObj != null) gm = gmObj.GetComponent<GameManager>();
    }

    void Update()
    {
        if (!isDead)
        {
            Vector2 velocity = direction * speed;
            velocity.y += Mathf.Sin(Time.time * frequency) * amplitude;
            rb.linearVelocity = velocity;

            ConstraintToBackground();
        }
    }

    public void DuckShot()
    {
        Animator anim = GetComponent<Animator>();
        if (anim != null) anim.SetTrigger("Shot");
    }

    void PlayShotSound()
    {
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && ShotSound != null) audio.PlayOneShot(ShotSound);
    }

    void PlayFallingSound()
    {
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && FallingSound != null) audio.PlayOneShot(FallingSound);
    }

    void PlayFlappingSound()
    {
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && FlappingSound != null) audio.PlayOneShot(FlappingSound);
    }

    void PlayDropSound()
    {
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && DropSound != null) audio.PlayOneShot(DropSound);
    }

    public void Hit()
    {
        if (isDead) return;

        isDead = true;
        rb.linearVelocity = Vector2.zero; // Stoppe le vol net

        // Désactive le collider pour qu'on ne puisse pas le tirer plusieurs fois
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        DuckShot(); // Déclenche l'animation "Shot"

        // Met à jour l'UI dans le GameManager
        if (gm != null) gm.UIDuckHit();

        // Laisse un tout petit répit pour l'animation, puis lance la chute
        Invoke("Fall", 0.5f);
    }

    void Fall()
    {
        // On active la gravité ou on le fait descendre en vitesse constante
        rb.gravityScale = 1;
        rb.linearVelocity = Vector2.down * fallSpeed;

        // On lance la coroutine pour le détruire après qu'il soit sorti de l'écran
        StartCoroutine(DieAndCleanup());
    }

    IEnumerator DieAndCleanup()
    {
        // Temps de chute avant la destruction définitive
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }

    void ConstraintToBackground()
    {
        if (background == null) return;

        Bounds b = background.bounds;
        Vector3 pos = transform.position;

        float margin = 0.5f;

        float clampedX = Mathf.Clamp(pos.x, b.min.x + margin, b.max.x - margin);
        float clampedY = Mathf.Clamp(pos.y, b.min.y + margin, b.max.y - margin);

        if (pos.x != clampedX) direction.x *= -1;
        if (pos.y != clampedY) direction.y *= -1;

        transform.position = new Vector3(clampedX, clampedY, pos.z);
    }

    IEnumerator ChangeDirectionRoutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(Random.Range(1.5f, 3f));
            direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-0.5f, 0.5f)).normalized;
            FlipSprite();
        }
    }

    void FlipSprite()
    {
        Vector3 newScale = transform.localScale;
        if (direction.x > 0)
        {
            newScale.x = Mathf.Abs(newScale.x);
        }
        else if (direction.x < 0)
        {
            newScale.x = -Mathf.Abs(newScale.x);
        }
        transform.localScale = newScale;
    }

    public void FlyAway()
    {
        if (isDead) return;

        isDead = true;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        direction = Vector2.up;
        speed = 10f;

        Debug.Log("Le canard s'échappe !");
        Destroy(gameObject, 2.0f);
    }
}