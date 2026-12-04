using UnityEngine;
using UnityEngine.Events;

public class HandWeaponController : MonoBehaviour
{
    [Header("Tracking Data (à nourrir via MediaPipe)")]
    public Vector3 indexTip;   // Landmark 8
    public Vector3 indexBase;  // Landmark 5
    public Vector3 thumbTip;   // Landmark 4

    [Header("Paramètres de Visée")]
    [Tooltip("Vitesse de lissage pour réduire les tremblements (jitter)")]
    public float smoothSpeed = 15f;
    private Vector2 smoothedReticlePos = Vector2.zero;

    [Header("Paramètres de la Gâchette")]
    public float upperThreshold = 0.15f; // Pouce levé
    public float lowerThreshold = 0.05f; // Pouce baissé (tir)
    private bool isGunCocked = false;

    [Header("Événements de Sortie")]
    // Permet de connecter l'UI et le tir directement depuis l'Inspecteur
    public UnityEvent<Vector2> OnReticleMove;
    public UnityEvent<Vector2> OnShoot;

    void Update()
    {
        Vector2 targetReticlePos = new Vector2(
            indexTip.x * Screen.width,
            (1f - indexTip.y) * Screen.height // Inversion de l'axe Y pour Unity
        );

        // Lissage du mouvement (Interpolation linéaire / Filtre passe-bas)
        smoothedReticlePos = Vector2.Lerp(smoothedReticlePos, targetReticlePos, Time.deltaTime * smoothSpeed);
        // On envoie la position lissée à l'UI
        OnReticleMove?.Invoke(smoothedReticlePos);

        float triggerDistance = Vector3.Distance(thumbTip, indexBase);

        if (triggerDistance > upperThreshold)
        {
            if (!isGunCocked)
            {
                isGunCocked = true;
            }
        }
        else if (triggerDistance < lowerThreshold && isGunCocked)
        {
            Fire();
            isGunCocked = false; // Désarme jusqu'à ce que le pouce remonte
        }
    }

    private void Fire()
    {
        OnShoot?.Invoke(smoothedReticlePos);
    }
}