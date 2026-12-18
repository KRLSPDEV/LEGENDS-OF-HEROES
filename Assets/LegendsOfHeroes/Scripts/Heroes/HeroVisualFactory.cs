using UnityEngine;

namespace LegendsOfHeroes.Heroes
{
    /// <summary>Runtime stylized rounded hero fallback. Replace with authored rigged models for final art.</summary>
    public static class HeroVisualFactory
    {
        public static GameObject Create(string id)
        {
            id=(id??"auren").ToLowerInvariant();
            Color accent=id=="nyx"?new Color(.35f,.16f,.62f):id=="bram"?new Color(.12f,.43f,.34f):id=="lyra"?new Color(.18f,.48f,.78f):id=="kael"?new Color(.72f,.22f,.18f):new Color(.72f,.38f,.12f);
            Color cloth=new Color(.10f,.12f,.19f),skin=new Color(.72f,.48f,.34f),metal=new Color(.62f,.69f,.78f),dark=new Color(.055f,.07f,.12f);
            GameObject root=new GameObject(id.ToUpperInvariant()+" Hero");
            Part(root,"Tunic",new Vector3(0,1.12f,0),new Vector3(.56f,.72f,.34f),cloth);
            Part(root,"Chest Armor",new Vector3(0,1.36f,.19f),new Vector3(.48f,.43f,.16f),accent);
            Part(root,"Chest Crest",new Vector3(0,1.39f,.34f),new Vector3(.12f,.17f,.035f),metal);
            Part(root,"Waist Belt",new Vector3(0,.77f,.015f),new Vector3(.48f,.12f,.34f),metal);
            Part(root,"Belt Gem",new Vector3(0,.78f,.19f),new Vector3(.10f,.10f,.055f),accent);
            Part(root,"Shoulder L",new Vector3(-.38f,1.48f,0),new Vector3(.30f,.25f,.30f),metal);
            Part(root,"Shoulder R",new Vector3(.38f,1.48f,0),new Vector3(.30f,.25f,.30f),metal);
            Part(root,"Neck",new Vector3(0,1.78f,0),new Vector3(.15f,.18f,.15f),skin);
            Part(root,"Face",new Vector3(0,2.02f,0),new Vector3(.29f,.34f,.28f),skin);
            Part(root,"Hair Crown",new Vector3(0,2.23f,-.025f),new Vector3(.32f,.19f,.30f),id=="nyx"?dark:accent);
            Part(root,"Hair Side L",new Vector3(-.23f,2.08f,-.015f),new Vector3(.10f,.25f,.18f),dark);
            Part(root,"Hair Side R",new Vector3(.23f,2.08f,-.015f),new Vector3(.10f,.25f,.18f),dark);
            Part(root,"Eye L",new Vector3(-.105f,2.04f,.245f),new Vector3(.045f,.035f,.025f),dark);
            Part(root,"Eye R",new Vector3(.105f,2.04f,.245f),new Vector3(.045f,.035f,.025f),dark);
            Limb(root,"Arm L Pivot",new Vector3(-.43f,1.48f,0),cloth,accent,metal,.20f,.48f);
            Limb(root,"Arm R Pivot",new Vector3(.43f,1.48f,0),cloth,accent,metal,.20f,.48f);
            Limb(root,"Leg L Pivot",new Vector3(-.17f,.56f,0),cloth,cloth,metal,.23f,.48f);
            Limb(root,"Leg R Pivot",new Vector3(.17f,.56f,0),cloth,cloth,metal,.23f,.48f);
            if(id=="nyx")
            {
                Part(root,"Shadow Cloak",new Vector3(0,1.35f,-.30f),new Vector3(.52f,.78f,.12f),dark);
                Part(root,"Hood Rim",new Vector3(0,2.17f,-.12f),new Vector3(.37f,.25f,.18f),accent);
                Weapon(root,new Vector3(.60f,.78f,.12f),new Vector3(.60f,.45f,.12f),dark,metal);
            }
            else if(id=="lyra")
            {
                Part(root,"Arcane Orb",new Vector3(.67f,1.12f,.10f),new Vector3(.17f,.17f,.17f),new Color(.25f,.8f,1f));
                Cylinder(root,"Mage Staff",new Vector3(.72f,1.12f,.02f),new Vector3(.055f,.78f,.055f),metal,new Vector3(0,0,-8));
                Part(root,"Staff Crystal",new Vector3(.72f,1.57f,.02f),new Vector3(.16f,.20f,.16f),new Color(.25f,.8f,1f));
                Part(root,"Shoulder Mantle",new Vector3(0,1.65f,-.25f),new Vector3(.52f,.30f,.12f),accent);
            }
            else if(id=="kael")
            {
                Part(root,"Quiver",new Vector3(-.32f,1.45f,-.28f),new Vector3(.16f,.45f,.13f),accent);
                Cylinder(root,"Bow Grip",new Vector3(.68f,1.08f,.02f),new Vector3(.045f,.48f,.045f),metal,new Vector3(0,0,-12));
                Part(root,"Bow Upper",new Vector3(.70f,1.42f,.02f),new Vector3(.08f,.24f,.07f),accent);
                Part(root,"Bow Lower",new Vector3(.66f,.74f,.02f),new Vector3(.08f,.24f,.07f),accent);
            }
            else
            {
                Part(root,"Back Cape",new Vector3(0,1.27f,-.30f),new Vector3(.48f,.72f,.10f),id=="bram"?accent:dark);
                Weapon(root,new Vector3(.62f,.82f,.10f),new Vector3(.62f,.45f,.10f),metal,accent);
                if(id=="bram") Part(root,"Guardian Crest",new Vector3(0,1.57f,.29f),new Vector3(.22f,.22f,.07f),metal);
            }
            root.AddComponent<HeroAnimationDriver>();
            return root;
        }
        private static void Limb(GameObject root,string name,Vector3 pivot,Color upper,Color lower,Color boot,float width,float length)
        {
            GameObject joint=new GameObject(name);
            joint.transform.SetParent(root.transform,false);
            joint.transform.localPosition=pivot;
            Capsule(joint,"Upper limb",new Vector3(0,-length*.28f,0),new Vector3(width,length*.62f,width),upper);
            Part(joint,"Joint",new Vector3(0,-length*.58f,0),new Vector3(width*.92f,width*.92f,width*.92f),lower);
            Capsule(joint,"Lower limb",new Vector3(0,-length*.78f,.015f),new Vector3(width*.82f,length*.48f,width*.82f),lower);
            Part(joint,"Boot",new Vector3(0,-length-.035f,.09f),new Vector3(width*1.15f,.15f,width*1.55f),boot);
        }
        private static void Capsule(GameObject root,string name,Vector3 pos,Vector3 scale,Color color)
        {
            GameObject part=GameObject.CreatePrimitive(PrimitiveType.Capsule);
            part.name=name;part.transform.SetParent(root.transform,false);part.transform.localPosition=pos;
            part.transform.localScale=scale;
            Object.Destroy(part.GetComponent<Collider>());SetMaterial(part,color);
        }
        private static void Weapon(GameObject root,Vector3 grip,Vector3 blade,Color bladeColor,Color guardColor)
        {
            Cylinder(root,"Weapon Grip",grip,new Vector3(.07f,.32f,.07f),new Color(.18f,.10f,.07f),new Vector3(0,0,-12));
            Part(root,"Weapon Guard",grip+new Vector3(0,.18f,.01f),new Vector3(.28f,.055f,.08f),guardColor);
            Part(root,"Weapon Blade",blade,new Vector3(.12f,.52f,.045f),bladeColor);
            Part(root,"Blade Tip",blade+new Vector3(0,.28f,0),new Vector3(.07f,.12f,.035f),guardColor);
        }
        private static void Cylinder(GameObject root,string name,Vector3 pos,Vector3 scale,Color color,Vector3 euler)
        {
            GameObject part=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            part.name=name;part.transform.SetParent(root.transform,false);part.transform.localPosition=pos;
            part.transform.localScale=scale;part.transform.localEulerAngles=euler;
            Object.Destroy(part.GetComponent<Collider>());SetMaterial(part,color);
        }
        private static void Part(GameObject root,string name,Vector3 pos,Vector3 scale,Color color)
        {
            GameObject part=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            part.name=name;part.transform.SetParent(root.transform,false);part.transform.localPosition=pos;part.transform.localScale=scale;
            Object.Destroy(part.GetComponent<Collider>());SetMaterial(part,color);
        }
        private static void SetMaterial(GameObject part,Color color)
        {
            Renderer renderer=part.GetComponent<Renderer>();
            Shader shader=Shader.Find("Standard");
            if(shader==null) shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader!=null){Material mat=new Material(shader);mat.color=color;renderer.material=mat;}
        }
    }
}