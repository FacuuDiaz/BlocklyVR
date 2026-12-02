using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject spawnNivel1;
    public GameObject spawnNivel2;
    public GameObject spawnNivel3;
    public GameObject spawnNivel4;


    public void DeactivateAllSpawnLevels()
    {
        spawnNivel1.SetActive(false);
        spawnNivel2.SetActive(false);
        spawnNivel3.SetActive(false);
        spawnNivel4.SetActive(false);
    }

    public void ChangeChallengeSpawn()
    {
        DeactivateAllSpawnLevels();
        switch (BuildPath.currentFinalLevel)
        {
            case 0:
                spawnNivel1.SetActive(true);
                break;
            case 1:
                spawnNivel2.SetActive(true);
                break;
            case 2:
                spawnNivel3.SetActive(true);
                break;
            case 3:
                spawnNivel4.SetActive(true);
                break;
        }
    }

    public void UpdateSpawnChallenge()
    {
        ChangeChallengeSpawn();
    }

    private void OnEnable()
    {
        ChangeChallengeSpawn();
    }
}

