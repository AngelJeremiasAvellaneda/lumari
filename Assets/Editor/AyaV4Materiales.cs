// LUMARI - Aya V4. Guardar dentro de Assets/Editor (Unity 6 / URP).
// Importa colores y emission; menu opcional para materiales persistentes y luz.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class AyaV4Materiales : AssetPostprocessor
{
    struct Ajuste
    {
        public string hex; public float emision, roughness;
        public Ajuste(string h, float e, float r) { hex=h; emision=e; roughness=r; }
    }
    static readonly Dictionary<string,Ajuste> Paleta = new Dictionary<string,Ajuste>()
    {
        { "AyaV4_Petalos_Rosa_01", new Ajuste("#D79BE2", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Rosa_02", new Ajuste("#E6A6D7", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Rosa_03", new Ajuste("#F6B7CE", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Rosa_04", new Ajuste("#FFC5C9", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Rosa_05", new Ajuste("#FFE0CB", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Violeta_01", new Ajuste("#9872D2", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Violeta_02", new Ajuste("#AA7DDD", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Violeta_03", new Ajuste("#BA89DF", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Violeta_04", new Ajuste("#D09AE7", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Violeta_05", new Ajuste("#E9B9E8", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Cola_01", new Ajuste("#9169C7", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Cola_02", new Ajuste("#A079D4", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Cola_03", new Ajuste("#B18ADE", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Cola_04", new Ajuste("#C79CE5", 0.16f, 0.66f) },
        { "AyaV4_Petalos_Cola_05", new Ajuste("#F0BAD9", 0.16f, 0.66f) },
        { "AyaV4_Rostro", new Ajuste("#FFD397", 0.50f, 0.65f) },
        { "AyaV4_Tallo_Cuerpo", new Ajuste("#B98CB6", 0.12f, 0.72f) },
        { "AyaV4_Ojos_Luminosos", new Ajuste("#FFF5D2", 2.50f, 0.72f) },
        { "AyaV4_Sonrisa", new Ajuste("#B78065", 0.00f, 0.72f) },
        { "AyaV4_Tallos_Finos", new Ajuste("#604289", 0.00f, 0.72f) },
        { "AyaV4_Cristal_Borde", new Ajuste("#FFD08E", 1.50f, 0.35f) },
        { "AyaV4_Cristal_Rosa", new Ajuste("#F3A7B9", 0.35f, 0.35f) },
        { "AyaV4_Cristal_Violeta", new Ajuste("#B58AE0", 0.30f, 0.35f) },
        { "AyaV4_Marcas_Doradas", new Ajuste("#FFD9A1", 0.65f, 0.72f) },
    };
    const string Carpeta = "Assets/NPC/Aya/Materials/AyaV4_Automaticos";

    static bool Buscar(string nombre, out string clave, out Ajuste a)
    {
        clave = nombre;
        if (Paleta.TryGetValue(clave, out a)) return true;
        foreach (var kv in Paleta)
        {
            if (nombre.StartsWith(kv.Key + ".", StringComparison.Ordinal) ||
                nombre == kv.Key + " (Instance)")
            { clave=kv.Key; a=kv.Value; return true; }
        }
        a=default; return false;
    }
    static void Aplicar(Material m, Ajuste a, Shader shader)
    {
        m.shader=shader;
        Color c; ColorUtility.TryParseHtmlString(a.hex, out c);
        m.SetTexture("_BaseMap", null);
        m.SetColor("_BaseColor", c);
        m.SetFloat("_Metallic", 0f);
        m.SetFloat("_Smoothness", 1f-a.roughness);
        m.SetTexture("_EmissionMap", null);
        Color em=c*a.emision; em.a=1;
        m.SetColor("_EmissionColor", a.emision>0 ? em : Color.black);
        if (a.emision>0)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
        }
        else
        {
            m.DisableKeyword("_EMISSION");
            m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.EmissiveIsBlack;
        }
    }
    void OnPostprocessMaterial(Material material)
    {
        if (!assetPath.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) return;
        if (!System.IO.Path.GetFileNameWithoutExtension(assetPath).StartsWith("Aya_V4_Animada", StringComparison.OrdinalIgnoreCase)) return;
        Shader shader=Shader.Find("Universal Render Pipeline/Lit");
        if (shader!=null && Buscar(material.name, out _, out Ajuste a)) Aplicar(material,a,shader);
    }
    static void CrearCarpeta(string ruta)
    {
        string[] partes=ruta.Split('/'); string actual=partes[0];
        for(int i=1;i<partes.Length;i++)
        {
            string sig=actual+"/"+partes[i];
            if(!AssetDatabase.IsValidFolder(sig)) AssetDatabase.CreateFolder(actual,partes[i]);
            actual=sig;
        }
    }
    [MenuItem("LUMARI/Aya V4/Aplicar materiales y luz a Aya seleccionada")]
    static void Configurar()
    {
        GameObject root=Selection.activeGameObject;
        if(root==null || EditorUtility.IsPersistent(root) || EditorApplication.isPlaying)
        { EditorUtility.DisplayDialog("Aya V4","Selecciona Aya_Controlador en Hierarchy fuera de Play.","Aceptar"); return; }
        Shader shader=Shader.Find("Universal Render Pipeline/Lit");
        if(shader==null) { Debug.LogError("Aya V4 necesita un proyecto URP."); return; }
        var renderers=root.GetComponentsInChildren<Renderer>(true);
        var cache=new Dictionary<string,Material>();
        int cambios=0; Bounds bounds=default; bool first=true; Renderer rostro=null;
        foreach(var r in renderers)
        {
            if (r.name.StartsWith("Aya_Rostro",StringComparison.Ordinal)) rostro=r;
            var mats=r.sharedMaterials; bool cambio=false;
            for(int i=0;i<mats.Length;i++)
            {
                if(mats[i]==null || !Buscar(mats[i].name,out string clave,out Ajuste a)) continue;
                if(!cache.TryGetValue(clave,out Material mat))
                {
                    CrearCarpeta(Carpeta);
                    string path=Carpeta+"/"+clave+".mat";
                    mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                    if(mat==null){ mat=new Material(shader); mat.name=clave; AssetDatabase.CreateAsset(mat,path); }
                    Undo.RecordObject(mat,"Material Aya V4"); Aplicar(mat,a,shader); EditorUtility.SetDirty(mat); cache[clave]=mat;
                }
                mats[i]=mat; cambio=true;
            }
            if(cambio)
            {
                Undo.RecordObject(r,"Materiales Aya V4"); r.sharedMaterials=mats;
                PrefabUtility.RecordPrefabInstancePropertyModifications(r);
                cambios++;
                if(first){bounds=r.bounds;first=false;}else bounds.Encapsulate(r.bounds);
            }
        }
        if(cambios==0){Debug.LogWarning("No se encontraron materiales AyaV4_ en el objeto seleccionado. Comprueba el FBX V4 y la importacion de materiales.");return;}
        Transform existente=root.transform.Find("LuzMagicaAya");
        GameObject go=existente!=null ? existente.gameObject : new GameObject("LuzMagicaAya");
        if(existente==null){Undo.RegisterCreatedObjectUndo(go,"Luz de Aya"); Undo.SetTransformParent(go.transform,root.transform,"Luz de Aya");}
        Light l=go.GetComponent<Light>(); if(l==null) l=Undo.AddComponent<Light>(go);
        Undo.RecordObject(l,"Luz de Aya"); Undo.RecordObject(go.transform,"Posicion luz Aya");
        float h=Mathf.Max(.1f,bounds.size.y);
        Vector3 cara=rostro!=null ? rostro.bounds.center : bounds.center+Vector3.up*h*.22f;
        go.transform.position=cara+root.transform.forward*h*.35f;
        l.type=LightType.Point; l.color=new Color(1f,.84f,.67f); l.intensity=1.5f; l.range=Mathf.Max(3f,h); l.shadows=LightShadows.None; l.lightmapBakeType=LightmapBakeType.Realtime;
        PrefabUtility.RecordPrefabInstancePropertyModifications(l);
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Aya V4: "+cambios+" renderers configurados. Usa el Global Volume Bloom de tu escena. Si la luz queda detras, mueve LuzMagicaAya delante del rostro.");
    }
}
