using System.Collections;
using UnityEngine;

public class SpawnEnemyManager : MonoBehaviour
{
    public GameObject objePrefab; //spawn(fırlatılacak) edilecek nesne

    public float spawnAraligi = 4f;
    public float yokEtmeSuresi = 3f;


    private void Start()
    {
        StartCoroutine(routine: SpawnRouitine());
    }

    IEnumerator SpawnRouitine()
    {
        while(true) //spawn işlemi sürekli gerçekleşecek
        {
            SpawnObje(); //objeyi çalıştır
            yield return new WaitForSeconds(spawnAraligi); //bu kadar süre beklesin
        }
    }

    void SpawnObje() //objeyi oluştursun
    {
        GameObject yeniEngel = Instantiate(objePrefab, transform.position, Quaternion.identity); //objemiz yeniengele atandı. Ancak nesnenin kendisini değil, oluşturulan nesneyi temsil eden referansı saklıyoruz.
        Destroy(yeniEngel, yokEtmeSuresi); //engeli girdiğimiz saniye sonra yok et
    }
}
