using UnityEngine;

public class RotateController : MonoBehaviour
{
    //public Vector3 donusHizi = new Vector3(0, 45, 0); //y ekseninde dnönüş hızı verdik

    public float donusHizi = 100f;

    public Transform donecekTransform; //döndürülecek nesneyi Inspector üzerinden seçiyoruz. Yani bu scriptin bulunduğu nesneyi değil, istediğimiz başka bir nesneyi de döndürebiliriz.

    private void Update()
    {
        //donecekTransform.Rotate(donusHizi*Time.deltaTime); //dönme işlemini gerçekleştirdik
        donecekTransform.Rotate(Vector3.up*donusHizi*Time.deltaTime); //Unity'de yukarı yönü temsil eder. Değeri (0, 1, 0) olduğu için Y ekseninde pozitif yönü belirtir. Dönüş işleminde kullanıldığında nesnenin Y ekseni etrafında dönmesini sağlar.
    }
}
