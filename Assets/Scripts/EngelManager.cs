using UnityEngine;

public class EngelManager : MonoBehaviour
{
    [SerializeField] //hasar miktarını dışarıdan kontrol edebilmek için
    private int hasarMiktari;

    //çarpışma varsa OnCollision kullanılır. 
    private void OnCollisionEnter(Collision collision) //çarpıştığımız nesnenin adı collision
    {
        if(collision.gameObject.CompareTag("Player")) //eğer çarptığım nesnenin tagi player ise
        {
            collision.gameObject.GetComponent<HealthController>().HasarAl(hasarMiktari); //healthcontrollerın içindeki hasaralı çalıştır
        }
    }

}
