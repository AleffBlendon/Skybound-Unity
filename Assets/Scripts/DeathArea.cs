using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathArea : MonoBehaviour
{
    private AudioSource deathSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deathSound = GameObject.Find("DeathSound").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GameManager.score = 0;
            GameManager.deaths++;
            deathSound.Play();

            Invoke("RestartLevel", deathSound.clip.length);
        }
    }
    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

