using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class PlayerRotation : MonoBehaviour
{
    public float rotationSpeed = 90.0f; // Speed of rotation in degrees per second
    public UnityEvent rotationCompleteEvent; // Event to be invoked when rotation completes

    private bool isRotating = false;
    private Quaternion targetRotation;
    public enum State { IDLE, ROTATE_LEFT, ROTATE_RIGHT, STOP_ROTATION }
    public static State state = State.IDLE;

    public static void StartRotationLeft() { state = State.ROTATE_LEFT; }
    public static void StartRotationRight() { state = State.ROTATE_RIGHT; }
    public static void StopRotation() { state = State.STOP_ROTATION; }
    private IEnumerator RotateCoroutine()
    {
        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.01f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            yield return null;
        }

        isRotating = false;
        state = State.STOP_ROTATION;
    }

    public void RotateLeft()
    {
        if (!isRotating)
        {
            isRotating = true;
            targetRotation = transform.rotation * Quaternion.Euler(0.0f, -90.0f, 0.0f);
            StartCoroutine(RotateCoroutine());
        }
    }

    public void RotateRight()
    {
        if (!isRotating)
        {
            isRotating = true;
            targetRotation = transform.rotation * Quaternion.Euler(0.0f, 90.0f, 0.0f);
            StartCoroutine(RotateCoroutine());
        }
    }

    private void Update()
    {
        
        switch (state)
        {
            case State.ROTATE_RIGHT:
                RotateRight();
                break;
            case State.ROTATE_LEFT:
                RotateLeft();
                break;
            case State.STOP_ROTATION:
                state = State.IDLE;
                break;
            default:
                break;
        }
    }

}
