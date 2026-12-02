using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class EnableDelimiters : MonoBehaviour
{
    public UnityEvent OnEnables;

    private void OnEnable()
    {
        OnEnables.Invoke();
    }
}
