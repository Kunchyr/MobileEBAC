using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathCollider : MonoBehaviour
{
    public GameObject objectToKill;
    public int MenuScene;

    private void OnTriggerEnter(Collider colision)
    {
        if (colision.transform.CompareTag("DamageDealer"))
        {
            Debug.Log("Player morto");
            Invoke("Kill", 0.1f);
        }
    }

    private void Kill()

    {
        SceneManager.LoadScene(MenuScene);
    }

}
