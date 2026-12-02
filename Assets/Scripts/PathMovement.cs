using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using static Movement;
using static UnityEngine.GraphicsBuffer;

public class PathMovement : MonoBehaviour
{
    [SerializeField] private int orientation = 0;
    [SerializeField] private Transform initialNode;
    [SerializeField] private Transform currentNode;
    [SerializeField] private Transform finalNode;
    [SerializeField] private ActionsAvailables currentAction;
    public UnityEvent OnStart;
    public UnityEvent OnEnableScript;
    public UnityEvent OnComplete;
    public UnityEvent OnFailed;
    public UnityEvent OnTerminated;

    private int indexActions = 0;
    public enum State { IDLE, PLAYER_MUST_MOVE, PLAYER_MOVING, PLAYER_STOP_MOVING, PLAYER_MUST_ROTATE, PLAYER_ROTATING, PLAYER_STOP_ROTATING, STOPPED }
    public static State state = State.IDLE;

    public enum ActionsAvailables { Stop, Move, TurnRight, TurnLeft }

    public static ActionsAvailables[] Actions = new ActionsAvailables[25];
    public Transform GetNextTargetNode(Transform node)
    {
        Node script = node.gameObject.GetComponent<Node>();
        //print("current orientation: " + orientation);
        Transform nextTargetPoint = script.GetNextPoint(orientation);
        //print("Next Target Detail: " + nextTargetPoint);
        return nextTargetPoint;
    }

    public void UpdateCurrentNode(Transform node)
    {
        if (node != null)
        {
            currentNode = node;
            //print("Actualizando el nuevo nodo, ahora el nodo actual va a ser :" + node.gameObject.name);
        }
    }

    public void UpdateOrientationPlayer(ActionsAvailables action)
    {
        if (action == ActionsAvailables.TurnLeft)
        {
            orientation++;
            orientation %= 4;
        }
        else
        {
            orientation--;
            orientation = ((orientation % 4) + 4) % 4;
        }
        //print("Actualizando la orientacion, ahora la oeintacion actual va a ser: " + orientation);
    }

    public void ResetProgram()
    {
        indexActions = 0;
        state = State.IDLE;
        orientation = 0;
        currentNode = initialNode;
    }

    public void ResetPlayer()
    {
        transform.position = initialNode.transform.position;
        transform.rotation = initialNode.transform.rotation;
        if (BuildPath.currentFinalLevel == 2)
        {
            print("Entro en la rotacion del nivel 2");
            transform.rotation = new Quaternion(0, 0.707106829f, 0, 0.707106829f);
            transform.eulerAngles = new Vector3(0, 90, 0);
        }
        if (BuildPath.currentFinalLevel == 3)
        {
            transform.rotation = new Quaternion(0, 0.702645957f, 0, -0.711539626f);
            transform.eulerAngles = new Vector3(0, 270f, 0);


        }
    }

    private ActionsAvailables GetAction()
    {
        try
        {  // print("indice Actions: "+indexActions);
            currentAction = Actions[indexActions];
            indexActions++;
            return currentAction;

        }
        catch
        {
            return ActionsAvailables.Stop;
        }
    }

    private State NextAction()
    {
        ActionsAvailables action = GetAction();
        print(action);
        if (action ==  ActionsAvailables.Move)
        {
            return State.PLAYER_MUST_MOVE;
        }
        else if (action == ActionsAvailables.TurnLeft || action == ActionsAvailables.TurnRight)
        {
            return State.PLAYER_MUST_ROTATE;
        }
        else
        {
            return State.STOPPED;
        }
        
    }


    private void NextState()
    {
        switch (state)
        {
            case State.IDLE:
                state = NextAction();
                //print("current state: " + state);
                //print("idle state");
                break;
            case State.PLAYER_MUST_MOVE:
                //print("must move state");
                Transform newTarget = GetNextTargetNode(currentNode);
                if (newTarget != null)
                {
                    UpdateCurrentNode(newTarget);
                    //print("newTarget: " + newTarget.gameObject.name);
                    PlayerMovement.targetPoint = newTarget;
                    PlayerMovement.startMovement();
                }
                state = State.PLAYER_MOVING;
                break;
            case State.PLAYER_MOVING:
                //print("player moving state");
                if (PlayerMovement.state == PlayerMovement.State.IDLE) state = State.PLAYER_STOP_MOVING;
                break;
            case State.PLAYER_STOP_MOVING:
                //print("player stop moving");
                state = NextAction();
                //print("current state: " + state);
                break;
            case State.PLAYER_MUST_ROTATE:
                UpdateOrientationPlayer(currentAction);
                if (currentAction == ActionsAvailables.TurnLeft)
                    PlayerRotation.StartRotationLeft();
                else
                    PlayerRotation.StartRotationRight();
                state = State.PLAYER_ROTATING;
                break;
            case State.PLAYER_ROTATING:
                if (PlayerRotation.state == PlayerRotation.State.IDLE) state = State.PLAYER_STOP_ROTATING;
                break;
            case State.PLAYER_STOP_ROTATING:
                state = NextAction();
                break;
            default:
                break;
        }
    }

    void InitializeNodes()
    {
        if (BuildPath.InitialNode != null)
        {
            initialNode = BuildPath.InitialNode.transform;
        }
        if (BuildPath.FinalNode != null)
        {
            finalNode = BuildPath.FinalNode.transform;
        }
    }

    void Start()
    {
        OnStart.Invoke();
        //print("entro con el target en: " + currentNode.gameObject.name + " CON ORIENTACION EN: "+ orientation);

    }
    private void OnEnable()
    {
        InitializeNodes();
        OnEnableScript.Invoke();
    }
    void Update()
    {
/*        print("------------------------------");
        foreach (ActionsAvailables i in Actions){
            print("Esta es la proxima accion"+i);
        }
        print("******************************");*/
        switch (state)
        {
            case State.IDLE:
                //print("idle update");
                NextState();
                break;
            case State.PLAYER_MUST_MOVE:
                NextState();
                break;
            case State.PLAYER_MOVING:
                if (PlayerMovement.state == PlayerMovement.State.IDLE)
                {
                    //print("entro en el next state del update player moving");
                    NextState();
                }
                break;
            case State.PLAYER_STOP_MOVING:
                NextState();
                break;
            case State.PLAYER_MUST_ROTATE:
                NextState();
                break;
            case State.PLAYER_ROTATING:
                if (PlayerRotation.state == PlayerRotation.State.IDLE)
                {
                   // print("entro en el next state del update player rotating");
                    NextState();
                }
                break;
            case State.PLAYER_STOP_ROTATING:
                NextState();
                break;
            case State.STOPPED:
                if (currentNode == finalNode)
                {
                    OnComplete.Invoke();
                    if (BuildPath.currentFinalLevel >= 3)
                        OnTerminated.Invoke();
                }
                else
                {
                    print("No llego");
                    OnFailed.Invoke();
                }
                break;
            default:
                break;
        }

    }

}
