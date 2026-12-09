using UnityEngine;

namespace Intructions
{

    public class LockInstructionPosition : MonoBehaviour
    {

        public static bool GOTrigger = false;
        public static GameObject currentInstruction = null;
        public int indexInstruction=-1;
        public bool finish = false; // determines if the script already launch his operation

        public void decIndexInstruction() { indexInstruction = indexInstruction==0?0: indexInstruction - 1; }
        public void SetCurrentInstruction(GameObject go) { if (!currentInstruction) currentInstruction = go; }
        public void DeleteCurrentInstruction() {  currentInstruction = null; }

        bool EsHijoDe(GameObject posibleHijo, Transform padre)
        {
            // Verifica si el Transform del posible hijo es igual al Transform del padre
            // o si el posible hijo está en la jerarquía de padres del GameObject padre
            if (posibleHijo != null)
            {
                GameObject posiblePadre = posibleHijo.GetComponent<Instruction>().parent;
                if (posiblePadre != null)
                {
                    if (posiblePadre.transform == padre)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        bool EsHermanoDe(GameObject posibleHermano, Transform yo)
        {
            // Verifica si ambos GameObjects tienen un padre
            if (posibleHermano != null)
            {
                if (posibleHermano.transform.parent)
                {
                    // Verifica si ambos GameObjects comparten el mismo padre
                    if (posibleHermano.transform.parent == yo.parent)
                    {
                        return true;
                    }
                }
            }
            return false;
        }


        private void OnCollisionEnter(Collision other)
        {
            if (!GOTrigger && (other.gameObject.layer == 6 || other.gameObject.layer == 7))
            {
                GOTrigger = true;
                try
                { // try/finally: si algo falla, GOTrigger no queda trabado en true
                int pos = GetComponent<Instruction>().position;
                if (this.gameObject.layer==7 && pos == -1)
                {
                    if (other.gameObject.layer == 6)
                    {
                        if (!EsHijoDe(gameObject, other.transform))
                        {
                            MergeObjects(other.gameObject);
                        }
                    }
                    else //if (other.gameObject.layer == 6)
                    {
                        if (!EsHijoDe(other.gameObject, transform) && !EsHermanoDe(other.gameObject, transform)){
                            int miPosition = GetComponent<Instruction>().position;
                            int otherPosition = other.gameObject.GetComponent<Instruction>().position;
                            if (other.transform.parent && miPosition == -1  && otherPosition !=-1)
                                if (transform.GetChild(1).childCount > 0)
                                {
                                    MergeObjects(other.transform.parent.parent.gameObject);
                                    for (int i = 0; i < transform.GetChild(1).childCount; i++)
                                    {
                                        MergeObjects(other.transform.parent.parent.gameObject, true, transform.GetChild(1).GetChild(i).gameObject);
                                    }
                                }
                                else
                                MergeObjects(other.transform.parent.parent.gameObject);
                            else
                            {
                                MergeObjects(other.gameObject,false);
                                this.gameObject.layer = 6;
                            }
                        }
                    }

                }
                else
                {
                    if (pos == -1)
                    {
                        if (other.gameObject.layer == 6)
                        {
                            MergeObjects(other.gameObject,false);
                            other.gameObject.layer = 7;
                            for (int i = 0; i < other.transform.GetChild(1).childCount; i++)
                            {
                                MergeObjects(this.gameObject, true, other.transform.GetChild(1).GetChild(i).gameObject);
                            }
                        }
                        else
                        {
                            if (other.gameObject.GetComponent<Instruction>().position == -1)
                            {
                                MergeObjects(other.gameObject, false);
                                this.gameObject.layer = 6;
                            }
                            else
                            {
                                MergeObjects(other.transform.parent.parent.gameObject,false);
                                for (int i = 0; i < other.transform.GetChild(1).childCount; i++)
                                {
                                    MergeObjects(this.gameObject, true, other.transform.GetChild(1).GetChild(i).gameObject);
                                }

                            }
                        }
                    }
                }
                }
                finally
                {
                    GOTrigger = false;
                }
                finish = true;
            }
        }

        public float ChildrenPosition(int index) {  return index == 0 ? -0.62f : -0.62f * (index + 1); }
        private GameObject GetChildrenGameobject(GameObject go)
        {
            return go.transform.GetChild(1).gameObject;
        }

        private void SetChildWithParent(GameObject child, GameObject parent)
        {
            child.transform.position = parent.transform.position;
            child.transform.rotation = parent.transform.rotation;
            GameObject parentChild = GetChildrenGameobject(parent.gameObject);
            float pos = ChildrenPosition(parentChild.transform.childCount); //-0.62f * (transform.childCount + 1
            child.GetComponent<Instruction>().SetPosition(parentChild.transform.childCount);
            child.GetComponent<Instruction>().SetParent(parent);
            child.transform.SetParent(parentChild.transform);
            child.transform.localPosition = child.transform.localPosition + new Vector3(0f, pos, 0f);
            SetLockPosition.SyncGrabScale(child.transform); // evita que el bloque agarrado se achique
        }
        private void MergeObjects(GameObject current, bool repositionate=true, GameObject other = null)
        {   
            if (!repositionate)
            {
                SetChildWithParent(child:current, parent:this.gameObject);
            }
            else if (other != null)
            {
                SetChildWithParent(child: other, parent: current);
            }
            else
            {
                SetChildWithParent(child:this.gameObject, parent:current);
            }
        }
        private void Update()
        {
            if (finish)
                Destroy(this);
            if (this.gameObject.layer == 6)
            {
                GetComponent<Instruction>().SetPosition(-1);
                GetComponent<Instruction>().SetParent(null);
                gameObject.tag = "MainCodeblock";
            }
            if (this.gameObject.layer == 7)
                gameObject.tag = "Untagged";
        }

    }
}
