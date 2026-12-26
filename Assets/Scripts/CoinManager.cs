using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [SerializeField] int puanMiktari = 5; //başlangıç için 5 puan arttırdık
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player")) //çarptığım nesnenin tagi player ise
        {
            other.GetComponent<HealthController>().PuanArttir(puanMiktari); //çarptığım nesne player ise onun içindeki healti bul ve puan arttır fonk çalıştır
            Destroy(gameObject); //puan alındıktan sonra coini yok ediyoruz
        }
    }
}
