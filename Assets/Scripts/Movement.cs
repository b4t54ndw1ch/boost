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

    void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            StartThrusting();

        }
        else
        {
            StopThrusting();
        }
    }

    private void StartThrusting()
    {
        rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
        PlayMainThrust();
        PlayMainParticles();
    }

    private void StopThrusting()
    {
        audioSource.Stop();
        mainBoosterParticles.Stop();
    }

    private void PlayMainThrust()
    {
        if (!audioSource.isPlaying)
            audioSource.PlayOneShot(mainEngineClip);
    }

    private void PlayMainParticles()
    {
        if (!mainBoosterParticles.isPlaying)
        {
            mainBoosterParticles.Play();
        }
    }

    private void ProcessRotation()
    {
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            RotateRight();
        }
        else if (rotationInput > 0)
        {
            RotateLeft();
        }
        else
        {
            StopRotating();
        }
    }

    private void RotateRight()
    {
        ApplyRotation(rotationStrength);
        PlayRightParticles();
    }

    private void RotateLeft()
    {
        ApplyRotation(-rotationStrength);
        PlayLeftParticles();
    }

    private void StopRotating()
    {
        StopLeftParticles();
        StopRightParticles();
    }

    private void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
        rb.freezeRotation = false;
    }

    private void OnDisable()
    {
        thrust.Disable();
        rotation.Disable();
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

    private void StopLeftParticles()
    {
        leftBoosterParticles.Stop();
    }

    private void StopRightParticles()
    {
        rightBoosterParticles.Stop();
    }

}








