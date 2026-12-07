using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    private AudioSource portalSound;

    public string nextLevel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        portalSound = GameObject.Find("PortalSound").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            portalSound.Play();

            Invoke("ChangeLevel", portalSound.clip.length);
        }
    }
    void ChangeLevel()
    {
        SceneManager.LoadScene(nextLevel);
    }

}
