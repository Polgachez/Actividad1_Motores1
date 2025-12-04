using UnityEngine;
using TMPro;

public class WinZone : MonoBehaviour
{
    // VARIABLES PÚBLICAS

    public TMP_Text winText;      // Texto del canvas que se muestra al ganar


   
    // EN EL INICIO

    private void Start()
    {
        winText.text = "";       // Ocultar texto
    }


    // AL ACTIVARSE EL TRIGGER (al contactar con el objeto 'Exit')

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))  // Codicional: Si 'Player' (cápsula) entra en contacto con el objeto...
        {
            winText.text = "WIN";        // ... se muestra el texto "WIN"
        }
    }
}