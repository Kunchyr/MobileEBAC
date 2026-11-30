using UnityEngine;

public class CoinCollider : MonoBehaviour
{
    public string tag = "Player";
    private void OnTriggerEnter(Collider colision)
    {
        if (colision.transform.CompareTag(tag))
            Collect();
    }
    protected virtual void Collect()
    {
        Debug.Log("Moeda coletada");
        Destroy(gameObject);
        OnCollect();
    }
    protected virtual void OnCollect()
    {
        Player.instance.AddCoins();
    }
}