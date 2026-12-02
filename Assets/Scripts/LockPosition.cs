
using UnityEngine;
using UnityEngine.InputSystem;
using static Intructions.MapSpacing;

namespace Intructions
{

    public class LockPosition : MonoBehaviour
    {
        public GameObject mainInstruction;
        public static bool GOTrigger = false;
        [SerializeField] private InputActionReference removeInstruction;
        public static GameObject currentInstruction = null;
        public int indexInstruction=-1;

        void Start()
        {
            removeInstruction.action.performed += RemoveInstruction;
        }
        public void decIndexInstruction() { indexInstruction = indexInstruction==0?0: indexInstruction - 1; }
        public void SetCurrentInstruction(GameObject go) { if (!currentInstruction) currentInstruction = go; }
        public void DeleteCurrentInstruction() {  currentInstruction = null; }

        public void RemoveInstruction(InputAction.CallbackContext obj)
        {
            if(currentInstruction != null)
            {
                if (currentInstruction.layer == 7) {
                    int currentData = currentInstruction.GetComponent<LockPosition>().indexInstruction;
                    RemoveGameObjectData(currentData);
                    if (currentData < mainInstruction.transform.childCount)
                    {
                        for(int i = 0; i < mainInstruction.transform.childCount; i++) {
                            Transform childTransform = mainInstruction.transform.GetChild(i);
                            if (currentInstruction.name == childTransform.name) continue;
                            childTransform.GetComponent<LockPosition>().decIndexInstruction();
                            childTransform.GetComponent<LockPosition>().PositioningInstruction();
                        }
                    }
                    Destroy(currentInstruction.gameObject);
                    currentInstruction = null;
                }
            }
        }

        public void OnCollisionEnter(Collision other)
        {
            if (!GOTrigger)
            {
                if(other.gameObject.layer == 6)
                {
                    if (indexInstruction>=0 && indexInstruction< GameObjectDataIndex)
                    {
                        GOTrigger = true;
                        PositioningInstruction();
                        GOTrigger = false;
                    }
                    else
                    {
                        GOTrigger = true;
                        MergeObjects();
                        GOTrigger = false;
                    }
                }
            }
        }
        // public float ChildrenPosition(int index) {  return index == 0 ? -1.035f : -1.025f * (index + 1); }
        public float ChildrenPosition(int index) {  return -0.02f * (index + 1); }
        public void PositioningInstruction()
        {
            GameObjectData? content = GetGameObjectData(indexInstruction);
            if (content != null)
            {
                transform.position = mainInstruction.transform.position;
                transform.rotation = mainInstruction.transform.rotation;
                //transform.localScale = new Vector3(1f,1f,1f);
                float pos = ChildrenPosition(indexInstruction);
                transform.localPosition = transform.localPosition + new Vector3(0f, 0f, pos);
            }
        }


        private void MergeObjects()
        {
            transform.position = mainInstruction.transform.position;
            transform.rotation = mainInstruction.transform.rotation;
            //float pos = mainInstruction.transform.childCount == 0 ? -1.035f: - 1.025f * (mainInstruction.transform.childCount + 1);
            float pos = -0.02f * (mainInstruction.transform.childCount + 1);
            int posInst = mainInstruction.transform.childCount;
            indexInstruction = posInst;
            transform.SetParent(mainInstruction.transform);
            transform.localPosition = transform.localPosition + new Vector3(0f, 0f, pos);
            AddGameObjectData(mainInstruction,this.gameObject, posInst);
        }
    }
}
