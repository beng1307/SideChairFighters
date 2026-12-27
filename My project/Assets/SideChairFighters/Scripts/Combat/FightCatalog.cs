using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace SCF
{
    [CreateAssetMenu(menuName = "Side Chair Fighters/Fight Catalog")]
    public sealed class FightCatalog : ScriptableObject
    {
        public FighterProfile bruno = new FighterProfile("Bruno",120,85,9,1.28f,.95f,1.18f,.85f,1.15f);
        public FighterProfile flo = new FighterProfile("Flo",90,125,16,.90f,1.18f,.9f,1.18f,.9f);
        public FighterProfile toni = new FighterProfile("Toni",100,100,13,1,1,1,1,1);
        public FightRules rules = new FightRules();
        public PoseProfile pose = new PoseProfile();
        public GameObject[] models = new GameObject[6];
        public MoveDefinition[] moves =
        {
            new MoveDefinition("punch.quick",Technique.Punch,Limb.RightHand,12,8,18,.14f,.18f,.28f,.15f,new Vector3(.94f,1.78f,.06f)),
            new MoveDefinition("punch.heavy",Technique.Punch,Limb.LeftHand,26,18,36,.32f,.18f,.55f,.15f,new Vector3(.93f,1.80f,.05f),.31f),
            new MoveDefinition("kick.front",Technique.Kick,Limb.RightFoot,24,15,32,.30f,.20f,.52f,.16f,new Vector3(.88f,1.04f,.05f)),
            new MoveDefinition("grab.short",Technique.Grab,Limb.BothHands,18,0,0,.22f,.25f,.38f,.13f,new Vector3(.92f,1.40f,.24f)),
            new MoveDefinition("grab.release",Technique.Release,Limb.None,0,0,0,0,.04f,.38f,0,Vector3.zero),
            new MoveDefinition("guard.high",Technique.Guard,Limb.BothHands,8,0,0,.10f,1.10f,.18f,0,new Vector3(.43f,1.83f,.19f)),
            Step("step.in",1,0), Step("step.out",-1,0),
            Step("step.left",0,1), Step("step.right",0,-1),
            Step("step.in_left",1,1), Step("step.in_right",1,-1),
            Step("step.out_left",-1,1), Step("step.out_right",-1,-1),
            new MoveDefinition("move.circle",Technique.Circle,Limb.Feet,12,0,0,.06f,1.36f,.14f,0,new Vector3(0,0,2.4f)),
            new MoveDefinition("move.face",Technique.Face,Limb.Feet,0,0,0,0,.34f,.06f,0,Vector3.zero),
            new MoveDefinition("move.stop",Technique.Stop,Limb.Feet,0,0,0,0,.10f,.06f,0,Vector3.zero)
        };

        static MoveDefinition Step(string id, float forward, float left) =>
            new MoveDefinition(id,Technique.Step,Limb.Feet,4,0,0,.05f,.28f,.12f,0,
                new Vector3(forward,0,left).normalized*.56f);

        public string[] Names => new[] { bruno.name, flo.name, toni.name };
        public IEnumerable<string> MoveIds => moves.Select(m => m.id);
        public FighterProfile Profile(int id) => id switch
        {
            0 => bruno, 1 => flo, 2 => toni, _ => throw new ArgumentOutOfRangeException(nameof(id))
        };

        public void Validate()
        {
            if (!bruno.Valid() || !flo.Valid() || !toni.Valid() || Names.Distinct().Count() != 3)
                throw new InvalidOperationException("Kämpferprofil ungültig oder Name doppelt.");
            if (rules == null || !rules.Valid() || pose == null || !pose.Valid())
                throw new InvalidOperationException("Kampfregel oder Körperpose ungültig.");
            var ids = new HashSet<string>();
            foreach (var m in moves)
                if (m == null || !Regex.IsMatch(m.id ?? "", @"^[a-z][a-z0-9_]*\.[a-z][a-z0-9_]*$") ||
                    m.id.Length > 32 || !ids.Add(m.id) || !m.Valid())
                    throw new InvalidOperationException("Ungültige oder doppelte Move-ID, Körperpunkt oder Parameter bei " + m?.id);
            foreach (var id in new[] {"punch.quick","punch.heavy","kick.front","grab.short","grab.release","guard.high",
                     "step.in","step.out","step.left","step.right","step.in_left","step.in_right","step.out_left",
                     "step.out_right","move.circle","move.face","move.stop"})
                if (!ids.Contains(id)) throw new InvalidOperationException("Pflicht-Move fehlt " + id);
            if (models == null || models.Length != 6) throw new InvalidOperationException("Sechs Modellplätze erforderlich.");
            if (models.Any(m => m))
                foreach (var model in models)
                    FighterRig.ValidateModel(model);
        }
    }
}
