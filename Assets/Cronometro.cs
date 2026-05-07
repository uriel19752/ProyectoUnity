using UnityEngine;
using TMPro;
public class Cronometro : MonoBehaviour
{
    private float tiempo;
    private TextMeshProUGUI contadorTexto;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        contadorTexto = GameObject.Find("CronometroTexto").GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        tiempo += Time.deltaTime;
        int minutos = Mathf.FloorToInt(tiempo / 60F);
        int segundos = Mathf.FloorToInt(tiempo % 60F);
        int milisegundos = Mathf.FloorToInt((tiempo * 100F) % 100F);
        contadorTexto.text = string.Format("{0:00}:{1:00}:{2:00}", minutos, segundos, milisegundos);
    }
}
