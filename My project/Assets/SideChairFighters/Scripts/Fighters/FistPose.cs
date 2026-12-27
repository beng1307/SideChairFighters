using UnityEngine;

namespace SCF
{
    // Cosmetic only. Both peers see the same curl from the arm pose, even without local physics.
    public sealed class FistPose : MonoBehaviour
    {
        [SerializeField] Transform torso;
        [SerializeField] Transform[] digits;
        [SerializeField] float restDepth;

        internal void Bind(Transform chest, Transform[] fingers, float depth)
        {
            torso = chest;
            digits = fingers;
            restDepth = depth;
            ApplyPose();
        }

        void LateUpdate() => ApplyPose();

        public void ApplyPose()
        {
            if (!torso) return;
            float reach = torso.InverseTransformPoint(transform.position).x;
            float grip = Mathf.SmoothStep(0,1,Mathf.InverseLerp(restDepth-.19f,restDepth+.21f,reach));
            for (int i=0;i<digits.Length;i++)
                digits[i].localRotation = Quaternion.Euler(0,18+grip*56,(1-i)*(15-11*grip));
        }
    }
}
