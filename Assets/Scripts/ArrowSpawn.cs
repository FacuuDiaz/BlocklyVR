using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowSpawn : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject level1;
    public GameObject level2;
    public GameObject level3;
    public GameObject level4;

    // Update is called once per frame
    void Update()
    {
        ChangeArrowSpawn();
    }

    public void ChangeArrowSpawn()
    {
        switch (BuildPath.currentFinalLevel)
        {
            case 0:
                transform.position = new Vector3(level1.transform.position.x, level1.transform.position.y+15f, level1.transform.position.z);
                break;
            case 1:
                transform.position = new Vector3(level2.transform.position.x, level2.transform.position.y + 15f, level2.transform.position.z);
                break;
            case 2:
                transform.position = new Vector3(level3.transform.position.x, level3.transform.position.y + 15f, level3.transform.position.z);
                transform.eulerAngles = new Vector3(0, 0, 0);
                break;
            case 3:
                transform.position = new Vector3(level4.transform.position.x, level4.transform.position.y + 15f, level4.transform.position.z);
                transform.eulerAngles = new Vector3(0, 90, 0);
                break;
        }
    }
}
