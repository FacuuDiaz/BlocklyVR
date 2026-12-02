using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialMovement : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform targetPoint;
    [SerializeField] int speed = 2;
    public bool moving = false;
    public enum State { IDLE, MOVING, STOP_MOVEMENT }
    public State state = State.STOP_MOVEMENT;
    // Update is called once per frame
    public void startMovement() { state = State.MOVING; }
    public void stopMovement() { state = State.STOP_MOVEMENT; }

    private void MovePlayer()
    {
        if (targetPoint != null && transform.position != targetPoint.position)
        {
            moving = true;
            float step = speed * Time.deltaTime;
            Vector3 newPosition = Vector3.MoveTowards(transform.position, targetPoint.position, step);
            transform.position = newPosition;
        }
        else
        {
            targetPoint = null;
            moving = false;
            state = State.STOP_MOVEMENT;
        }

    }

    void Update()
    {
        switch (state)
        {
            case State.IDLE:
                break;
            case State.MOVING:
                MovePlayer();
                break;
            case State.STOP_MOVEMENT:
                state = State.IDLE;
                break;
            default:
                break;
        }
    }
}
