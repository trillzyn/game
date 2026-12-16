using System.Collections.Generic;
using UnityEngine;
public class MeadowGame : MonoBehaviour {
    public Material baseMaterial;
    readonly List<GameObject> flowers = new List<GameObject>();
    Transform sheep, pinky, cameraRig;
    CharacterController body;
    float yaw, pitch=22, fall;
    int count;
    bool paused, won, near;
    const int Total=8;
    const string SaveKey="MeadowRescue.v1";
    Material Paint(Color c) { var m=new Material(baseMaterial); m.color=c; return m; }
    GameObject Shape(PrimitiveType type, Vector3 position, Vector3 size, Color color, Transform parent=null, bool solid=false) {
        var g=GameObject.CreatePrimitive(type);
        if(parent) g.transform.SetParent(parent,false);
        g.transform.localPosition=position; g.transform.localScale=size; g.GetComponent<Renderer>().sharedMaterial=Paint(color);
        if(!solid) Destroy(g.GetComponent<Collider>()); return g;
    }
    void Start() {
        Application.targetFrameRate=60; QualitySettings.vSyncCount=1;
        RenderSettings.ambientLight=new Color(.66f,.72f,.77f);
        RenderSettings.fog=true; RenderSettings.fogColor=new Color(.69f,.84f,.89f); RenderSettings.fogDensity=.012f;
        Shape(PrimitiveType.Cube,new Vector3(0,-.5f,0),new Vector3(80,1,80),new Color(.38f,.62f,.34f),null,true);
        var sun=new GameObject("Sun").AddComponent<Light>(); sun.type=LightType.Directional; sun.intensity=1.1f; sun.transform.rotation=Quaternion.Euler(43,-32,0); sun.shadows=LightShadows.Soft;
        var rand=new System.Random(19);
        for(int i=0;i<34;i++) {
            float x=rand.Next(-36,37), z=rand.Next(-36,37);
            if(Mathf.Abs(x)<8 || Mathf.Abs(z)<3)continue;
            Shape(PrimitiveType.Cylinder,new Vector3(x,1.25f,z),new Vector3(.65f,1.25f,.65f),new Color(.39f,.23f,.12f),null,true);
            Shape(PrimitiveType.Sphere,new Vector3(x,3.3f,z),new Vector3(3,3,3),new Color(.24f,.47f,.26f));
        }
        for(int i=0;i<10;i++) {
            float x=-30+i*6.6f;
            Shape(PrimitiveType.Cube,new Vector3(x,.025f,0),new Vector3(5,.05f,2.3f),new Color(.75f,.64f,.44f));
        }
        sheep=new GameObject("Sheepy").transform;
        body=sheep.gameObject.AddComponent<CharacterController>(); body.height=1.45f; body.radius=.36f; body.center=new Vector3(0,.75f,0);
        var wool=new Color(.97f,.94f,.87f); var face=new Color(.27f,.24f,.26f);
        Shape(PrimitiveType.Sphere,new Vector3(0,.78f,0),new Vector3(.98f,.95f,1.15f),wool,sheep);
        Shape(PrimitiveType.Sphere,new Vector3(0,.92f,.51f),new Vector3(.6f,.67f,.64f),face,sheep);
        for(int side=-1;side<=1;side+=2) {
            Shape(PrimitiveType.Sphere,new Vector3(side*.35f,1.13f,.53f),new Vector3(.36f,.18f,.26f),wool,sheep);
            Shape(PrimitiveType.Sphere,new Vector3(side*.17f,1.04f,.78f),new Vector3(.09f,.1f,.07f),Color.white,sheep);
            for(int end=-1;end<=1;end+=2)Shape(PrimitiveType.Cylinder,new Vector3(side*.28f,.26f,end*.31f),new Vector3(.17f,.26f,.17f),face,sheep);
        }
        pinky=new GameObject("Pinky").transform; pinky.position=new Vector3(23,0,21);
        var pink=new Color(1,.45f,.62f);
        Shape(PrimitiveType.Sphere,new Vector3(0,.55f,0),new Vector3(.85f,.67f,1.05f),pink,pinky);
        Shape(PrimitiveType.Sphere,new Vector3(0,.82f,.48f),new Vector3(.58f,.6f,.6f),pink,pinky);
        Shape(PrimitiveType.Sphere,new Vector3(0,.78f,.79f),new Vector3(.16f,.14f,.11f),face,pinky);
        for(int side=-1;side<=1;side+=2) {
            Shape(PrimitiveType.Sphere,new Vector3(side*.26f,.83f,.42f),new Vector3(.21f,.46f,.24f),new Color(.86f,.25f,.46f),pinky);
            Shape(PrimitiveType.Sphere,new Vector3(side*.15f,.9f,.71f),Vector3.one*.08f,face,pinky);
        }
        var points=new Vector2[]{new Vector2(4,4),new Vector2(-6,5),new Vector2(-12,-4),new Vector2(-3,-13),new Vector2(8,-8),new Vector2(14,4),new Vector2(16,13),new Vector2(5,20)};
        for(int i=0;i<Total;i++) {
            var f=new GameObject("Flower "+(i+1)); f.transform.position=new Vector3(points[i].x,0,points[i].y);
            Shape(PrimitiveType.Cylinder,new Vector3(0,.3f,0),new Vector3(.08f,.3f,.08f),Color.green,f.transform);
            for(int petal=0;petal<6;petal++){float a=petal*Mathf.PI/3;Shape(PrimitiveType.Sphere,new Vector3(Mathf.Cos(a)*.23f,.65f,Mathf.Sin(a)*.23f),new Vector3(.29f,.18f,.29f),new Color(1,.65f,.82f),f.transform);}
            Shape(PrimitiveType.Sphere,new Vector3(0,.65f,0),Vector3.one*.24f,new Color(1,.78f,.15f),f.transform);
            flowers.Add(f);
        }
        cameraRig=new GameObject("Adventure camera").transform; var cam=cameraRig.gameObject.AddComponent<Camera>(); cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=RenderSettings.fogColor; cam.fieldOfView=62; cam.farClipPlane=130;
        int mask=PlayerPrefs.GetInt(SaveKey,0); for(int i=0;i<Total;i++)if((mask&(1<<i))!=0){flowers[i].SetActive(false);count++;}
        won=PlayerPrefs.GetInt(SaveKey+".won",0)==1;
        cameraRig.position=new Vector3(0,5,-8);
    }
    bool Press(KeyCode key,KeyCode button) => Input.GetKeyDown(key)||Input.GetKeyDown(button);
    void Save() {int mask=0;for(int i=0;i<Total;i++)if(!flowers[i].activeSelf)mask|=1<<i;PlayerPrefs.SetInt(SaveKey,mask);PlayerPrefs.SetInt(SaveKey+".won",won?1:0);PlayerPrefs.Save();}
    void ResetStory() {foreach(var f in flowers) f.SetActive(true); count=0; won=false; paused=false; body.enabled=false; sheep.position=Vector3.zero; body.enabled=true; fall=0; Save();}
    void Update() {
        if(Press(KeyCode.Escape,KeyCode.JoystickButton7)) paused=!paused;
        if(won){if(Press(KeyCode.Space,KeyCode.JoystickButton0))ResetStory();return;}
        if(paused){if(Press(KeyCode.Space,KeyCode.JoystickButton0))paused=false;return;}
        yaw+=Input.GetAxisRaw("LookX")*125*Time.deltaTime; pitch=Mathf.Clamp(pitch+Input.GetAxisRaw("LookY")*80*Time.deltaTime,8,48);
        if(Input.GetMouseButton(1)){yaw+=Input.GetAxis("Mouse X")*3;pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*3,8,48);}
        var rot=Quaternion.Euler(0,yaw,0);
        Vector3 dir=Vector3.ClampMagnitude(new Vector3(Input.GetAxis("Horizontal"),0,Input.GetAxis("Vertical")),1);
        Vector3 move=rot*dir; if(move.sqrMagnitude>.01f)sheep.rotation=Quaternion.Slerp(sheep.rotation,Quaternion.LookRotation(move),Time.deltaTime*12);
        if(body.isGrounded){fall=-2;if(Press(KeyCode.Space,KeyCode.JoystickButton0))fall=5.8f;}
        fall-=17*Time.deltaTime; float speed=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.JoystickButton5)?6:3.8f;
        body.Move((move*speed+Vector3.up*fall)*Time.deltaTime);
        if(Mathf.Abs(sheep.position.x)>37||Mathf.Abs(sheep.position.z)>37||sheep.position.y< -2){body.enabled=false;sheep.position=new Vector3(Mathf.Clamp(sheep.position.x,-36,36),0,Mathf.Clamp(sheep.position.z,-36,36));body.enabled=true;fall=0;}
        foreach(var f in flowers) if(f.activeSelf && Vector3.Distance(sheep.position,f.transform.position)<1.35f){f.SetActive(false);count++;Save();}
        near=Vector3.Distance(sheep.position,pinky.position)<2.5f;
        if(near&&count==Total&&Press(KeyCode.E,KeyCode.JoystickButton2)){won=true;Save();}
    }
    void LateUpdate(){
        if(!sheep||!cameraRig)return; var look=sheep.position+Vector3.up*1.1f;
        var desired=look+Quaternion.Euler(pitch,yaw,0)*new Vector3(0,0,-7.3f);
        desired.y=Mathf.Max(desired.y,1.1f);cameraRig.position=Vector3.Lerp(cameraRig.position,desired,1-Mathf.Exp(-8*Time.deltaTime));cameraRig.LookAt(look);
    }
    void OnGUI(){
        GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1280f,Screen.height/720f,1));
        var label=new GUIStyle(GUI.skin.label){fontSize=23,normal={textColor=Color.white}};
        GUI.Box(new Rect(45,35,405,104),"");GUI.Label(new Rect(64,43,370,32),"SHEEPY'S WORLD  /  MEADOW RESCUE",label);
        GUI.Label(new Rect(64,80,370,36),count==Total?"Find Pinky in the northeast!":"Flowers collected: "+count+" / "+Total,label);
        GUI.Box(new Rect(45,655,1190,38),"");GUI.Label(new Rect(62,657,1155,32),"LS Move   RS Camera   A Jump   RB Run   X Rescue   Menu Pause",label);
        if(near&&!won)GUI.Label(new Rect(475,555,740,40),count==Total?"X  Rescue Pinky!":"Pinky needs all eight flowers.",label);
        if(won||paused){
            GUI.Box(new Rect(350,240,580,230),"");var title=new GUIStyle(label){fontSize=37,alignment=TextAnchor.MiddleCenter};
            GUI.Label(new Rect(350,260,580,70),won?"Pinky is safe!":"Paused",title);
            GUI.Label(new Rect(390,345,510,45),won?"A / Space — Start a new adventure":"A / Space — Continue",label);
        }
    }
}