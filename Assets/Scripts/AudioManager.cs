
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Archivos de audio")]
    public AudioClip musicaFondo;
    public AudioClip sonidoBurbuja;

    private AudioSource musica;
    private AudioSource voz;
    private AudioSource efectos;

    private float volumenNormal = 0.020f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musica = gameObject.AddComponent<AudioSource>();
        voz = gameObject.AddComponent<AudioSource>();
        efectos = gameObject.AddComponent<AudioSource>();

        musica.loop = true;
        musica.playOnAwake = false;
        musica.volume = volumenNormal;

        voz.playOnAwake = false;
        voz.volume = 0.2f; // Voces al 20 %
        efectos.playOnAwake = false;

        if (musicaFondo != null)
        {
            musica.clip = musicaFondo;
            musica.Play();
        }
    }

    void Update()
    {
        if (musica == null || voz == null)
            return;

        float volumenObjetivo = voz.isPlaying ? 0.005f : volumenNormal;

        musica.volume = Mathf.MoveTowards(
            musica.volume,
            volumenObjetivo,
            Time.unscaledDeltaTime * 0.15f
        );
    }

    public void ReproducirVoz(AudioClip clip)
    {
        if (clip == null) return;

        voz.Stop();
        voz.clip = clip;
        voz.Play();
    }

    public void ReproducirBurbuja()
    {
        if (sonidoBurbuja != null)
            efectos.PlayOneShot(sonidoBurbuja);
    }

    public void AlternarSonido()
    {
        AudioListener.pause = !AudioListener.pause;
    }
}
