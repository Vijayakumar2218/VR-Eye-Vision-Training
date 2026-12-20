using UnityEngine;

public class SliceAudioManager : MonoBehaviour
{
    public static SliceAudioManager Instance { get; private set; }

    public AudioClip[] slashClips;
    public AudioClip comboClip;
    public AudioClip explosionClip;

    private AudioSource sfxSource;
    private int sliceCount;
    private float comboTimer;
    private float comboWindow = 0.5f;

    private void Awake()
    {
        Instance = this;
        sfxSource = GetComponent<AudioSource>();
        if (sfxSource == null)
            sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    private void Update()
    {
        if (sliceCount > 0)
        {
            comboTimer += Time.deltaTime;
            if (comboTimer > comboWindow)
            {
                sliceCount = 0;
                comboTimer = 0f;
            }
        }
    }

    public void PlaySliceSound()
    {
        sliceCount++;
        comboTimer = 0f;

        if (sliceCount >= 3 && comboClip != null)
        {
            sfxSource.PlayOneShot(comboClip, 1f);
            sliceCount = 0;
        }
        else if (slashClips != null && slashClips.Length > 0)
        {
            AudioClip clip = slashClips[Random.Range(0, slashClips.Length)];
            sfxSource.PlayOneShot(clip, 0.7f);
        }
    }

    public void PlayExplosionSound()
    {
        if (explosionClip != null)
            sfxSource.PlayOneShot(explosionClip, 1f);
    }
}
