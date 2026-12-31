using UnityEngine;
using UnityEngine.SceneManagement;


public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float sceneLoadDelay = 2f;
    [SerializeField] AudioClip crashClip;
    [SerializeField] AudioClip levelCompleteClip;

    AudioSource audioSource;

    bool isControllable = true;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision other)
    {

        if (!isControllable) return;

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
        // add sfx and particles
        StopAudio();
        audioSource.PlayOneShot(crashClip);
        DisableMovement();
        Debug.Log("Crashed");
        Invoke("ReloadLevel", sceneLoadDelay);
    }

    void StartSuccessSequence()
    {
        // add sfx and particles
        StopAudio();
        audioSource.PlayOneShot(levelCompleteClip);
        DisableMovement();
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
