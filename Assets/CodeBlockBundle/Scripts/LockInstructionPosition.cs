using UnityEngine;

namespace Intructions
{
    /// <summary>
    /// Se agrega al bloque mientras está agarrado (SetLockPosition.SetScriptPosition)
    /// y lo encastra cuando choca con otro bloque. Hace el encastre una sola vez y
    /// se destruye.
    ///
    /// Reglas (las mismas que antes, ordenadas):
    /// - Un bloque que ya está encastrado (position != -1) no se vuelve a encastrar.
    /// - Bloque suelto contra bloque suelto: el agarrado pasa a ser el principal
    ///   y el otro queda debajo.
    /// - Bloque suelto contra un bloque encastrado: se agrega al final de la secuencia
    ///   de ese bloque (si está adentro de un Repetir, queda adentro).
    /// - Bloque que entra en la boca de un Repetir: se agrega al final de su cuerpo.
    /// - Bloque principal agarrado contra otro bloque: la cadena del otro bloque
    ///   se agrega al final de la cadena agarrada.
    /// </summary>
    public class LockInstructionPosition : MonoBehaviour
    {
        public static bool GOTrigger = false;
        public static GameObject currentInstruction = null;
        public bool finish = false; // indica si el script ya hizo el encastre

        // Vista previa: bloque que se ilumina mientras se acerca el bloque agarrado.
        private const float PreviewMargin = 0.06f; // metros alrededor del bloque
        private static readonly Collider[] Overlaps = new Collider[32];
        private GameObject previewTarget;

        // Bloques que ya se tocaban al agarrar (al sacar un bloque de una cadena sigue
        // pegado a sus vecinos). Se ignoran hasta que el bloque se aleja: si no, se
        // volvía a encastrar en el mismo lugar apenas se agarraba.
        private readonly System.Collections.Generic.HashSet<Collider> ignored = new System.Collections.Generic.HashSet<Collider>();

        private void Awake()
        {
            Physics.SyncTransforms(); // los bloques de abajo recién subieron a ocupar el lugar
            int count = OverlapAround(out _);
            for (int i = 0; i < count; i++)
                if (Overlaps[i] != null && !Overlaps[i].transform.IsChildOf(transform))
                    ignored.Add(Overlaps[i]);
        }

