using UnityEngine;

public class PlayerController : MonoBehaviour
{
   [SerializeField] //unity içerisinde ulaşabilir hale getiriyoruz ve private kalmasının sağlıyoruz

   private GameObject gameOverPanel;
   
   private float moveSpeed = 5f; //hız değeri atadık.

   Rigidbody rb;

   private void Awake()
   {
      rb = GetComponent<Rigidbody>(); //rigidbody atadık
   }

   private void Update()
   {
      float moveHorizontal = Input.GetAxis("Horizontal"); //klavyeden a-d, sağ-sol tuşlarına -1 ve +1 değer veriyor
      float moveVertical = Input.GetAxis("Vertical"); //ileri geri hali

      Vector3 movement = new Vector3(moveHorizontal,0,moveVertical)*moveSpeed; //x ve z'ye değer verdik ve y değeri 0 kaldı. hızlandırdık

      rb.linearVelocity = movement; //movement ile eşitle ve hareketi gerçcekleştir
   }

   private void OnCollisionEnter(Collision collision)
   {
      if(collision.gameObject.CompareTag("Finish")) //eğer geldiğimiz nesnennin tagi finish ise
      {
         gameOverPanel.SetActive(true);
      }
   }
}
