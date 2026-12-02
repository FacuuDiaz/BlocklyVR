using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PannelManager : MonoBehaviour
{
    
    public GameObject nivel1;
    public GameObject pathNivel1;
    public GameObject nivel2;
    public GameObject pathNivel2;
    public GameObject nivel3;
    public GameObject pathNivel3;
    public GameObject nivel4;
    public GameObject pathNivel4;
    public GameObject congrats;


    public void DeactivateAllLevels()
    {
        nivel1.SetActive(false); 
        nivel2.SetActive(false);  
        nivel3.SetActive(false);
        nivel4.SetActive(false);
        congrats.SetActive(false);
    }
    public void DeactivateAllPaths()    { 
        pathNivel1.SetActive(false);
        pathNivel2.SetActive(false);
        pathNivel3.SetActive(false);
        pathNivel4.SetActive(false);
    }

    public void ChangeChallengeTextBoard()
    {
        switch (BuildPath.currentFinalLevel) {
            case 0:
                DeactivateAllLevels();
                DeactivateAllPaths();
                nivel1.SetActive(true);
                pathNivel1.SetActive(true);
                break;
            case 1:
                DeactivateAllLevels();
                DeactivateAllPaths();
                nivel2.SetActive(true);
                pathNivel2.SetActive(true);
                break;
            case 2:
                DeactivateAllLevels();
                DeactivateAllPaths();
                nivel3.SetActive(true);
                pathNivel3.SetActive(true);
                break;
            case 3:
                DeactivateAllLevels();
                DeactivateAllPaths();
                nivel4.SetActive(true);
                pathNivel4.SetActive(true);
                break;
            case 4:
                DeactivateAllLevels();
                DeactivateAllPaths();
                congrats.SetActive(true);
                break;
        }
    }

    public void UpdatePanelChanllenge()
    {
        ChangeChallengeTextBoard();
    }

    private void OnEnable()
    {
        ChangeChallengeTextBoard();
    }
}