        // Colliders alrededor del bloque agarrado (con un margen). Deja el resultado en Overlaps.
        private int OverlapAround(out Vector3 center)
        {
            center = transform.position;
            BoxCollider box = GetComponent<BoxCollider>();
            if (box == null) return 0;
            center = transform.TransformPoint(box.center);
            Vector3 scale = transform.lossyScale;
            Vector3 half = Vector3.Scale(box.size * 0.5f, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)))
                           + Vector3.one * PreviewMargin;
            return Physics.OverlapBoxNonAlloc(center, half, Overlaps, transform.rotation, ~0, QueryTriggerInteraction.Collide);
        }

        // Boca de un Repetir: el bloque entra a la C.
        private void OnTriggerEnter(Collider other)
        {
            RepeatMouth mouth = other.GetComponent<RepeatMouth>();
            if (GOTrigger || mouth == null || mouth.Repeat == null || ignored.Contains(other)) return;

            GOTrigger = true;
            bool snapped;
            try
            {
                snapped = SnapIntoBody(mouth.Repeat);
            }
            finally
            {
                GOTrigger = false;
            }
            if (snapped) finish = true;
        }

        private void OnCollisionEnter(Collision other)
        {
            int layer = other.gameObject.layer;
            if (GOTrigger || ignored.Contains(other.collider) || (layer != BlockLayout.RootLayer && layer != BlockLayout.InstructionLayer))
                return;

            GOTrigger = true;
            try
            {
                Snap(other.gameObject);
            }
            finally
            {
                // try/finally: si algo falla, GOTrigger no queda trabado en true
                GOTrigger = false;
            }
            finish = true;
        }

        private void Snap(GameObject touched)
        {
            Instruction self = GetComponent<Instruction>();
            if (self == null || self.position != -1) return;
            if (touched.GetComponent<Instruction>() == null) return;

            GameObject otherRoot = BlockLayout.ChainRoot(touched);
            if (otherRoot == null || otherRoot == gameObject) return; // misma cadena
            Instruction touchedInstruction = touched.GetComponent<Instruction>();

            if (gameObject.layer == BlockLayout.RootLayer)
            {
                // Bloque principal agarrado: la otra cadena entera se suma al final.
                BlockLayout.MergeChain(BlockLayout.GetSequence(gameObject), otherRoot);
            }
            else if (touchedInstruction.position >= 0 || touched.layer == BlockLayout.RootLayer)
            {
                // Va a la misma secuencia que el bloque tocado: si está adentro de un
                // Repetir, el bloque nuevo también queda adentro.
                Transform target = touchedInstruction.position >= 0
                    ? BlockLayout.SequenceOf(touched)
                    : BlockLayout.GetSequence(touched);
                if (target != null && BlockLayout.CanNest(target, gameObject))
                {
                    BlockLayout.MergeChain(target, gameObject);
                    PromoteToRoot(otherRoot); // por si la cadena era un Repetir suelto con bloques adentro
                }
            }
            else
            {
                // Dos bloques sueltos: el agarrado pasa a ser el principal.
                BlockLayout.MergeChain(BlockLayout.GetSequence(gameObject), otherRoot);
                gameObject.layer = BlockLayout.RootLayer;
            }
        }

        private bool SnapIntoBody(RepeatBlock repeat)
        {
            Instruction self = GetComponent<Instruction>();
            if (self == null || self.position != -1 || repeat.Body == null) return false;
            if (BlockLayout.ChainRoot(repeat.gameObject) == gameObject) return false; // no se puede meter en sí mismo
            if (!BlockLayout.CanNest(repeat.Body, gameObject))
            {
                Debug.LogWarning($"[Repetir] No se pueden anidar más de {BlockLayout.MaxNesting} bloques Repetir.");
                return false;
            }

            BlockLayout.MergeChain(repeat.Body, gameObject);
            PromoteToRoot(BlockLayout.ChainRoot(repeat.gameObject));
            return true;
        }

        // Un Repetir suelto que recibe bloques pasa a ser el bloque principal del
        // programa (tag MainCodeblock), igual que cuando se unen dos bloques sueltos.
        // Sin esto, Ejecutar no encontraba ningún programa.
        private static void PromoteToRoot(GameObject block)
        {
            if (block == null || block.layer == BlockLayout.RootLayer) return;
            block.layer = BlockLayout.RootLayer;
            block.tag = "MainCodeblock";
            Instruction instruction = block.GetComponent<Instruction>();
            if (instruction != null)
            {
                instruction.SetPosition(-1);
                instruction.SetParent(null);
                instruction.sequence = null;
            }
        }

        private void Update()
        {
            if (finish)
            {
                ClearPreview();
                Destroy(this);
            }
            else
            {
                UpdatePreview();
            }
            if (gameObject.layer == BlockLayout.RootLayer)
            {
                GetComponent<Instruction>().SetPosition(-1);
                GetComponent<Instruction>().SetParent(null);
                gameObject.tag = "MainCodeblock";
            }
            if (gameObject.layer == BlockLayout.InstructionLayer)
                gameObject.tag = "Untagged";
        }

        private void OnDestroy() => ClearPreview();

        // ---------------------------------------------------------- vista previa

        // Busca el bloque (o la boca de un Repetir) más cercano al bloque agarrado y lo
        // ilumina: celeste si el encastre es válido, rojo si no se puede.
        private void UpdatePreview()
        {
            Instruction self = GetComponent<Instruction>();
            BoxCollider box = GetComponent<BoxCollider>();
            if (self == null || self.position != -1 || box == null || !box.enabled)
            {
                ClearPreview();
                return;
            }

            int count = OverlapAround(out Vector3 center);

            // Los que se tocaban al agarrar dejan de ignorarse cuando el bloque se alejó.
            if (ignored.Count > 0)
                ignored.RemoveWhere(c => c == null || System.Array.IndexOf(Overlaps, c, 0, count) < 0);

            GameObject best = null;
            bool bestValid = false;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Collider candidate = Overlaps[i];
                if (candidate == null || !candidate.enabled || candidate.transform.IsChildOf(transform) || ignored.Contains(candidate)) continue;
                if (!Predict(candidate, out GameObject target, out bool valid)) continue;

                float distance = Vector3.Distance(candidate.ClosestPoint(center), center);
                if (candidate.isTrigger) distance -= 0.001f; // adentro de la boca gana sobre el encabezado
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = target;
                    bestValid = valid;
                }
            }

            if (previewTarget != best) ClearPreview();
            previewTarget = best;
            if (best != null)
                BlockHighlight.Set(best, bestValid ? BlockHighlight.SnapColor : BlockHighlight.InvalidColor, BlockHighlight.Pulse(0.35f, 0.75f));
        }

        // Misma lógica que Snap y SnapIntoBody, pero sin encastrar: dice qué bloque
        // iluminar y si el encastre sería válido.
        private bool Predict(Collider candidate, out GameObject target, out bool valid)
        {
            target = null;
            valid = false;

            RepeatMouth mouth = candidate.GetComponent<RepeatMouth>();
            if (mouth != null)
            {
                if (mouth.Repeat == null) return false;
                target = mouth.Repeat.gameObject;
                if (BlockLayout.ChainRoot(target) == gameObject) return false;
                valid = mouth.Repeat.Body != null && BlockLayout.CanNest(mouth.Repeat.Body, gameObject);
                return true;
            }
            if (candidate.isTrigger) return false;

            GameObject touched = candidate.attachedRigidbody != null ? candidate.attachedRigidbody.gameObject : candidate.gameObject;
            if (touched.layer != BlockLayout.RootLayer && touched.layer != BlockLayout.InstructionLayer) return false;
            Instruction touchedInstruction = touched.GetComponent<Instruction>();
            if (touchedInstruction == null) return false;

            GameObject otherRoot = BlockLayout.ChainRoot(touched);
            if (otherRoot == null || otherRoot == gameObject) return false;

            target = touched;
            if (gameObject.layer == BlockLayout.RootLayer)
            {
                valid = true;
            }
            else if (touchedInstruction.position >= 0 || touched.layer == BlockLayout.RootLayer)
            {
                Transform sequence = touchedInstruction.position >= 0
                    ? BlockLayout.SequenceOf(touched)
                    : BlockLayout.GetSequence(touched);
                valid = sequence != null && BlockLayout.CanNest(sequence, gameObject);
            }
            else
            {
                valid = true;
            }
            return true;
        }

        private void ClearPreview()
        {
            if (previewTarget != null) BlockHighlight.Clear(previewTarget);
            previewTarget = null;
        }
    }
}
