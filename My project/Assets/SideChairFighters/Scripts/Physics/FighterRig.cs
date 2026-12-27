using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SCF
{
    public sealed class FighterRig
    {
        static readonly int[] Parent = { -1,0,1,1,3,4,1,6,7,0,9,10,0,12,13 };
        static readonly float[] Mass = { 11,12,5,3,2,2,3,2,2,5,3,2,5,3,2 };
        static readonly float[] Limit = { 0,32,39,128,150,85,128,150,85,112,96,112,112,96,112 };
        readonly Stance target = new Stance();
        readonly Quaternion[] rest = new Quaternion[15];
        readonly ConfigurableJoint[] joints = new ConfigurableJoint[15];
        readonly float[] approachSpeed = new float[15];
        readonly Vector3[] previous = new Vector3[15];
        readonly Collider[] colliders = new Collider[15];
        readonly PoseProfile pose;
        readonly BodyShape shape;
        readonly PhysicsMaterial sole;
        readonly GameObject root;
        readonly FighterState state;
        internal readonly Transform[] bones = new Transform[15];
        internal readonly Rigidbody[] bodies = new Rigidbody[15];
        internal Contact? contact;

        internal struct Contact
        {
            public int hand;
            public ContactSensor other;
            public Vector3 point;
        }

        public static GameObject CreateModel(int profile, int side) => FighterModel.Build(profile,side);
        public static void ValidateModel(GameObject model)
        {
            if (!model || model.GetComponentsInChildren<Collider>(true).Length != 0 ||
                model.GetComponentsInChildren<Rigidbody>(true).Length != 0)
                throw new InvalidOperationException("Es wird ein sichtbares Modell ohne eigene Physik benötigt.");
            for (int n=0;n<15;n++)
                if (!model.transform.Find(((Bone)n).ToString()))
                    throw new InvalidOperationException($"{model.name} fehlt Körperpunkt {(Bone)n}");
        }

        internal FighterRig(FightCatalog data, int profile, int side, FighterState fighter, bool host)
        {
            state = fighter;
            pose = data.pose;
            shape = new BodyShape(profile);
            var model = data.models[2*profile + side];
            root = model ? Object.Instantiate(model) : CreateModel(profile,side);
            target.Solve(pose,shape,state.Target,state.Heading,0,false,0,null,0,0,0,Vector3.zero);
            if (host) sole = new PhysicsMaterial("Ring grip") {
                staticFriction=pose.soleGrip, dynamicFriction=.75f*pose.soleGrip, bounciness=0 };
            for (int n=0;n<15;n++)
            {
                bones[n] = root.transform.Find(((Bone)n).ToString());
                bones[n].SetPositionAndRotation(target.point[n],target.rotation[n]);
                previous[n] = target.point[n];
                if (host) CreateBody(n);
            }
            if (!host) return;
            for (int n=1;n<15;n++)
                for (int k=0;k<n;k++)
                    Physics.IgnoreCollision(colliders[k],colliders[n]);
        }

        void CreateBody(int n)
        {
            var go = bones[n].gameObject;
            go.layer = 8;
            var sensor = go.AddComponent<ContactSensor>();
            sensor.rig = this;
            sensor.bone = n;
            if (n == 11 || n == 14)
            {
                var shoe = go.AddComponent<BoxCollider>();
                shoe.center = new Vector3(.075f,0,0);
                shoe.size = new Vector3(.43f,.20f,shape.slim ? .217f : .284f);
                shoe.sharedMaterial = sole;
                colliders[n] = shoe;
            }
            else if (n==2 || n==5 || n==8)
            {
                var sphere = go.AddComponent<SphereCollider>();
                sphere.radius = n==2 ? (shape.slim ? .318f : .40f) : (shape.slim ? .188f : .207f);
                colliders[n] = sphere;
            }
            else
            {
                var capsule = go.AddComponent<CapsuleCollider>();
                capsule.radius = n==0 ? (shape.slim ? .25f : .35f) : n==1 ? (shape.slim ? .295f : .44f) :
                    n<9 ? shape.armRadius : shape.legRadius;
                capsule.height = n==0 ? .70f : n==1 ? .90f : n<9 ? .45f : shape.leg;
                colliders[n] = capsule;
            }
            var body = bodies[n] = go.AddComponent<Rigidbody>();
            body.mass = Mass[n];
            if (shape.slim) body.mass *= .88f;
            if (n==0) body.centerOfMass = Vector3.down*.045f;
            body.angularDamping = 2.7f;
            body.maxAngularVelocity = 26;
            body.maxLinearVelocity = 12;
            body.maxDepenetrationVelocity = 3;
            body.collisionDetectionMode = n==5 || n==8 || n==11 || n==14 ?
                CollisionDetectionMode.ContinuousDynamic : CollisionDetectionMode.Continuous;
            if (n == 0) return;
            int parent = Parent[n];
            var joint = joints[n] = go.AddComponent<ConfigurableJoint>();
            joint.connectedBody = bodies[parent];
            joint.autoConfigureConnectedAnchor = false;
            joint.anchor = bones[n].InverseTransformPoint(target.anchor[n]);
            joint.connectedAnchor = bones[parent].InverseTransformPoint(target.anchor[n]);
            joint.xMotion = joint.yMotion = joint.zMotion = ConfigurableJointMotion.Locked;
            joint.angularXMotion = joint.angularYMotion = joint.angularZMotion = ConfigurableJointMotion.Limited;
            joint.lowAngularXLimit = new SoftJointLimit { limit = -Mathf.Min(65,Limit[n]) };
            joint.highAngularXLimit = new SoftJointLimit { limit = Mathf.Min(65,Limit[n]) };
            joint.angularYLimit = new SoftJointLimit { limit = Mathf.Min(65,Limit[n]) };
            joint.angularZLimit = new SoftJointLimit { limit = Limit[n] };
            joint.rotationDriveMode = RotationDriveMode.Slerp;
            rest[n] = Quaternion.Inverse(target.rotation[parent]) * target.rotation[n];
        }

        // Gloves may pass the opposite forearm, so reaching a guarded torso still requires a real impact.
        internal void SeparateArms(FighterRig other)
        {
            for(int i=3;i<9;i++)
                for(int j=3;j<9;j++)
                    if (i%3 != 0 && j%3 != 0)
                        Physics.IgnoreCollision(colliders[i],other.colliders[j]);
        }

        internal bool ActiveWeapon(int n)
        {
            if (!state.Active || !state.move.Offense || state.scored || contact.HasValue) return false;
            return state.move.limb switch
            {
                Limb.BothHands => n==5 || n==8,
                Limb.RightHand => n==5, Limb.LeftHand => n==8,
                Limb.RightFoot => n==11, Limb.LeftFoot => n==14,
                _ => false
            };
        }

        internal void Collect(int n, ContactSensor other, Vector3 hit)
        {
            int zone = other.bone;
            bool upper = zone == 1 || zone == 3 || zone == 6;
            if (state.move.technique == Technique.Grab ? !upper : !(upper || zone == 0 || zone == 2)) return;
            // RelativeVelocity can be high when the victim walks into a stationary glove.
            // Continuous collision detection may have bounced the fist back by the callback.
            // Account for its actual pre-step velocity as well as forward travel in this step.
            if (state.move.technique != Technique.Grab && approachSpeed[n] < .25f &&
                Vector3.Dot(state.Heading,bodies[n].position-previous[n]) < .003f) return;
            contact = new Contact { hand=n, other=other, point=hit };
        }

        internal void Preview(float time)
        {
            target.Solve(pose,shape,state.Target,state.Heading,time,false,.25f,null,0,0,0,Vector3.zero);
            for (int n=0;n<15;n++) bones[n].SetPositionAndRotation(target.point[n],target.rotation[n]);
        }

        internal void Drive(float time)
        {
            var m = state.move;
            float p = state.Prepare, e = state.Extension;
            target.Solve(pose,shape,state.Target,state.Heading,time,state.Tired,state.Hurt,m,p,e,state.Step,state.DesiredVelocity);
            float strength = state.Strength;
            var motor = new JointDrive
            {
                positionSpring = pose.spring * strength, positionDamper = pose.damping * strength,
                maximumForce = pose.maxTorque * strength
            };
            for(int n=0;n<15;n++)
            {
                Rigidbody body = bodies[n];
                previous[n] = body.position;
                approachSpeed[n] = Vector3.Dot(state.Heading,body.linearVelocity);
                if (n!=0)
                {
                    var joint = joints[n];
                    joint.slerpDrive = motor;
                    joint.targetRotation = Quaternion.Inverse(target.rotation[n]) * target.rotation[Parent[n]] * rest[n];
                }
                if (strength<=0) continue;
                bool striking = m!=null && m.Offense && n>=3 && e>0;
                float k = n<3 ? pose.coreSpring : striking ? pose.strikeSpring : pose.limbSpring;
                Vector3 acceleration = k*(target.point[n]-body.position) - 1.36f*Mathf.Sqrt(k)*body.linearVelocity;
                if (n!=11 && n!=14 || striking) acceleration -= Physics.gravity;
                body.AddForce(Vector3.ClampMagnitude(acceleration,pose.maxAcceleration)*strength,ForceMode.Acceleration);
                if (n == 0)
                {
                    var error = target.rotation[0] * Quaternion.Inverse(body.rotation);
                    error.ToAngleAxis(out float angle,out Vector3 axis);
                    if (angle>180) angle -=360;
                    var torque = axis*(angle*4) - 19*body.angularVelocity;
                    body.AddTorque(Vector3.ClampMagnitude(torque,pose.maxTorque)*strength,ForceMode.Acceleration);
                }
            }
        }

        internal void Dispose()
        {
            if (root) { root.SetActive(false); Object.Destroy(root); }
            if (sole) Object.Destroy(sole);
        }
    }
}
