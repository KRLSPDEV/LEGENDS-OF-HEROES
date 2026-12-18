using UnityEngine;

namespace LegendsOfHeroes.Heroes
{
    /// <summary>Creates a smooth, non-cuboid stylized hero stand-in from rounded meshes.
    /// Replace with authored rigged art when available; no cube/block characters are used.</summary>
    public static class HeroVisualFactory
    {
        public static GameObject Create(string id)
        {
            id=(id??"auren").ToLowerInvariant();
            Color accent=id=="nyx"?new Color(.35f,.16f,.62f):id=="bram"?new Color(.12f,.43f,.34f):id=="lyra"?new Color(.18f,.48f,.78f):id=="kael"?new Color(.72f,.22f,.18f):new Color(.72f,.38f,.12f);
            Color cloth=new Color(.10f,.12f,.19f), skin=new Color(.72f,.48f,.34f), metal=new Color(.62f,.69f,.78f);
            GameObject root=new GameObject(id.ToUpperInvariant()+" Hero");
            Part(root,"Torso",new Vector3(0,1.12f,0),new Vector3(.56f,.72f,.34f),cloth);
            Part(root,"Chestplate",new Vector3(0,1.35f,.19f),new Vector3(.48f,.43f,.16f),accent);
            Part(root,"Shoulder L",new Vector3(-.38f,1.48f,0),new Vector3(.30f,.25f,.30f),metal);
            Part(root,"Shoulder R",new Vector3(.38f,1.48f,0),new Vector3(.30f,.25f,.30f),metal);
            Part(root,"Head",new Vector3(0,2.02f,0),new Vector3(.29f,.34f,.28f),skin);
            Part(root,"Hair Helm",new Vector3(0,2.22f,-.015f),new Vector3(.31f,.20f,.30f),id=="nyx"?cloth:accent);
            Part(root,"Arm L",new Vector3(-.48f,1.02f,0),new Vector3(.17f,.49f,.18f),cloth);
            Part(root,"Arm R",new Vector3(.48f,1.02f,0),new Vector3(.17f,.49f,.18f),cloth);
            Part(root,"Glove L",new Vector3(-.49f,.60f,.02f),new Vector3(.19f,.17f,.19f),metal);
            Part(root,"Glove R",new Vector3(.49f,.60f,.02f),new Vector3(.19f,.17f,.19f),metal);
            Part(root,"Leg L",new Vector3(-.17f,.34f,0),new Vector3(.22f,.48f,.24f),cloth);
            Part(root,"Leg R",new Vector3(.17f,.34f,0),new Vector3(.22f,.48f,.24f),cloth);
            Part(root,"Boot L",new Vector3(-.17f,.09f,.08f),new Vector3(.24f,.15f,.34f),metal);
            Part(root,"Boot R",new Vector3(.17f,.09f,.08f),new Vector3(.24f,.15f,.34f),metal);
            if(id=="nyx") Part(root,"Shadow Mantle",new Vector3(0,1.35f,-.28f),new Vector3(.52f,.78f,.10f),cloth);
            if(id=="lyra"){Part(root,"Arc Orb",new Vector3(.68f,1.1f,.08f),new Vector3(.15f,.15f,.15f),new Color(.25f,.8f,1f));}
            if(id=="bram") Part(root,"Guardian Crest",new Vector3(0,1.55f,.27f),new Vector3(.19f,.19f,.08f),metal);
            if(id=="kael") Part(root,"Quiver",new Vector3(-.32f,1.45f,-.28f),new Vector3(.16f,.45f,.13f),accent);
            root.transform.localScale=Vector3.one;
            return root;
        }
        private static void Part(GameObject root,string name,Vector3 pos,Vector3 scale,Color color)
        {
            GameObject part=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            part.name=name; part.transform.SetParent(root.transform,false); part.transform.localPosition=pos; part.transform.localScale=scale;
            Object.Destroy(part.GetComponent<Collider>());
            var renderer=part.GetComponent<Renderer>();
            var mat=new Material(Shader.Find("Standard")); mat.color=color; mat.SetFloat("_Glossiness",.38f); renderer.material=mat;
        }
    }
}