using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mole : MonoBehaviour
{
    [Header("Graphics")]
    [SerializeField] private Sprite mole;
    [SerializeField] private Sprite moleHardHat;
    [SerializeField] private Sprite moleHatBroken;
    [SerializeField] private Sprite moleHit;
    [SerializeField] private Sprite moleHatHit;
    [SerializeField] private Sprite human;
    [SerializeField] private Sprite bomb;
    private SpriteRenderer spriteRenderer;

    [Header("GameManager")]
    [SerializeField] private GameManager gameManager;

    private Vector2 startPosition = new Vector2(0f, -2.56f);
    private Vector2 endPosition = Vector2.zero;

    private float showDuration = 0.5f;
    private float duration = 1f;

    private bool hittable = true;
    public enum MoleType { Standard, HardHat, Bomb, Human };
    private MoleType moleType;
    private float hardRate = 0.5f;
    private float bombRate = 0.5f;
    private float humanRate = 1f;

    private Animator animator;
    private BoxCollider2D boxCollider2D;
    private Vector2 boxOffset;
    private Vector2 boxSize;
    private Vector2 boxOffsetHidden;
    private Vector2 boxSizeHidden;

    private int lives;
    private int moleIndex = 0;

    private float gameTime = 0f;  // Waktu permainan

    private AudioSource audioSource; // Referensi AudioSource untuk mole
    public AudioClip moleHitSound;

    private Rigidbody2D rB;

    private IEnumerator ShowHide(Vector2 start, Vector2 end) {
        transform.localPosition = start;

        float elapsed = 0f;
        while (elapsed < showDuration) {
            transform.localPosition = Vector2.Lerp(start, end, elapsed / showDuration);
            boxCollider2D.offset = Vector2.Lerp(boxOffsetHidden, boxOffset, elapsed / showDuration);
            boxCollider2D.size = Vector2.Lerp(boxSizeHidden, boxSize, elapsed / showDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = end;
        boxCollider2D.offset = boxOffset;
        boxCollider2D.size = boxSize;

        yield return new WaitForSeconds(duration);

        elapsed = 0f;
        while (elapsed < showDuration) {
            transform.localPosition = Vector2.Lerp(end, start, elapsed / showDuration);
            boxCollider2D.offset = Vector2.Lerp(boxOffset, boxOffsetHidden, elapsed / showDuration);
            boxCollider2D.size = Vector2.Lerp(boxSize, boxSizeHidden, elapsed / showDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = start;
        boxCollider2D.offset = boxOffsetHidden;
        boxCollider2D.size = boxSizeHidden;

        if (hittable) {
            hittable = false;
            gameManager.Missed(moleIndex, moleType != MoleType.Bomb);
        }
    }

    private void OnMouseDown() {
        // Cek apakah game dalam keadaan dijeda, jika iya abaikan klik
    if (gameManager.IsGameOver() || gameManager.IsPaused()) {
        return; // Abaikan klik jika game dijeda
    }

        if (moleHitSound != null)
        {
            AudioManager.Instance.PlaySFX(moleHitSound);
        }

            switch (moleType) {
                case MoleType.Standard:
                    spriteRenderer.sprite = moleHit;
                    gameManager.AddScore(moleIndex);
                    StopAllCoroutines();
                    StartCoroutine(QuickHide());
                    hittable = false;
                    break;
                case MoleType.HardHat:
                    if (lives == 2) {
                        spriteRenderer.sprite = moleHatBroken;
                        lives--;
                    } else {
                        spriteRenderer.sprite = moleHatHit;
                        gameManager.AddScore(moleIndex);
                        StopAllCoroutines();
                        StartCoroutine(QuickHide());
                        hittable = false;
                    }
                    break;
                case MoleType.Bomb:
                    gameManager.GameOver(1);
                    break;
                case MoleType.Human:
                    gameManager.PenaltyScore(moleIndex);
                    StartCoroutine(QuickHide());
                    hittable = false;
                    break;
                default:
                    break;
            }
        
    }

    // Function to play the hit sound
    // void PlayHitSound() {
    //     if (audioSource != null && hitSound != null) {
    //         audioSource.PlayOneShot(hitSound); // Play the sound once when mole is hit
    //     }
    // }

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        boxCollider2D = GetComponent<BoxCollider2D>();

        boxOffset = boxCollider2D.offset;
        boxSize = boxCollider2D.size;
        boxOffsetHidden = new Vector2(boxOffset.x, -startPosition.y / 2f);
        boxSizeHidden = new Vector2(boxSize.x, 0f);

        audioSource = GetComponent<AudioSource>(); // Ensure AudioSource is initialized
    }

    private IEnumerator QuickHide() {
        yield return new WaitForSeconds(0.25f);
        if (!hittable) {
            Hide();
        }
    }

    public void Hide() {
        transform.localPosition = startPosition;
        boxCollider2D.offset = boxOffsetHidden;
        boxCollider2D.size = boxSizeHidden;
    }


    private void CreateNext() {

          if (gameTime >= 30f) {
            hardRate = Mathf.Lerp(hardRate, 1f, Time.deltaTime * 0.1f); // Meningkatkan peluang secara bertahap
        }
        float random = Random.Range(0f, 1f);
        if (random < bombRate) {
            moleType = MoleType.Bomb;
            spriteRenderer.sprite = bomb;
            // animator.enabled = true;
        } else if (random < bombRate + humanRate) {
            moleType = MoleType.Human;
            spriteRenderer.sprite = human;
            // animator.enabled = false;
        } else {
            random = Random.Range(0f, 1f);
            if (random < hardRate) {
                moleType = MoleType.HardHat;
                spriteRenderer.sprite = moleHardHat;
                lives = 2;
            } else {
                moleType = MoleType.Standard;
                spriteRenderer.sprite = mole;
                lives = 1;
            }
        }

        hittable = true;
    }

    private void SetLevel(int level) {
        bombRate = Mathf.Min(level * 0.025f, 0.25f);
        humanRate = Mathf.Min(level * 0.025f, 0.5f);
        hardRate = Mathf.Min(level * 0.025f, 1f);

        float durationMin = Mathf.Clamp(1 - level * 0.1f, 0.01f, 1f);
        float durationMax = Mathf.Clamp(2 - level * 0.1f, 0.01f, 2f);
        duration = Random.Range(durationMin, durationMax);
    }

    public void Activate(int level) {
        SetLevel(level);
        CreateNext();
        StartCoroutine(ShowHide(startPosition, endPosition));
    }

    void Update() {
              // Mengupdate waktu permainan
        gameTime += Time.deltaTime;

        // Menambah peluang mole bertopi keras saat sisa waktu mencapai 1 menit 10 detik (70 detik)
        if (gameTime >= 70f) {
            // Meningkatkan hardRate lebih cepat
            hardRate = Mathf.Lerp(hardRate, 1f, Time.deltaTime * 0.2f); // Mempercepat peningkatan peluang
        }
    }

    public void SetIndex(int index) {
        moleIndex = index;
    }

    public void StopGame() {
        hittable = false;
        StopAllCoroutines();
    }
}