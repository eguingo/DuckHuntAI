using System.Collections.Generic;
using UnityEngine;
using Mediapipe.Tasks.Vision.HandLandmarker; // Le nouveau namespace du git homuler

public class HandInputProvider : MonoBehaviour
{
    [Header("Connexion au Gameplay")]
    public HandWeaponController weaponController;

    public void ProcessHandTrackingResult(HandLandmarkerResult result)
    {
        // Sécurité : On a retiré le "result == null" qui causait l'erreur
        // On vérifie directement si la liste des mains existe et contient quelque chose
        if (result.handLandmarks == null || result.handLandmarks.Count == 0)
        {
            return; // Pas de main détectée, on coupe ici pour cette frame
        }
        
        // Si l'arme est bien assignée, on transmet les points
        if (weaponController != null)
        {
            var hand = result.handLandmarks[0].landmarks;

            // Extraction des coordonnées (ajuste les majuscules X/Y/Z si ton éditeur rouspète)
            weaponController.indexTip = new Vector3(hand[8].x, hand[8].y, hand[8].z);
            weaponController.indexBase = new Vector3(hand[5].x, hand[5].y, hand[5].z);
            weaponController.thumbTip = new Vector3(hand[4].x, hand[4].y, hand[4].z);
        }
    }
}