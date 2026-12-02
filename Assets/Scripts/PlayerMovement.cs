using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerMovement : MonoBehaviour
{
    // Start is called before the first frame update
    public static Transform targetPoint;
    [SerializeField] int speed = 2;
    public static bool moving=false;
    public enum State {IDLE, MOVING, STOP_MOVEMENT }
    public static State state = State.STOP_MOVEMENT;
    // Update is called once per frame

    public static void startMovement() { state = State.MOVING;}
    public static void stopMovement(){ state = State.STOP_MOVEMENT; }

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
            targetPoint=null;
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
