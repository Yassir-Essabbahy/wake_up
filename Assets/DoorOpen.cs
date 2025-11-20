using UnityEngine;
using UnityEngine.Playables;

public class DoorOpen : MonoBehaviour
{
    public PlayableDirector openDirector;       // Drag the PlayableDirector here
    public BoxCollider DoorCollider;            // The door's trigger collider
    public AudioSource AD;                      // The door's AudioSource
    public AudioClip openSound;
    public GameObject obg;                 // The sound to play when opening

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand"))
        {
            Debug.Log("Ahmeed");

            if (openDirector != null)
            {
                openDirector.time = 0;
                openDirector.Play();
            }
            if (DoorCollider != null)
            {
                DoorCollider.enabled = false;
            }
            if (AD != null && openSound != null)
            {
                AD.PlayOneShot(openSound);
            }
             if (AD != null && openSound != null)
            {
                Invoke("Take",2f);
            }
            
        }
    }
    public void Take()
    {
        obg.SetActive(false);
    }
}
