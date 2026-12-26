using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform hedef; //takip edeceğimiz nesne

    Vector3 mesafe = Vector3.zero;

    public float takipHizi = 0.15f;

    private void Start()
    {
        mesafe = transform.position-hedef.position; //hedef ve kamera arasındaki mesafeyi bulur
    }

    private void LateUpdate()
    {
        //transform.position = hedef.position + mesafe; //Kamera ile hedef arasındaki konum farkını hesaplıyor.

        Vector3 mevcutPos = transform.position; //kameranın poz aktardık

        //mevcutpos x değeri değişmiyor, y değişebilir
        Vector3 hedefPos = new Vector3(mevcutPos.x, hedef.position.y + mesafe.y, hedef.position.z + mesafe.z);

        Vector3 yeniPosizyon = Vector3.Lerp(transform.position, hedefPos, takipHizi); //İki konum arasında yumuşak geçiş sağlar.

        //üstedki satır olmasaydı aşağıda hedefPos kullanacaktık
        
        transform.position = yeniPosizyon; //Kameranın yeni konumunu uygular.
    }
}
