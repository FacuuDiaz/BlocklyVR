using UnityEngine;

/// <summary>
/// Marca el trigger invisible que cubre la boca de un Repetir. Cuando un bloque
/// agarrado entra en él, LockInstructionPosition lo encastra dentro del Repetir.
/// Lo crea y lo dimensiona RepeatBlock.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class RepeatMouth : MonoBehaviour
{
    public RepeatBlock Repeat { get; set; }
}
