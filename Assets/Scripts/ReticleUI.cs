using UnityEngine;

public class ReticleUI : MonoBehaviour
{
    [Header("Références")]
    public Camera mainCamera;

    // Cette fonction sera appelée par l'événement OnReticleMove de ton HandWeaponController
    public void UpdateReticlePosition(Vector2 screenPosition)
    {
        // 1. Même calcul de distance que dans WeaponRaycaster (Z = distance de la caméra)
        float distanceToPlane = Mathf.Abs(mainCamera.transform.position.z);

        // 2. Conversion pixels écran -> coordonnées monde (identique au tir)
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, distanceToPlane));

        // 3. Mise à jour de la position visuelle
        // On force Z à 0 pour être sûr d'être sur le plan de jeu 2D
        transform.position = new Vector3(worldPosition.x, worldPosition.y, 0f);
    }
}