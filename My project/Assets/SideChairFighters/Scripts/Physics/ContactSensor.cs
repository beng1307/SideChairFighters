using UnityEngine;

namespace SCF
{
    // One callback batch belongs to one fixed step. FightWorld resolves both sides together.
    public sealed class ContactSensor : MonoBehaviour
    {
        internal FighterRig rig;
        internal int bone;
        void OnCollisionEnter(Collision collision) => Collect(collision);
        void OnCollisionStay(Collision collision) => Collect(collision);
        void Collect(Collision hit)
        {
            if (hit.contactCount == 0 || !hit.collider.TryGetComponent<ContactSensor>(out var other) ||
                other.rig == rig || rig == null || !rig.ActiveWeapon(bone)) return;
            rig.Collect(bone, other, hit.GetContact(0).point);
        }
    }
}
