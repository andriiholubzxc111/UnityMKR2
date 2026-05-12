using UnityEngine;
using UnityEngine.AI; // Бібліотека для роботи з ШІ та навігацією

[RequireComponent(typeof(NavMeshAgent))]
public class MouseNavigator : MonoBehaviour
{
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                
                if (hit.collider.CompareTag("Food") || hit.collider.CompareTag("Exit"))
                {
                    // Встановлюємо точку призначення для агента
                    agent.SetDestination(hit.collider.transform.position);
                    Debug.Log($"Ціль обрано: {hit.collider.name}. Миша в дорозі!");
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Exit"))
        {
            // Зупиняємо мишу
            agent.isStopped = true;

          
            Debug.Log(">>> ПОВІДОМЛЕННЯ: Лабіринт успішно пройдено! Миша знайшла вихід. <<<");

            // Зупиняємо час у грі, як при стандартному Game Over / Level Complete екрані
            Time.timeScale = 0f;
        }
        else if (other.CompareTag("Food"))
        {
            Debug.Log("Миша з'їла шматочок їжі!");
            Destroy(other.gameObject); // Знищуємо з'їдену їжу
        }
    }
}