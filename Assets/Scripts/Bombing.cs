using UnityEngine;

public class Bombing : MonoBehaviour
{
    private bool hasExploded;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Explode(other.GetComponent<Blade>());
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!hasExploded && other.CompareTag("Player"))
        {
            Explode(other.GetComponent<Blade>());
        }
    }

    private void Explode(Blade blade)
    {
        if (hasExploded) return;
        hasExploded = true;

        // Play explosion sound
        if (SliceAudioManager.Instance != null)
            SliceAudioManager.Instance.PlayExplosionSound();

        // Scatter bomb parts for visual effect
        GetComponent<Collider>().enabled = false;
        foreach (Transform child in transform)
        {
            Rigidbody childRb = child.GetComponent<Rigidbody>();
            if (childRb == null)
                childRb = child.gameObject.AddComponent<Rigidbody>();

            childRb.useGravity = true;
            Vector3 dir = (child.position - transform.position).normalized + Vector3.up;
            childRb.AddForce(dir * Random.Range(5f, 12f), ForceMode.Impulse);
            childRb.AddTorque(Random.insideUnitSphere * 10f, ForceMode.Impulse);
        }

        // Notify game manager
        FindAnyObjectByType<GameManager>().Bombed();
    }
}
