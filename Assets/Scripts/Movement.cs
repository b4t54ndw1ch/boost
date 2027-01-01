using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] float thrustStrength = 10f;
    [SerializeField] float rotationStrength = 100f;
    [SerializeField] AudioClip mainEngineClip;
    [SerializeField] ParticleSystem mainBoosterParticles;
    [SerializeField] ParticleSystem leftBoosterParticles;
    [SerializeField] ParticleSystem rightBoosterParticles;

    Rigidbody rb;
    AudioSource audioSource;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }


    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }

    private void OnDisable()
    {
        thrust.Disable();
        rotation.Disable();
    }

    void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
            PlayMainParticles();
            PlayAudio();

        }
        else
        {
            StopMainParticles();
            StopAudio();
        }
    }

    private void ProcessRotation()
    {
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            ApplyRotation(rotationStrength);
            PlayRightParticles();
        }
        else if (rotationInput > 0)
        {
            ApplyRotation(-rotationStrength);
            PlayLeftParticles();
        }
        else
        {
            StopLeftParticles();
            StopRightParticles();
        }
    }

    private void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
        rb.freezeRotation = false;
    }

    private void PlayAudio()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(mainEngineClip);
        }

    }

    private void StopAudio()
    {
        audioSource.Stop();
    }

    private void PlayMainParticles()
    {
        if (!mainBoosterParticles.isPlaying)
        {
            mainBoosterParticles.Play();
        }

    }

    private void PlayLeftParticles()
    {
        if (!leftBoosterParticles.isPlaying)
        {
            StopRightParticles();
            leftBoosterParticles.Play();
        }

    }

    private void PlayRightParticles()
    {
        if (!rightBoosterParticles.isPlaying)
        {
            StopLeftParticles();
            rightBoosterParticles.Play();
        }
    }

    private void StopMainParticles()
    {
        mainBoosterParticles.Stop();
    }
    private void StopLeftParticles()
    {
        leftBoosterParticles.Stop();
    }
    private void StopRightParticles()
    {
        rightBoosterParticles.Stop();
    }
}








