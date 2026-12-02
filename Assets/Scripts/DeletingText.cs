using UnityEngine;
using UnityEngine.UI;

public class DeletingText : MonoBehaviour
{
    public GameObject main;
    public GameObject button;
    public void Update()
    {
        if (main.transform.childCount > 0) { 
            button.gameObject.SetActive(true);
            button.GetComponent<Button>().interactable= true;
        }
    }
}
