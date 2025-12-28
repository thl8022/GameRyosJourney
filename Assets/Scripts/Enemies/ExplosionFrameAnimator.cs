using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ExplosionFrameAnimator : MonoBehaviour
{
    [Header("Frames da explosão (ordem)")]
    public Sprite[] frames;

    [Header("Config")]
    public float frameRate = 0.06f;        // tempo entre frames (segundos)
    public bool playOnStart = true;        // toca automaticamente ao Spawn
    public int startFrame = 0;             // normalmente 0

    [Header("Opcional")]
    public AudioClip sound;                // som da explosão (opcional)
    public float soundVolume = 1f;

    SpriteRenderer sr;
    int index;
    float timer;
    bool playing = false;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) enabled = false;
    }

    private void Start()
    {
        index = Mathf.Clamp(startFrame, 0, (frames != null && frames.Length > 0) ? frames.Length - 1 : 0);
        if (frames != null && frames.Length > 0)
        {
            sr.sprite = frames[index];
            if (playOnStart) Play();
        }
        else
        {
            // nada pra animar -> destruir rápido
            Destroy(gameObject, 0.1f);
        }
    }

    public void Play()
    {
        playing = true;
        timer = 0f;
    }

    private void Update()
    {
        if (!playing) return;

        timer += Time.deltaTime;
        if (timer >= frameRate)
        {
            timer = 0f;
            index++;
            if (index >= frames.Length)
            {
                // garantir que último sprite não fique preso
                sr.sprite = null;
                Destroy(gameObject);
                return;
            }
            sr.sprite = frames[index];
        }
    }

    
}
