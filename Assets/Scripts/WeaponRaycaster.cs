using UnityEngine;

public class WeaponRaycaster : MonoBehaviour
{
    [Header("Références")]
    public Camera mainCamera;
    public LayerMask targetLayer;

    // Cette méthode sera déclenchée par l'événement OnShoot du HandWeaponController
    public void ExecuteShoot(Vector2 screenPosition)
    {
        float distanceToDucks = Mathf.Abs(mainCamera.transform.position.z);

        //On convertit les pixels de l'écran en vraies coordonnées du monde
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, distanceToDucks));
        Vector2 worldPosition2D = new Vector2(worldPosition.x, worldPosition.y);

        //On demande à la physique 2D s'il y a un collider exactement sur ce point
        Collider2D hit = Physics2D.OverlapPoint(worldPosition2D, targetLayer);

        if (hit != null)
        {
            hit.GetComponent<DuckBehavior>()?.Hit();
        }
    }
}
