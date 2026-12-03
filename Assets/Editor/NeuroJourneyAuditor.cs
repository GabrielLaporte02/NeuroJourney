using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class NeuroJourneyAuditor
{
    static readonly List<string> findings = new List<string>();
    static int errors, warnings, infos, objects, buttons;
    static string context;
    static readonly Vector2 target = new Vector2(874, 402); // iPhone 16 landscape, logical points; estimate

    [MenuItem("NeuroJourney/Auditoria do projeto/Executar auditoria")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorUtility.DisplayDialog("Auditoria", "Saia do Play Mode antes de executar.", "OK"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var setup = EditorSceneManager.GetSceneManagerSetup();
        if (setup.Any(s => string.IsNullOrEmpty(s.path)) || Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty)) { EditorUtility.DisplayDialog("Auditoria", "Salve todas as cenas abertas antes de executar.", "OK"); return; }
        findings.Clear(); errors = warnings = infos = objects = buttons = 0;
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
        var prefabs = AssetDatabase.FindAssets("t:Prefab", new[]{"Assets"}).Select(AssetDatabase.GUIDToAssetPath).ToArray();
        try
        {
            foreach (var entry in scenes)
            {
                context = entry.path;
                EditorUtility.DisplayProgressBar("NeuroJourney Auditor", context, 0.2f);
                try {
                    var scene = EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Single);
                    foreach (var root in scene.GetRootGameObjects()) Inspect(root, false);
                } catch(Exception e) { Add("ERRO", "Cena", e.Message); }
            }
            for(int i=0;i<prefabs.Length;i++)
            {
                context = prefabs[i];
                EditorUtility.DisplayProgressBar("NeuroJourney Auditor", context, 0.4f+0.6f*i/Mathf.Max(1,prefabs.Length));
                try { var root = AssetDatabase.LoadAssetAtPath<GameObject>(context); if(root) Inspect(root,true); else Add("ERRO","Prefab","Não foi possível carregar."); }
                catch(Exception e) { Add("ALERTA","Prefab",e.Message); }
            }
        }
        finally { try { EditorSceneManager.RestoreSceneManagerSetup(setup); } finally { EditorUtility.ClearProgressBar(); } }
        var report = new StringBuilder();
        report.AppendLine("NEUROJOURNEY — AUDITORIA ESTÁTICA\n"+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        report.AppendLine($"Cenas habilitadas: {scenes.Length} | Prefabs encontrados: {prefabs.Length} | Objetos: {objects} | Botões: {buttons}");
        report.AppendLine($"Erros: {errors} | Alertas: {warnings} | Informações: {infos}\n");
        report.AppendLine("Alertas são candidatos a revisão, não bugs confirmados. Áreas de toque estimadas em pontos para iPhone 16 landscape (874 x 402); alvo infantil sugerido: 60 pt, mínimo de referência: 44 pt. Layout dinâmico, máscaras e eventos registrados em código exigem teste real. Prefabs sem Canvas não têm tamanho estimado.\n");
        foreach(var f in findings.OrderBy(f=>f.StartsWith("ERRO")?0:f.StartsWith("ALERTA")?1:2)) report.AppendLine(f);
        var dir = Path.GetFullPath(Path.Combine(Application.dataPath,"../Auditoria")); Directory.CreateDirectory(dir);
        var path = Path.Combine(dir,"NeuroJourney-auditoria.txt"); File.WriteAllText(path,report.ToString(),Encoding.UTF8);
        Debug.Log($"Auditoria concluída: {errors} erros, {warnings} alertas. {path}"); EditorUtility.RevealInFinder(path);
    }
    static void Add(string level,string obj,string message) { if(level=="ERRO") errors++; else if(level=="ALERTA") warnings++; else infos++; findings.Add($"{level} | {context} | {obj} | {message}"); }
    static string NameOf(Transform t) { return t.parent ? NameOf(t.parent)+"/"+t.name : t.name; }
    static void Inspect(GameObject root,bool prefab)
    {
        foreach(var t in root.GetComponentsInChildren<Transform>(true))
        {
            objects++; var go=t.gameObject; var name=NameOf(t);
            if(PrefabUtility.GetPrefabInstanceStatus(go)==PrefabInstanceStatus.MissingAsset) Add("ERRO",name,"Instância de prefab sem asset.");
            foreach(var c in go.GetComponents<Component>())
            {
                if(!c) { Add("ERRO",name,"Componente/script ausente."); continue; }
                if(c is MonoBehaviour) {
                    var prop = new SerializedObject(c).GetIterator();
                    if(c.GetType().Name == "NavegacaoJogo") { var so = new SerializedObject(c); foreach(var field in new[]{"_cenaMenu","_cenaMapa"}) { var sp=so.FindProperty(field); if(sp!=null && !EditorBuildSettings.scenes.Any(e=>e.enabled && Path.GetFileNameWithoutExtension(e.path)==sp.stringValue)) Add("ERRO",name,$"{field}: cena não habilitada na lista de build."); } }
                    while(prop.Next(true)) if(prop.propertyType==SerializedPropertyType.ObjectReference && prop.objectReferenceValue==null && !prop.objectReferenceEntityIdValue.Equals(default(UnityEngine.EntityId))) Add("ERRO",name,$"{c.GetType().Name}.{prop.propertyPath}: referência quebrada.");
                }
                if(c is CanvasScaler scaler) Add("INFO",name,$"Canvas Scaler: {scaler.uiScaleMode}; referência {scaler.referenceResolution}; match {scaler.matchWidthOrHeight}.");
                if(c is Button b) {
                    buttons++;
                    if(!b.interactable || !b.enabled) Add("INFO",name,"Botão desabilitado; verificar se intencional.");
                    if(b.onClick.GetPersistentEventCount()==0) Add("ALERTA",name,"Sem evento persistente OnClick; pode ser conectado em código.");
                    for(int i=0;i<b.onClick.GetPersistentEventCount();i++) {
                        if(b.onClick.GetPersistentListenerState(i)==UnityEngine.Events.UnityEventCallState.Off) continue;
                        if(!b.onClick.GetPersistentTarget(i) || string.IsNullOrEmpty(b.onClick.GetPersistentMethodName(i))) Add("ERRO",name,$"OnClick {i}: alvo ou método ausente.");
                    }
                    if(!prefab && go.activeInHierarchy && b.enabled && b.interactable && b.transform is RectTransform rt) {
                        float scale=EstimateScale(b); if(scale>0) {
                            float size=Mathf.Min(Mathf.Abs(rt.rect.width*rt.lossyScale.x),Mathf.Abs(rt.rect.height*rt.lossyScale.y));
                            var canvas=b.GetComponentInParent<Canvas>(); if(canvas) { var cs=canvas.rootCanvas.transform.lossyScale; size=Mathf.Min(Mathf.Abs(rt.rect.width*rt.lossyScale.x/Mathf.Max(Mathf.Abs(cs.x),0.0001f)),Mathf.Abs(rt.rect.height*rt.lossyScale.y/Mathf.Max(Mathf.Abs(cs.y),0.0001f))); }
                            size*=scale; if(size<60) Add("ALERTA",name,$"Menor dimensão estimada: {size:F1} pt; "+(size<44?"abaixo de 44 pt.":"abaixo do alvo infantil de 60 pt."));
                        }
                    }
                }
                if(c is TMP_Text tmp && tmp.enabled && go.activeInHierarchy) {
                    if(string.IsNullOrWhiteSpace(tmp.text)) Add("INFO",name,"Texto vazio; pode ser preenchido em execução.");
                    if(!prefab && !tmp.enableAutoSizing) { float scale=EstimateScale(tmp); if(scale>0 && tmp.fontSize*scale<14) Add("ALERTA",name,$"Fonte estimada em {tmp.fontSize*scale:F1} pt (sem considerar escala local)."); }
                }
            }
        }
    }
    static float EstimateScale(Component c)
    {
        var canvas=c.GetComponentInParent<Canvas>(); if(!canvas || canvas.rootCanvas.renderMode==RenderMode.WorldSpace) return -1;
        var scaler=canvas.rootCanvas.GetComponent<CanvasScaler>(); if(!scaler || scaler.uiScaleMode!=CanvasScaler.ScaleMode.ScaleWithScreenSize) return -1;
        var r=scaler.referenceResolution; if(r.x<=0 || r.y<=0) return -1;
        float x=target.x/r.x,y=target.y/r.y;
        switch(scaler.screenMatchMode) { case CanvasScaler.ScreenMatchMode.Expand: return Mathf.Min(x,y); case CanvasScaler.ScreenMatchMode.Shrink: return Mathf.Max(x,y); default: return Mathf.Pow(2,Mathf.Lerp(Mathf.Log(x,2),Mathf.Log(y,2),scaler.matchWidthOrHeight)); }
    }
}
