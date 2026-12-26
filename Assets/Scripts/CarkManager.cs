using UnityEngine;

public class CarkManager : MonoBehaviour
{
    public Transform carkObjesi;

    public float donusHizi = 100f;

    public float hareketHizi = 2f;

    public float maxPosition = 1.3f;
    public float minPosition = -1.3f;

    private void Update()
    {
        carkObjesi.Rotate(Vector3.right * donusHizi * Time.deltaTime); //kendi etrafında dönmesini sağladık

        float hareketYonu = Mathf.PingPong(Time.time * hareketHizi, maxPosition - minPosition) + minPosition; //hesaplattığımız mesafenin arasında başlayan zamanla ilerleyerek verdiğimiz hızda süre devam eder

        carkObjesi.transform.localPosition = new Vector3(carkObjesi.transform.localPosition.x, 
            carkObjesi.transform.localPosition.y, hareketYonu); //nesnenin içinde olduğu için localdeki pozisyonu değiştiriyoruz. x ve y pozisyonu aynı kalırken z bizim belirlediğimiz yönde hareket ediyor
    }

}
