using System;
using UnityEngine;


public class Movement : MonoBehaviour
{
/*    // public GameObject player;
    public Transform start_line;
    // public Transform target;
    [SerializeField] private int speed;
    //[SerializeField] private string[] Actions;
    public enum ActionsAvailables { Move, TurnRight, TurnLeft, Stop }

    public ActionsAvailables[] Actions;

    [SerializeField] private Transform currentNode;

    *//* int orientation
       Esta variable va a representar la orientacion actual del jugador, donde este solo entiende el movimiento es un espacio 2D, se representa de la siguiente manera 

                        0           
                        |
                  1 -- nodo -- 3
                        |
                        2
                        
                        N
                        |
                  O -- nodo -- E
                        |
                        S
      
       Por lo tanto dependiendo la orientacion va a ser la posicion cardinal que contenga
     *//*
    [SerializeField] private int orientation = 0;

    public static bool girando = false;
    private Transform target;
    private int indexCurrentAction = 0;
    private ActionsAvailables action;
    private enum State { MOVING, MUST_ROTATE, PERFORMING_ROTATION, STOPPED, WINNER }
    private State state;
    // ------------------------------------------------------------------------------

    public float rotationDuration = 1f; // Customize the duration of rotation
    public Vector3 targetRotation = new Vector3(0f, 90f, 0f); // Customize the target rotation

    private Quaternion startRotation;
    private Quaternion endRotation;
    private bool isRotating = false;
    private float rotationTimer = 0f;

    //-------------------------------------------------------------------------------


    void Start()
    {
        transform.position = start_line.position;
        if (Actions[0] == ActionsAvailables.Move)
        {
            Transform response = GetNextTargetNode(currentNode);
            if (response != null)
            {
                UpdateCurrentNode(response);
                target = response;
            }
            state = State.MOVING;
        }
        else
        {
            state = State.MUST_ROTATE;
        }


    }


    public Transform GetNextTargetNode(Transform node)
    {
        Node script = node.gameObject.GetComponent<Node>();
        print("current orientation: " + orientation);
        Transform nextTargetPoint = script.GetNextPoint(orientation);
        print("Next Target Detail: " + nextTargetPoint);
        return nextTargetPoint;
    }

    public void StartRotation(Transform transform, float angle = 90f)
    {
        if (!isRotating)
        {
            startRotation = transform.rotation;
            endRotation = Quaternion.Euler(new Vector3(0f, angle, 0f));

            isRotating = true;
        }
    }

    public void MovePlayer()
    {
        if (target != null)
        {
            iTween.MoveTo(this.gameObject, iTween.Hash(
                "position", target.position,
                "oncomplete", "FinishMoving",
                "oncompletetarget", this.gameObject,
                "speed", (float)speed,
                "easetype", iTween.EaseType.easeInSine));
        }
        else NextState();
    }
    public void FinishMoving() { NextState(); }

    public void RotatePlayer(bool left=false)
    {
        print("entro en el rotation");
        *//*        float rotation = 0.25f;
                if (left)
                {
                    rotation = -0.25f;
                }
                iTween.RotateBy(this.gameObject, iTween.Hash(
                    "y", rotation,
                    "oncomplete", "FinishRotate",
                    "oncompletetarget", this.gameObject,
                    "speed", 50f,
                    "easytype", iTween.EaseType.easeInOutSine
                    ));*//*
        // FinishRotate();
    }
    public void RotateLeftPlayer() { RotatePlayer(true); }

    public void RotateRightPlayer() { RotatePlayer(); }

*//*    public void FinishRotate() { 
        if (Vector3.Distance(this.gameObject.transform.position,target.position) < 0.1)
            NextState(); 
    }*//*
    public void UpdateCurrentNode(Transform node)
    {
        if (node != null)
        {
            currentNode = node;
            print("Actualizando el nuevo nodo, ahora el nodo actual va a ser :"+node.gameObject.name);
        }
    }

    public void UpdateOrientationPlayer(ActionsAvailables action)
    {
        if (action == ActionsAvailables.TurnLeft) { 
            orientation++;
            orientation %= 4;
        }
        else
        {
            orientation--;
            orientation = ((orientation % 4) + 4) % 4;
        }
        print("Actualizando la orientacion, ahora la oeintacion actual va a ser: " + orientation);
    }

    private ActionsAvailables NextAction()
    {
        indexCurrentAction++;
        try
        {
            action = Actions[indexCurrentAction];
        }
        catch
        {
            action = ActionsAvailables.Stop;
        }
        return action;
    }

    private void NextState()
    {

        if (state == State.MOVING)
        {
            action = NextAction();
            if (action == ActionsAvailables.TurnLeft || action == ActionsAvailables.TurnRight)
            {
                StartRotation(transform);
                state = State.MUST_ROTATE;
            }
            else if (action == ActionsAvailables.Move)
            {
                Transform response = GetNextTargetNode(currentNode);
                if (response != null)
                {
                    UpdateCurrentNode(response);
                    target = response;
                }
                state = State.MOVING;
            }
            else if (action == ActionsAvailables.Stop)
                state = State.STOPPED;
        }
        else if (state == State.MUST_ROTATE)
        {
            state = State.PERFORMING_ROTATION;
        }
        else if (state == State.PERFORMING_ROTATION)
        {
            UpdateOrientationPlayer(action);
            action = NextAction();
            if (action == ActionsAvailables.TurnLeft || action == ActionsAvailables.TurnRight)
                state = State.MUST_ROTATE;
            else if (action == ActionsAvailables.Move)
            {
                Transform response = GetNextTargetNode(currentNode);
                if (response != null)
                {
                    UpdateCurrentNode(response);
                    target = response;
                }
                state = State.MOVING;
            }
            else if (action == ActionsAvailables.Stop)
                state = State.STOPPED;
        }
        print("current state:" + state);
    }
    // Update is called once per frame 1.227.707,00
    void Update()
    {
        switch (state)
        {
            case State.MOVING:
                MovePlayer();
                break;
            case State.MUST_ROTATE:
                NextState();
                StartRotation(transform);

                break;
            case State.PERFORMING_ROTATION:
                StartRotation(transform);

                *//*if (action == ActionsAvailables.TurnRight) RotateRightPlayer();
                else RotateLeftPlayer();*//*
                if (isRotating)
                {
                    rotationTimer += Time.deltaTime;

                    // Calculate the current rotation angle based on the elapsed time
                    float t = Mathf.Clamp01(rotationTimer / rotationDuration);
                    Quaternion currentRotation = Quaternion.Lerp(startRotation, endRotation, t);

                    // Apply the rotation
                    transform.rotation = currentRotation;

                    // Check if the rotation is complete
                    if (rotationTimer >= rotationDuration)
                    {
                        isRotating = false;
                        rotationTimer = 0f;
                        NextState();
                    }
                }
                break;
            case State.STOPPED:
                break;
            case State.WINNER:
                break;
            default:
                break;
        }


    }*/
}
