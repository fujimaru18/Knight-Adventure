using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    public void DestroyCoin()
    {
        Destroy(gameObject);
    }
    public int GetCoinValue()
    {
        return coinValue;
    }    
}
