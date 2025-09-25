using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject[] levels; // arrástralos desde el inspector
    private int currentLevel = 0;
    private int blocksRemaining;
    
    public AudioClip[] levelMusic; // una canción por nivel
    private AudioSource musicSource;
    private AudioSource sfxSource;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        // Configurar el AudioSource para música
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;   // que la música se repita
        musicSource.volume = 0.5f; // ajusta a tu gusto

        
        // SFX
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.volume = 1.0f;
    }


    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }

    void Start()
    {
        LoadLevel(currentLevel);
    }

    void LoadLevel(int index)
    {
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i].SetActive(i == index);
        }

        // contar bloques en el nivel activo
        blocksRemaining = levels[index].GetComponentsInChildren<Block>().Length;

        //Reproducir la música de este nivel
        if (levelMusic.Length > index && levelMusic[index] != null)
        {
            musicSource.clip = levelMusic[index];
            musicSource.Play();
        }
    }

    public void BlockDestroyed()
    {
        blocksRemaining--;

        if (blocksRemaining <= 0)
        {
            currentLevel++;

            if (currentLevel < levels.Length)
            {
                LoadLevel(currentLevel);
            }
            else
            {
                Debug.Log("¡Ganaste!");
                musicSource.Stop();
            }
        }
    }
}
