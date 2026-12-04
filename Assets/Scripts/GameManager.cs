using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Configuration du Round")]
    public GameObject duckPrefab;
    public GameObject dog;
    private int ducksPerRound = 10;

    [Header("État du Jeu")]
    public int currentRound = 1;
    private int ducksSpawned = 0;
    private int ducksHit = 0;
    private GameObject currentDuckRef; // Référence directe pour éviter les erreurs

    [Header("Munitions")]
    private int maxAmmoPerDuck = 3;
    private int currentAmmo;
    public bool isDogFinished = false;

    [Header("UI")]
    public GameObject[] DucksUI; // Tableau des icônes de canards dans l'UI
    public GameObject[] AmmoUI; // Tableau des icônes de munitions dans l'UI
    public GameObject[] ScoreUI;
    private int score = 0;

    void Start()
    {
        StartCoroutine(StartRound());
    }

    IEnumerator StartRound()
    {
        Debug.Log("Manche " + currentRound + " commence !");
        ducksSpawned = 0;
        ducksHit = 0;

        // Animation du chien au début
        isDogFinished = false;
        dog.GetComponent<Animator>().SetTrigger("NewRound");
        yield return new WaitUntil(() => isDogFinished == true);

        while (ducksSpawned < ducksPerRound)
        {
            // Réinitialisation des munitions pour ce canard
            currentAmmo = maxAmmoPerDuck;
            ResetShotUI();

            currentDuckRef = SpawnDuck();
            ducksSpawned++;

            // On attend soit que le canard soit touché (currentDuckRef devient null), soit que les munitions tombent à zéro
            yield return new WaitUntil(() => currentDuckRef == null || currentAmmo <= 0);

            if (currentAmmo <= 0 && currentDuckRef != null)
            {
                Debug.Log("Plus de munitions ! Le canard s'échappe.");
                currentDuckRef.GetComponent<DuckBehavior>().FlyAway();
            }

            yield return new WaitForSeconds(1.0f);
        }

        // Fin de la manche
        yield return new WaitForSeconds(3f);
        currentRound++;
        StartCoroutine(StartRound());
    }

    public void OnShoot()
    {
        if (currentAmmo > 0)
        {
            currentAmmo--;
            if (currentAmmo >= 0 && currentAmmo < AmmoUI.Length)
            {
                AmmoUI[currentAmmo].SetActive(false);
            }
        }
    }

    void ResetShotUI()
    {
        for (int i = 0; i < AmmoUI.Length; i++)
        {
            if (AmmoUI[i] != null)
                AmmoUI[i].SetActive(true);
        }
    }

    GameObject SpawnDuck()
    {
        Vector3 randomViewportPos = new Vector3(Random.Range(0.2f, 0.8f), -0.1f, 10f);
        Vector3 spawnPos = Camera.main.ViewportToWorldPoint(randomViewportPos);
        spawnPos.z = 0;
        return Instantiate(duckPrefab, spawnPos, Quaternion.identity);
    }

    public void UIDuckHit()
    {
        int targetIndex = ducksSpawned - 1;

        if (targetIndex >= 0 && targetIndex < DucksUI.Length && DucksUI[targetIndex] != null)
        {
            Image img = DucksUI[targetIndex].GetComponent<Image>();
            if (img != null)
            {
                img.color = Color.red;
            }
        }

        score += 500;

        if (ScoreUI != null && ScoreUI.Length > 0 && ScoreUI[0] != null)
        {
            ScoreUI[0].GetComponent<TMPro.TextMeshProUGUI>().text = score.ToString();
        }

        

        // Si le canard est touché, on nettoie la référence pour débloquer la boucle du round
        if (currentDuckRef != null)
        {
           currentDuckRef = null;
        }
    }
}