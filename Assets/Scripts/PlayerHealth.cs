using System.Collections.Generic; // Importa el espacio de nombres necesario para usar listas (List<T>)
using UnityEngine; // Importa las clases principales de Unity como MonoBehaviour, GameObject y Mathf
using UnityEngine.SceneManagement; // Importa la gestión de escenas para poder recargar el nivel al morir

public class PlayerHealth : MonoBehaviour // Define la clase PlayerHealth heredando de MonoBehaviour
{
    [Header("Corazones (UI)")] // Agrupa y pone un título en el Inspector para los elementos de UI de corazones
    [SerializeField] private List<GameObject> hearts = new List<GameObject>(); // Lista de objetos de corazón en la UI, ordenada de izquierda a derecha

    [Header("Caída al vacío")] // Agrupa y pone un título en el Inspector para la configuración de caída
    [SerializeField] private float fallThresholdY = -10f; // Límite en el eje Y; si el jugador cae por debajo, muere

    private int maxHealth; // Guarda la vida máxima (se calcula según la cantidad de corazones asignados)
    private int currentHealth; // Guarda la vida actual del jugador
    private bool isDead; // Indica si el jugador ya ha muerto para evitar ejecutar Die() más de una vez

    void Start() // Se ejecuta una vez al iniciar la escena o al activarse el objeto
    {
        maxHealth = hearts.Count; // Establece la vida máxima igual al número total de corazones en la lista
        currentHealth = maxHealth; // Inicializa la vida actual al máximo al empezar la partida
        UpdateHeartsUI(); // Sincroniza visualmente los corazones en pantalla al inicio
    }

    void Update() // Se ejecuta en cada fotograma
    {
        if (!isDead && transform.position.y < fallThresholdY) // Comprueba si el jugador está vivo y ha caído por debajo del umbral Y
        {
            Die(); // Ejecuta la lógica de muerte por caída
        }
    }

    public void TakeDamage(int damage = 1) // Resta puntos de vida (por defecto 1 corazón) al jugador
    {
        if (isDead) return; // Si ya está muerto, no procesa más daño

        currentHealth -= damage; // Resta el daño recibido a la vida actual
        currentHealth = Mathf.Max(currentHealth, 0); // Evita que currentHealth baje de 0
        UpdateHeartsUI(); // Actualiza los corazones visibles tras recibir daño

        if (currentHealth <= 0) // Comprueba si la vida ha llegado a cero
        {
            Die(); // Llama a Die() cuando el jugador se queda sin corazones
        }
    }

    private void UpdateHeartsUI() // Activa o desactiva cada corazón según la vida actual
    {
        for (int i = 0; i < hearts.Count; i++) // Recorre todos los corazones desde el índice 0 hasta el último
        {
            if (hearts[i] != null) // Verifica que el elemento de la lista no esté vacío (null)
            {
                hearts[i].SetActive(i < currentHealth); // Activa el corazón si su índice es menor que currentHealth, o lo oculta si no
            }
        }
    }

    private void Die() // Gestiona la muerte del jugador
    {
        if (isDead) return; // Si ya estaba marcado como muerto, sale para no repetir la acción
        isDead = true; // Marca al jugador como muerto

        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Recarga la escena actual para reiniciar el nivel
    }
}
