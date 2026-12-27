using UnityEngine;

namespace SCF
{
    // Diagnostic wireframes in screen pixels. No objects are added to the simulation.
    static class ColliderOverlay
    {
        public static void Draw(FightWorld world,Camera view)
        {
            if (Event.current.type!=EventType.Repaint) return;
            var saved=GUI.matrix;
            for (int side=0;side<2;side++)
            foreach (Transform bone in world.Bones(side))
            {
                if (!bone.TryGetComponent<ContactSensor>(out var sensor)) continue;
                bool active=sensor.rig.ActiveWeapon(sensor.bone);
                GUI.color=active ? Color.yellow : side==0 ? new Color(1,.51f,.48f) : new Color(.41f,1,1);
                var shape=bone.GetComponent<Collider>();

                Vector2 Project(Vector3 local)
                {
                    Vector3 pixel=view.WorldToScreenPoint(bone.TransformPoint(local));
                    return new Vector2(pixel.x,Screen.height-pixel.y);
                }
                void Edge(Vector3 start,Vector3 end)
                {
                    Vector2 a=Project(start), delta=Project(end)-a;
                    GUI.matrix=Matrix4x4.TRS(a,Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg),Vector3.one);
                    GUI.DrawTexture(new Rect(0,-.8f,delta.magnitude,active ? 3 : 1.4f),Texture2D.whiteTexture);
                }
                void Arc(Vector3 center,Vector3 a,Vector3 b,float angle)
                {
                    var last=center+a;
                    int count=angle>Mathf.PI ? 20 : 10;
                    for (int k=1;k<=count;k++)
                    {
                        float t=angle*k/count;
                        var p=center+Mathf.Cos(t)*a+Mathf.Sin(t)*b;
                        Edge(last,p); last=p;
                    }
                }
                if (shape is BoxCollider box)
                {
                    Vector3 Corner(int n) => box.center+Vector3.Scale(box.size,
                        new Vector3((n&1)-.5f,((n>>1)&1)-.5f,((n>>2)&1)-.5f));
                    for (int n=0;n<8;n++)
                    for (int bit=1;bit<8;bit*=2)
                        if ((n&bit)==0) Edge(Corner(n),Corner(n|bit));
                }
                else if (shape is SphereCollider ball)
                {
                    Vector3 x=Vector3.right*ball.radius,y=Vector3.up*ball.radius,z=Vector3.forward*ball.radius;
                    Arc(ball.center,x,y,2*Mathf.PI);
                    Arc(ball.center,y,z,2*Mathf.PI);
                    Arc(ball.center,z,x,2*Mathf.PI);
                }
                else if (shape is CapsuleCollider cap)
                {
                    var axis=cap.direction==0 ? Vector3.right : cap.direction==1 ? Vector3.up : Vector3.forward;
                    var tangent=cap.direction==0 ? Vector3.up : Vector3.right;
                    var x=tangent*cap.radius;
                    var z=Vector3.Cross(axis,x);
                    var offset=axis*Mathf.Max(0,cap.height*.5f-cap.radius);
                    for (int s=-1;s<=1;s+=2)
                    {
                        var center=cap.center+s*offset;
                        Arc(center,x,z,2*Mathf.PI);
                        Arc(center,x,axis*(s*cap.radius),Mathf.PI);
                        Arc(center,z,axis*(s*cap.radius),Mathf.PI);
                        Edge(center+s*x,center+s*x-2*s*offset);
                        Edge(center+s*z,center+s*z-2*s*offset);
                    }
                }
            }
            GUI.color=Color.white;
            GUI.matrix=saved;
        }
    }
}
