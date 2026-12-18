#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace LegendsOfHeroes.EditorTools
{
    /// <summary>Builds an original three-lane fantasy MOBA arena from smooth meshes and organic props.</summary>
    public static class ArenaEnvironmentBuilder
    {
        private static Material grass, lane, laneEdge, river, stone, blue, red, foliage, trunk, gold;
        public static void Build()
        {
            grass=Mat("Arena Meadow",new Color(.20f,.34f,.22f),.05f);
            lane=Mat("Ancient Lane Stone",new Color(.39f,.42f,.39f),.18f);
            laneEdge=Mat("Lane Border",new Color(.22f,.27f,.23f),.12f);
            river=Mat("Mystic River",new Color(.08f,.34f,.43f),.72f);
            stone=Mat("Carved Pale Stone",new Color(.56f,.58f,.53f),.28f);
            blue=Mat("Azure Team Crystal",new Color(.12f,.55f,1f),.5f);
            red=Mat("Crimson Team Crystal",new Color(.95f,.18f,.20f),.5f);
            foliage=Mat("Canopy",new Color(.12f,.29f,.16f),.05f);
            trunk=Mat("Tree Bark",new Color(.25f,.16f,.10f),.05f);
            gold=Mat("Warm Gold Trim",new Color(.85f,.62f,.22f),.55f);

            CreateTerrain();
            BuildLane(new[]{new Vector3(0,.08f,-49),new Vector3(-2,.08f,-25),new Vector3(0,.08f,0),new Vector3(2,.08f,25),new Vector3(0,.08f,49)},8.5f);
            BuildLane(new[]{new Vector3(-49,.08f,-38),new Vector3(-30,.08f,-30),new Vector3(-18,.08f,-18),new Vector3(-10,.08f,0),new Vector3(0,.08f,10),new Vector3(18,.08f,18),new Vector3(30,.08f,30),new Vector3(49,.08f,38)},7f);
            BuildLane(new[]{new Vector3(-49,.08f,38),new Vector3(-30,.08f,30),new Vector3(-18,.08f,18),new Vector3(-10,.08f,0),new Vector3(0,.08f,-10),new Vector3(18,.08f,-18),new Vector3(30,.08f,-30),new Vector3(49,.08f,-38)},7f);
            BuildRiver();
            BuildBases();
            BuildTowers();
            BuildJungle();
            BuildBoundaries();
            RenderSettings.fog=true; RenderSettings.fogColor=new Color(.56f,.66f,.62f); RenderSettings.fogDensity=.0025f;
        }

        private static void CreateTerrain()
        {
            const int n=64; const float size=110f;
            var vertices=new Vector3[(n+1)*(n+1)]; var uv=new Vector2[vertices.Length]; var triangles=new int[n*n*6];
            for(int z=0;z<=n;z++) for(int x=0;x<=n;x++)
            {
                float px=(x/(float)n-.5f)*size, pz=(z/(float)n-.5f)*size;
                float h=(Mathf.PerlinNoise((px+150)*.055f,(pz+150)*.055f)-.5f)*1.2f;
                vertices[z*(n+1)+x]=new Vector3(px,h-.18f,pz); uv[z*(n+1)+x]=new Vector2(x/(float)n*8,z/(float)n*8);
            }
            int t=0; for(int z=0;z<n;z++)for(int x=0;x<n;x++){int a=z*(n+1)+x,b=a+n+1;triangles[t++]=a;triangles[t++]=b;triangles[t++]=a+1;triangles[t++]=a+1;triangles[t++]=b;triangles[t++]=b+1;}
            Mesh mesh=new Mesh();mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=triangles;mesh.RecalculateNormals();
            GameObject terrain=new GameObject("Sculpted Meadow Terrain");terrain.AddComponent<MeshFilter>().sharedMesh=mesh;terrain.AddComponent<MeshRenderer>().sharedMaterial=grass;terrain.AddComponent<MeshCollider>().sharedMesh=mesh;
        }

        private static void BuildLane(Vector3[] points,float width)
        {
            BuildRibbon(points,width+1.8f,laneEdge,"Raised Lane Border",.06f);
            BuildRibbon(points,width,lane,"Stone Lane",.09f);
            for(int i=0;i<points.Length-1;i++)
            {
                Vector3 mid=(points[i]+points[i+1])*.5f;
                if(i%2==0) CreateRing(mid+Vector3.up*.11f,width*.43f,.12f,laneEdge,"Lane Inlay");
            }
        }

        private static void BuildRiver()
        {
            BuildRibbon(new[]{new Vector3(-53,-.12f,2),new Vector3(-28,-.12f,-1),new Vector3(0,-.12f,1),new Vector3(28,-.12f,-1),new Vector3(53,-.12f,2)},8f,river,"Crossing Mystic River",-.02f);
            for(int x=-2;x<=2;x++) if(x!=0) CreateBridge(new Vector3(x*17,.10f,0));
            for(int x=-42;x<=42;x+=12) CreateRock(new Vector3(x,-.05f,Random.Range(-5f,5f)),Random.Range(.6f,1.2f));
        }

        private static void BuildRibbon(Vector3[] points,float width,Material material,string label,float y)
        {
            var verts=new List<Vector3>();var tris=new List<int>();var uv=new List<Vector2>();
            for(int i=0;i<points.Length;i++)
            {
                Vector3 tangent=(i==points.Length-1?points[i]-points[i-1]:points[i+1]-points[i]).normalized;
                Vector3 side=Vector3.Cross(Vector3.up,tangent).normalized*width*.5f;
                Vector3 center=points[i]+Vector3.up*y;
                verts.Add(center-side);verts.Add(center+side);uv.Add(new Vector2(0,i));uv.Add(new Vector2(1,i));
                if(i<points.Length-1){int a=i*2;tris.Add(a);tris.Add(a+2);tris.Add(a+1);tris.Add(a+1);tris.Add(a+2);tris.Add(a+3);}
            }
            Mesh mesh=new Mesh();mesh.SetVertices(verts);mesh.SetTriangles(tris,0);mesh.SetUVs(0,uv);mesh.RecalculateNormals();
            GameObject go=new GameObject(label);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=material;
            if(material==lane)go.AddComponent<MeshCollider>().sharedMesh=mesh;
        }

        private static void BuildBases()
        {
            BuildBase(new Vector3(0,0,-43),blue,"Azure Citadel");
            BuildBase(new Vector3(0,0,43),red,"Crimson Citadel");
        }
        private static void BuildBase(Vector3 p,Material team,string name)
        {
            CreateCylinder(name+" Round Foundation",p+Vector3.up*.18f,new Vector3(9,.35f,9),stone);
            CreateRing(p+Vector3.up*.38f,8f,.28f,gold,name+" Gold Ring");
            CreateCylinder(name+" Inner Platform",p+Vector3.up*.48f,new Vector3(6,.28f,6),lane);
            CreateCylinder(name+" Crystal Pedestal",p+Vector3.up*1.05f,new Vector3(2.2f,.9f,2.2f),stone);
            CreateCrystal(p+Vector3.up*2.3f,team);
            for(int i=0;i<4;i++){float a=i*Mathf.PI*.5f;Vector3 q=p+new Vector3(Mathf.Cos(a)*6.5f,.5f,Mathf.Sin(a)*6.5f);CreatePillar(q,team);}
        }
        private static void BuildTowers()
        {
            float[] zs={-27f,-8f,12f,30f};
            foreach(float z in zs)
            {
                Tower(new Vector3(-5,0,z),blue);Tower(new Vector3(5,0,-z),red);
            }
            Tower(new Vector3(-39,0,-32),blue);Tower(new Vector3(39,0,32),red);
            Tower(new Vector3(39,0,-32),blue);Tower(new Vector3(-39,0,32),red);
        }
        private static void Tower(Vector3 p,Material team)
        {
            CreateCylinder("Guardian Tower Base",p+Vector3.up*.28f,new Vector3(2.5f,.55f,2.5f),stone);
            CreateCylinder("Guardian Tower Shaft",p+Vector3.up*1.35f,new Vector3(1.25f,2.2f,1.25f),lane);
            CreateRing(p+Vector3.up*2.2f,.9f,.17f,gold,"Tower Gold Band");
            CreateCrystal(p+Vector3.up*2.85f,team);
            CreatePillar(p+new Vector3(1.1f,.55f,0),team);
            CreatePillar(p+new Vector3(-1.1f,.55f,0),team);
        }
        private static void CreatePillar(Vector3 p,Material team)
        {
            CreateCylinder("Ornate Pillar",p+Vector3.up*.55f,new Vector3(.42f,1.1f,.42f),stone);
            CreateSphere("Pillar Light",p+Vector3.up*1.2f,new Vector3(.35f,.35f,.35f),team);
        }
        private static void CreateCrystal(Vector3 p,Material material)
        {
            GameObject crystal=GameObject.CreatePrimitive(PrimitiveType.Sphere);crystal.name="Floating Team Crystal";
            crystal.transform.position=p;crystal.transform.localScale=new Vector3(.85f,1.65f,.85f);
            crystal.GetComponent<Renderer>().sharedMaterial=material;Object.DestroyImmediate(crystal.GetComponent<Collider>());
        }
        private static void BuildJungle()
        {
            for(int i=0;i<95;i++)
            {
                float x=Random.Range(-48f,48f),z=Random.Range(-48f,48f);
                if(Mathf.Abs(x)<9f || Mathf.Abs(z)<9f || Mathf.Abs(x)<12f&&Mathf.Abs(z)<15f)continue;
                Vector3 p=new Vector3(x,0,z);CreateTree(p,Random.Range(.75f,1.4f));
            }
            for(int i=0;i<45;i++)
            {
                float x=Random.Range(-46f,46f),z=Random.Range(-46f,46f);
                if(Mathf.Abs(x)<11f&&Mathf.Abs(z)<11f)continue;
                CreateRock(new Vector3(x,0,z),Random.Range(.35f,.85f));
            }
            for(int side=-1;side<=1;side+=2) for(int z=-30;z<=30;z+=15)
                CreateShrine(new Vector3(side*23f,0,z));
        }
        private static void CreateTree(Vector3 p,float s)
        {
            CreateCylinder("Ancient Tree Trunk",p+Vector3.up*s,new Vector3(.28f*s,2f*s,.28f*s),trunk);
            CreateSphere("Rounded Tree Canopy",p+Vector3.up*2.25f*s,new Vector3(2.2f*s,1.8f*s,2.2f*s),foliage);
            CreateSphere("Canopy Crown",p+Vector3.up*3f*s,new Vector3(1.5f*s,1.25f*s,1.5f*s),foliage);
        }
        private static void CreateRock(Vector3 p,float s)
        {
            GameObject rock=GameObject.CreatePrimitive(PrimitiveType.Sphere);rock.name="Natural Mossy Rock";
            rock.transform.position=p+Vector3.up*s*.35f;rock.transform.localScale=new Vector3(s*1.4f,s*.8f,s);
            rock.GetComponent<Renderer>().sharedMaterial=stone;
        }
        private static void CreateShrine(Vector3 p)
        {
            CreateCylinder("Jungle Shrine Base",p+Vector3.up*.15f,new Vector3(2.2f,.3f,2.2f),laneEdge);
            CreatePillar(p+new Vector3(0,.3f,0),gold);
            CreateSphere("Shrine Rune",p+Vector3.up*1.7f,new Vector3(.45f,.45f,.45f),blue);
        }
        private static void CreateBridge(Vector3 p)
        {
            CreateCylinder("River Bridge Deck",p+Vector3.up*.42f,new Vector3(9,.25f,4f),stone);
            CreateRing(p+Vector3.up*.58f,3.7f,.12f,gold,"Bridge Trim");
        }
        private static void BuildBoundaries()
        {
            for(int i=-5;i<=5;i++)
            {
                CreateRock(new Vector3(-53,0,i*10),1.6f);
                CreateRock(new Vector3(53,0,i*10),1.6f);
                CreateRock(new Vector3(i*10,0,-53),1.6f);
                CreateRock(new Vector3(i*10,0,53),1.6f);
            }
        }
        private static void CreateRing(Vector3 p,float radius,float thickness,Material material,string name)
        {
            GameObject ring=new GameObject(name);int count=48;var verts=new Vector3[count*2];var tris=new int[count*6];
            for(int i=0;i<count;i++){float a=i*Mathf.PI*2/count;Vector3 d=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));verts[i*2]=d*(radius-thickness);verts[i*2+1]=d*(radius+thickness);int n=(i+1)%count;int t=i*6;tris[t]=i*2;tris[t+1]=n*2;tris[t+2]=i*2+1;tris[t+3]=i*2+1;tris[t+4]=n*2;tris[t+5]=n*2+1;}
            Mesh m=new Mesh();m.vertices=verts;m.triangles=tris;m.RecalculateNormals();ring.transform.position=p;ring.AddComponent<MeshFilter>().sharedMesh=m;ring.AddComponent<MeshRenderer>().sharedMaterial=material;
        }
        private static void CreateCylinder(string name,Vector3 p,Vector3 scale,Material material)
        {
            GameObject go=GameObject.CreatePrimitive(PrimitiveType.Cylinder);go.name=name;go.transform.position=p;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=material;
        }
        private static void CreateSphere(string name,Vector3 p,Vector3 scale,Material material)
        {
            GameObject go=GameObject.CreatePrimitive(PrimitiveType.Sphere);go.name=name;go.transform.position=p;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=material;Object.DestroyImmediate(go.GetComponent<Collider>());
        }
        private static Material Mat(string name,Color color,float metallic)
        {
            Shader shader=Shader.Find("Standard");if(shader==null)shader=Shader.Find("Universal Render Pipeline/Lit");
            Material m=new Material(shader);m.name=name;m.color=color;
            if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",metallic);
            if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.35f);
            return m;
        }
    }
}
#endif