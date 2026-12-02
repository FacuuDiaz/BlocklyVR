using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WorkingDesk
{
    public class MainExamples : MonoBehaviour
    {
        // Start is called before the first frame update
        public static GameObject currentInstructionClone;
        public static bool canClone = true; // To prevent rapid cloning

        public static void setCurrentIntructionClone(GameObject newIntructionClone) => currentInstructionClone = newIntructionClone;
        public static void cleanCurrentInstructionClone() => currentInstructionClone = null;
    }
}
