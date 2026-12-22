using UnityEngine;

namespace Wolf.Player
{
    // The shaft runs across local X. +Y is the palm side and +Z points to the fingertips.
    internal sealed class FingerRig
    {
        readonly Transform palm;
        readonly Transform[] joints;
        readonly float scale;
        float lastCurl = -1;
        float lastSize;

        public FingerRig(Transform wrist, float side, float actorScale)
        {
            scale = actorScale;
            palm = Object.Instantiate(Resources.Load<GameObject>("ArticulatedHand"), wrist, false).transform;
            palm.name = side > 0 ? "RightPalm" : "LeftPalm";
            palm.localScale = new Vector3(side, 1, 1) * (scale / Mathf.Abs(wrist.lossyScale.y));
            joints = palm.GetComponent<SkinnedMeshRenderer>().bones;
        }

        public Quaternion Rotation
        {
            get => palm.rotation;
            set
            {
                palm.rotation = value;
                // The cuff turns with the forearm even when the palm bends back.
                var arm = palm.parent.position - palm.parent.parent.position;
                joints[16].localRotation = Quaternion.FromToRotation(Vector3.forward,palm.InverseTransformVector(arm));
            }
        }
        public Vector3 Offset { get; private set; }

        /// <summary>An empty hand: loose, each finger a little more closed than the one before it.</summary>
        public void Relax(Quaternion orientation, float curl)
        {
            loose = true;
            Pose(orientation, curl);
            loose = false;
        }

        bool loose, lastLoose;

        public void Pose(Quaternion orientation, float curl, float radius = .017f)
        {
            Rotation = orientation;
            float size = Mathf.Clamp(radius / scale, .009f, .031f);
            Offset = orientation * new Vector3(0, .017f + size, .063f) * scale;
            if (Mathf.Abs(lastCurl - curl) < .002f && lastSize == size && lastLoose == loose) return;
            lastLoose = loose;
            lastSize = size;
            lastCurl = curl;
            float thick = (size - .017f) * 1000;
            for (int f = 0; f < 4; f++)
            {
                int i = 1 + 3*f;
                if (loose)
                {
                    float close = Mathf.Clamp01(curl*(.72f + .22f*f)), spread = (1.5f-f)*2.4f*(1-close);
                    joints[i].localRotation = Quaternion.Euler(-Mathf.Lerp(4,62,close), spread, 0);
                    joints[i+1].localRotation = Quaternion.Euler(-Mathf.Lerp(12,72,close), 0, 0);
                    joints[i+2].localRotation = Quaternion.Euler(-Mathf.Lerp(7,46,close), 0, 0);
                    continue;
                }
                float bend = Mathf.Lerp(7 + f*4, (f == 3 ? 54 : 66 + f*3) - thick*1.45f, curl);
                joints[i].localRotation = Quaternion.Euler(-bend, (1.5f-f)*3*(1-curl), 0);
                joints[i+1].localRotation = Quaternion.Euler(-Mathf.Lerp(12, (f == 3 ? 49 : 57) - thick, curl), 0, 0);
                joints[i+2].localRotation = Quaternion.Euler(-Mathf.Lerp(6, (f == 3 ? 32 : 44) - thick, curl), 0, 0);
            }
            if (loose) curl *= .55f; // the thumb rests beside the index finger
            // Oppose the thumb across the shaft, keeping its pad behind the curled tips.
            var baseRotation = Quaternion.LookRotation(Vector3.Lerp(new Vector3(.72f,.47f,1),
                new Vector3(.56f,.62f, .55f),curl),Vector3.up);
            var middle = Quaternion.LookRotation(Vector3.Lerp(new Vector3(.41f,.53f,1),
                new Vector3(-.57f,1,.1f),curl),Vector3.forward);
            var tip = Quaternion.LookRotation(Vector3.Lerp(new Vector3(.18f,.64f,1),
                new Vector3(-1,.12f + thick*.02f,-.12f),curl),Vector3.forward);
            joints[13].localRotation = baseRotation;
            joints[14].localRotation = Quaternion.Inverse(baseRotation)*middle;
            joints[15].localRotation = Quaternion.Inverse(middle)*tip;
        }
    }
}
