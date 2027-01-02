using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;


public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float sceneLoadDelay = 2f;
    [SerializeField] AudioClip crashSFX;
    [SerializeField] AudioClip successSFX;
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;
    [SerializeField] InputAction loadNextLevel;
    [SerializeField] InputAction reloadLevel;

    AudioSource audioSource;

    bool isControllable = true;
    bool isCollidable = true;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        RespondToDebugKeys();
    }

    void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNextLevel();
            Debug.Log("Loading next level");
        }
        else if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ReloadLevel();
            Debug.Log("Reloading level");
        }

        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollidable = !isCollidable;
            Debug.Log("Collidable: " + isCollidable);
        }
    }

    private void OnCollisionEnter(Collision other)
    {

        if (!isControllable || !isCollidable) return;

        switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Hit Friendly");
                break;
            case "Finish":
                StartSuccessSequence();
                break;
            case "Fuel":
                Debug.Log("Hit Fuel");
                Destroy(other.gameObject);
                break;
            default:
                StartCrashSequence();
                break;
        }
    }

    private void LoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentScene + 1;

        if (nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 0;
        }

        SceneManager.LoadScene(nextScene);
    }

    private void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }

    private void StartCrashSequence()
    {
        DisableMovement();
        StopAudio();
        audioSource.PlayOneShot(crashSFX);
        crashParticles.Play();
        Invoke("ReloadLevel", sceneLoadDelay);
    }

    void StartSuccessSequence()
    {
        DisableMovement();
        StopAudio();
        audioSource.PlayOneShot(successSFX);
        successParticles.Play();
        Debug.Log("Success");
        Invoke("LoadNextLevel", sceneLoadDelay);
    }

    void DisableMovement()
    {
        isControllable = false;
        GetComponent<Movement>().enabled = false;
    }

    void StopAudio()
    {
        audioSource.Stop();
    }
}
