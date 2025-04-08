using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    // Durée d'une journée en secondes, éditable dans l'Inspector
    [SerializeField]
    private float dayDuration = 86400f; // Par défaut, 24 heures

    // Update est appelé une fois par frame
    void Update()
    {
        // Calculer l'angle de rotation par seconde
        float rotationAngle = 360f / dayDuration * Time.deltaTime;

        // Appliquer la rotation autour de l'axe X
        transform.Rotate(Vector3.right, rotationAngle);
    }
}
