using UnityEngine;

namespace SCF
{
    public sealed class Arena : MonoBehaviour
    {
        public Camera view;
        public float sideMargin=1.42f, follow=7.5f, height=1.9f;
        public void Frame(FightWorld world, bool menu, bool lobby, bool result)
        {
            if (world==null) return;
            Vector3 a=world.Center(0), b=world.Center(1);
            float aspect=Mathf.Max(.55f,view.aspect);
            float radius=Mathf.Max(result ? 2.65f : lobby ? 2.38f : height,(Mathf.Abs(a.x-b.x)*.5f+sideMargin)/aspect);
            float distance=radius/Mathf.Tan(view.fieldOfView*Mathf.Deg2Rad*.5f);
            float midpoint=(a.x+b.x)*.5f;
            Vector3 aim=new Vector3(midpoint - (menu ? radius*Mathf.Min(aspect,1.8f)*.39f : 0),result ? 2.15f : lobby ? 1.15f : 1.18f,0);
            var tilt=Quaternion.Euler(9f,0,0);
            var dest=aim-tilt*Vector3.forward*distance;
            view.transform.SetPositionAndRotation(Vector3.Lerp(view.transform.position,dest,
                1-Mathf.Exp(-follow*Time.unscaledDeltaTime)),tilt);
        }
    }
}
