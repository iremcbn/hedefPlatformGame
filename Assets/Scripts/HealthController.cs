using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthController : MonoBehaviour
{
    [SerializeField]
    private GameObject gameOverPanel;
    public int maxCan = 100;

    public int toplamPuan = 0;

    int gecerliCan;

    private void Start()
    {
        gecerliCan = maxCan; //geçerli canı max cana eşitledik
    }

    public void HasarAl(int hasarMiktari) //engel içinden tetiklenir. engele göre hasar sayısı değiştiği için
    {
        gecerliCan -= hasarMiktari;

        if(gecerliCan <=0) //eğer can sıfır ise nesneyi kaybet
        {
            gecerliCan = 0;
            gameOverPanel.SetActive(true);
            gameObject.SetActive(false);
        }
    }

    public void PuanArttir(int puanMiktari)
    {
        toplamPuan += puanMiktari; //her coin2 çarptığımızda puanı arttır
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
