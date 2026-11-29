using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class UIStampController : MonoBehaviour {
    public Image liquid, stamp;
    public Shader effectShader;
    public GameObject stampCompleteEffectObject;
    public Button stampButton;
    public bool useUnscaledTime = true, debugLogs = false;
    [Tooltip("Enable only when using Pointer Down via Event Trigger. Suppresses automatic click listener.")]
    public bool manualTriggerOnly = false;
    public Texture2D circleMask, heartMask, starMask;
    [Tooltip("Full stamp including handle. Keep 0,0,1,1 unless original sprite has extra padding.")]
    public Rect circleContact = new Rect(0,0,1,1), heartContact = new Rect(0,0,1,1), starContact = new Rect(0,0,1,1);
    [Range(.05f,1f)] public float duration=.42f;
    [Range(0,.2f)] public float pressSpread=.065f;
    [Tooltip("Normalized time to maximum spread.")] [Range(.01f,.95f)] public float pressAttack=.20f;
    [Tooltip("Normalized time at which spread returns to normal.")] [Range(.02f,1f)] public float pressRecovery=.75f;
    [Range(.5f,2f)] public float maskScale=1.1f;
    [Range(0,1)] public float imprintDepth=.32f;
    [Range(0,1)] public float waveStrength=.42f;
    [Range(0,.1f)] public float distortion=.012f;
    [Header("Idle Liquid Distortion")]
    public bool idleDistortion = true;
    public Texture2D idleNoise;
    [Range(0f,.05f)] public float idleStrength=.009f;
    [Range(.25f,6f)] public float idleTiling=1.5f;
    public Vector2 idleSpeed=new Vector2(.10f,.065f);
    Vector2 idleOffset;
    Sprite boundsSprite;
    Material mat, previous;
    bool wasActive, playing, idleWasOn;
    float elapsed;
    void Awake() {
        if (!idleNoise) idleNoise=Resources.Load<Texture2D>("StampMasksV8/IdleNoise");
        if (!circleMask) circleMask=Resources.Load<Texture2D>("StampMasksV8/Circle");
        if (!heartMask) heartMask=Resources.Load<Texture2D>("StampMasksV8/Heart");
        if (!starMask) starMask=Resources.Load<Texture2D>("StampMasksV8/Star");
        if (!effectShader) effectShader=Shader.Find("UI/StampLiquidFullV8");
        if (!liquid || !stamp || !effectShader) { Debug.LogWarning("[Stamp V8] Assign images and shader",this); return; }
        previous=liquid.material; mat=new Material(effectShader); liquid.material=mat;
        mat.SetFloat("_Active",0);
        UpdateSpriteBounds();
        UpdateIdle(0f);
    }
    void OnEnable() { wasActive=false; playing=false; if(mat) mat.SetFloat("_Active",0); if(!manualTriggerOnly && !stampCompleteEffectObject && stampButton) stampButton.onClick.AddListener(StampContact); }
    void OnDisable() { if(stampButton) stampButton.onClick.RemoveListener(StampContact); playing=false; if(mat) mat.SetFloat("_Active",0); }
    void OnDestroy() { if(liquid && mat && liquid.material==mat) liquid.material=previous; if(mat) Destroy(mat); }
    void LateUpdate() {
        if(!mat) return;
        UpdateSpriteBounds();
        if(!manualTriggerOnly && stampCompleteEffectObject) { bool a=stampCompleteEffectObject.activeInHierarchy; if(a&&!wasActive) StampContact(); wasActive=a; }
        float dt=useUnscaledTime?Time.unscaledDeltaTime:Time.deltaTime;
        UpdateIdle(dt);
        if(!playing) { if(idleDistortion && idleNoise || idleWasOn) Sync(); idleWasOn=idleDistortion && idleNoise; return; }
        idleWasOn=idleDistortion && idleNoise;
        elapsed+=dt;
        ApplyFrame(elapsed/Mathf.Max(.01f,duration));
        if(elapsed>duration) { playing=false; SetFloat("_Active",0); Sync(); }
    }
    void UpdateSpriteBounds() {
        if(!mat || !liquid) return;
        Sprite s=liquid.overrideSprite; if(!s) s=liquid.sprite;
        if(s==boundsSprite) return;
        boundsSprite=s;
        if(!s) { mat.SetVector("_SpriteUVBounds",new Vector4(0,0,1,1)); return; }
        Vector2[] uv=s.uv;
        if(uv.Length==0) { mat.SetVector("_SpriteUVBounds",new Vector4(0,0,1,1)); return; }
        Vector2 lo=uv[0], hi=uv[0];
        foreach(Vector2 v in uv) { lo=Vector2.Min(lo,v); hi=Vector2.Max(hi,v); }
        mat.SetVector("_SpriteUVBounds",new Vector4(lo.x,lo.y,hi.x,hi.y));
    }
    void UpdateIdle(float dt) {
        if(!mat || !liquid) return;
        bool on=idleDistortion && idleNoise;
        mat.SetFloat("_IdleStrength",on?idleStrength:0f);
        if(!on) return;
        idleOffset.x=Mathf.Repeat(idleOffset.x+idleSpeed.x*dt,1f);
        idleOffset.y=Mathf.Repeat(idleOffset.y+idleSpeed.y*dt,1f);
        mat.SetTexture("_IdleNoise",idleNoise);
        mat.SetFloat("_IdleTiling",idleTiling);
        mat.SetVector("_IdleOffset",new Vector4(idleOffset.x,idleOffset.y,0,0));
        // The idle effect needs valid drawing coordinates before the first stamp.
        // Preserve the original contact rectangle for the duration of the stamp.
        if(!playing) {
            Rect r=DrawRect(liquid);
            if(r.width>0 && r.height>0) mat.SetVector("_Rect",new Vector4(r.xMin,r.yMin,r.width,r.height));
        }
    }
    void SetFloat(string key,float value) { mat.SetFloat(key,value); }
    // Also copy scalar/vector values to stencil material if Unity is using one. No new material or texture created here.
    void Sync() {
        Material render=liquid.materialForRendering;
        if(!render || render==mat) return;
        foreach(string k in FloatKeys) render.SetFloat(k,mat.GetFloat(k));
        render.SetVector("_Center",mat.GetVector("_Center")); render.SetVector("_Inv",mat.GetVector("_Inv"));
        render.SetVector("_Rect",mat.GetVector("_Rect")); render.SetTexture("_Shape",mat.GetTexture("_Shape"));
        render.SetVector("_SpriteUVBounds",mat.GetVector("_SpriteUVBounds"));
        render.SetTexture("_IdleNoise",mat.GetTexture("_IdleNoise")); render.SetVector("_IdleOffset",mat.GetVector("_IdleOffset"));
    }
    static readonly string[] FloatKeys={"_Active","_T","_Spread","_Depth","_Wave","_Distort","_MaskScale","_PressAttack","_PressRecovery","_IdleStrength","_IdleTiling"};
    void ApplyFrame(float t) { SetFloat("_T",Mathf.Clamp01(t)); Sync(); }
    public void Play() { StampContact(); }
    public void StampContact() {
        if(!mat || !isActiveAndEnabled || !liquid || !stamp) return;
        UpdateSpriteBounds();
        float contactStart = Time.realtimeSinceStartup;
        if(debugLogs) Debug.Log("[Stamp FX] Contact frame="+Time.frameCount+" realtime="+contactStart,this);
        Sprite s=stamp.overrideSprite; if(!s) s=stamp.sprite; if(!s) return;
        string n=s.name.ToLowerInvariant(); Texture2D mask; Rect contact;
        if(n.Contains("heart")) { mask=heartMask; contact=heartContact; }
        else if(n.Contains("star")) { mask=starMask; contact=starContact; }
        else if(n.Contains("circle")) { mask=circleMask; contact=circleContact; }
        else { Debug.LogWarning("[Stamp V8] Unknown stamp: "+s.name,this); return; }
        if(!mask) return;
        Rect lr=DrawRect(liquid), sr=DrawRect(stamp);
        if(lr.width<=0 || lr.height<=0 || sr.width<=0 || sr.height<=0) return;
        Vector2 a=ToUV(new Vector2(sr.xMin+contact.xMin*sr.width,sr.yMin+contact.yMin*sr.height),lr);
        Vector2 b=ToUV(new Vector2(sr.xMin+contact.xMax*sr.width,sr.yMin+contact.yMin*sr.height),lr)-a;
        Vector2 c=ToUV(new Vector2(sr.xMin+contact.xMin*sr.width,sr.yMin+contact.yMax*sr.height),lr)-a;
        float det=b.x*c.y-b.y*c.x; if(Mathf.Abs(det)<1e-7f) return;
        Vector2 center=a+(b+c)*.5f;
        if(liquid.material!=mat) liquid.material=mat;
        mat.SetTexture("_Shape",mask); mat.SetVector("_Center",new Vector4(center.x,center.y,0,0));
        mat.SetVector("_Inv",new Vector4(c.y/det,-c.x/det,-b.y/det,b.x/det));
        mat.SetVector("_Rect",new Vector4(lr.xMin,lr.yMin,lr.width,lr.height));
        SetFloat("_Spread",pressSpread); SetFloat("_Depth",imprintDepth); SetFloat("_Wave",waveStrength); SetFloat("_Distort",distortion);
        SetFloat("_MaskScale",maskScale);
        SetFloat("_PressAttack",pressAttack); SetFloat("_PressRecovery",pressRecovery);
        SetFloat("_Active",1); elapsed=0; playing=true; ApplyFrame(0);
        if(debugLogs) Debug.Log("[Stamp V8] "+s.name+" center="+center+" timeScale="+Time.timeScale+" setupMs="+((Time.realtimeSinceStartup-contactStart)*1000f),this);
    }
    static Camera Cam(Image i) { Canvas c=i.canvas; if(!c || c.renderMode==RenderMode.ScreenSpaceOverlay) return null; return c.worldCamera; }
    Vector2 ToUV(Vector2 p,Rect lr) {
        Vector2 screen=RectTransformUtility.WorldToScreenPoint(Cam(stamp),stamp.rectTransform.TransformPoint(p));
        Vector2 local; RectTransformUtility.ScreenPointToLocalPointInRectangle(liquid.rectTransform,screen,Cam(liquid),out local);
        return new Vector2((local.x-lr.xMin)/lr.width,(local.y-lr.yMin)/lr.height);
    }
    static Rect DrawRect(Image i) {
        Rect r=i.GetPixelAdjustedRect(); Sprite s=i.overrideSprite; if(!s)s=i.sprite;
        if(i.preserveAspect && s && r.height>0 && s.rect.height>0) { float a=s.rect.width/s.rect.height; if(r.width/r.height>a){float w=r.height*a;r.x+=(r.width-w)*i.rectTransform.pivot.x;r.width=w;}else{float h=r.width/a;r.y+=(r.height-h)*i.rectTransform.pivot.y;r.height=h;} }
        return r;
    }
}
