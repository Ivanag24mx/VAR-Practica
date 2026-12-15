using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace VARPractica
{
    /// <summary>
    /// Construye una casa básica con primitivas: cochera, sala, 2 cuartos y baño,
    /// sin muebles, con una luz por espacio y dos apagadores (sala y cochera).
    ///
    /// Planta (vista desde arriba, metros; X a la derecha, Z hacia el fondo):
    ///
    ///   z=10 +--------+--------+----+--------+
    ///        |        |Cuarto 1|Baño|Cuarto 2|
    ///   z=6  +--------+        |    |        |
    ///        |        +--------+----+--------+  z=5
    ///        |Cochera |          Sala         |
    ///   z=0  +--====--+-------------[ ]-------+
    ///        x=0      x=4    x=8  x=10       x=14
    /// </summary>
    public class ConstructorCasa : MonoBehaviour
    {
        [Header("Medidas")]
        public float alturaMuro = 2.8f;
        public float grosorMuro = 0.15f;
        public float alturaPuerta = 2.1f;

        [Header("Opciones")]
        public bool construirTecho = true;
        public bool mostrarNombres = true;
        [Tooltip("Si la casa está vacía al darle Play, la construye en ese momento.")]
        public bool construirAlIniciarSiVacia = true;

        struct Abertura
        {
            public float desde, ancho, alto;
            public Abertura(float desde, float ancho, float alto) { this.desde = desde; this.ancho = ancho; this.alto = alto; }
        }

        struct Espacio
        {
            public string nombre; public float x0, z0, x1, z1; public Color piso;
            public Espacio(string n, float x0, float z0, float x1, float z1, Color piso)
            { nombre = n; this.x0 = x0; this.z0 = z0; this.x1 = x1; this.z1 = z1; this.piso = piso; }
            public Vector3 Centro => new Vector3((x0 + x1) * 0.5f, 0f, (z0 + z1) * 0.5f);
            public float Ancho => x1 - x0;
            public float Fondo => z1 - z0;
        }

        readonly Dictionary<string, Material> materiales = new Dictionary<string, Material>();
        Material materialBase;
        Transform raizMuros, raizPisos, raizLuces, raizApagadores;
        Canvas canvasInteraccion;

        void Awake()
        {
            if (construirAlIniciarSiVacia && transform.childCount == 0) Construir();
        }

        [ContextMenu("Construir casa")]
        public void Construir()
        {
            Limpiar();
            materiales.Clear();

            raizPisos = Grupo("Pisos");
            raizMuros = Grupo("Muros");
            raizLuces = Grupo("Luces");
            raizApagadores = Grupo("Apagadores");

            var espacios = new[]
            {
                new Espacio("Cochera",  0, 0,  4,  6, new Color(0.55f, 0.55f, 0.55f)),
                new Espacio("Sala",     4, 0, 14,  5, new Color(0.76f, 0.60f, 0.42f)),
                new Espacio("Cuarto 1", 4, 5,  8, 10, new Color(0.62f, 0.72f, 0.85f)),
                new Espacio("Baño",     8, 5, 10, 10, new Color(0.85f, 0.90f, 0.92f)),
                new Espacio("Cuarto 2",10, 5, 14, 10, new Color(0.70f, 0.82f, 0.62f)),
            };

            // Terreno
            Cubo("Terreno", transform, new Vector3(7f, -0.07f, 5f), new Vector3(40f, 0.1f, 40f), Mat("Terreno", new Color(0.35f, 0.55f, 0.30f)));

            // Pisos, letreros y luces
            var luces = new Dictionary<string, Light>();
            foreach (var e in espacios)
            {
                Cubo("Piso " + e.nombre, raizPisos, e.Centro + Vector3.down * 0.05f,
                     new Vector3(e.Ancho, 0.1f, e.Fondo), Mat("Piso " + e.nombre, e.piso));
                if (mostrarNombres) Letrero(e.nombre, e.Centro + Vector3.up * 0.01f);
                luces[e.nombre] = Luz(e);
            }

            // Muros (las aberturas se miden desde el punto inicial del muro)
            float p = alturaPuerta;
            Muro("Fachada",            new Vector3(0, 0, 0),  new Vector3(14, 0, 0),
                 new Abertura(0.5f, 3f, 2.4f),   // portón de la cochera
                 new Abertura(8f, 1f, p));       // puerta principal
            Muro("Muro derecho",       new Vector3(14, 0, 0), new Vector3(14, 0, 10));
            Muro("Muro trasero",       new Vector3(4, 0, 10), new Vector3(14, 0, 10));
            Muro("Cochera izquierdo",  new Vector3(0, 0, 0),  new Vector3(0, 0, 6));
            Muro("Cochera fondo",      new Vector3(0, 0, 6),  new Vector3(4, 0, 6));
            Muro("Cochera - Sala",     new Vector3(4, 0, 0),  new Vector3(4, 0, 10),
                 new Abertura(2f, 1f, p));       // puerta cochera -> sala
            Muro("Sala - Recámaras",   new Vector3(4, 0, 5),  new Vector3(14, 0, 5),
                 new Abertura(1f, 1f, p),        // cuarto 1
                 new Abertura(4.1f, 0.8f, p),    // baño
                 new Abertura(7f, 1f, p));       // cuarto 2
            Muro("Cuarto 1 - Baño",    new Vector3(8, 0, 5),  new Vector3(8, 0, 10));
            Muro("Baño - Cuarto 2",    new Vector3(10, 0, 5), new Vector3(10, 0, 10));

            // Techo
            if (construirTecho)
            {
                var techo = Mat("Techo", new Color(0.92f, 0.92f, 0.90f));
                float g = grosorMuro;
                Cubo("Techo cochera", transform, new Vector3(2f, alturaMuro + 0.05f, 3f), new Vector3(4f + g, 0.1f, 6f + g), techo);
                Cubo("Techo casa", transform, new Vector3(9f, alturaMuro + 0.05f, 5f), new Vector3(10f + g, 0.1f, 10f + g), techo);
            }

            // Apagadores (en la cara interior del muro, a 1.2 m de altura)
            canvasInteraccion = CrearCanvasInteraccion();
            float media = grosorMuro * 0.5f;
            CrearApagador("Apagador Sala", new Vector3(9.4f, 1.2f, media), Vector3.forward, luces["Sala"]);
            CrearApagador("Apagador Cochera", new Vector3(4f - media, 1.2f, 3.4f), Vector3.left, luces["Cochera"]);

#if UNITY_EDITOR
            if (!Application.isPlaying) AssetDatabase.SaveAssets();
#endif
        }

        [ContextMenu("Borrar casa")]
        public void Limpiar()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var hijo = transform.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(hijo); else DestroyImmediate(hijo);
            }
        }

        // ---------- piezas ----------

        void Muro(string nombre, Vector3 a, Vector3 b, params Abertura[] aberturas)
        {
            var raiz = new GameObject(nombre).transform;
            raiz.SetParent(raizMuros, false);
            var mat = Mat("Muro", new Color(0.96f, 0.94f, 0.88f));

            Vector3 dir = (b - a).normalized;
            float largo = Vector3.Distance(a, b);
            var lista = new List<Abertura>(aberturas);
            lista.Sort((x, y) => x.desde.CompareTo(y.desde));

            // Se alarga medio grosor en cada extremo para cerrar las esquinas.
            float cursor = -grosorMuro * 0.5f;
            int n = 0;
            foreach (var ab in lista)
            {
                Tramo(raiz, a, dir, cursor, ab.desde, 0f, alturaMuro, mat, ref n);
                Tramo(raiz, a, dir, ab.desde, ab.desde + ab.ancho, ab.alto, alturaMuro, mat, ref n); // dintel
                cursor = ab.desde + ab.ancho;
            }
            Tramo(raiz, a, dir, cursor, largo + grosorMuro * 0.5f, 0f, alturaMuro, mat, ref n);
        }

        void Tramo(Transform padre, Vector3 origen, Vector3 dir, float s0, float s1, float y0, float y1, Material mat, ref int n)
        {
            float largo = s1 - s0, alto = y1 - y0;
            if (largo <= 0.001f || alto <= 0.001f) return;
            Vector3 centro = origen + dir * (s0 + largo * 0.5f) + Vector3.up * (y0 + alto * 0.5f);
            bool enX = Mathf.Abs(dir.x) > 0.5f;
            Vector3 escala = enX ? new Vector3(largo, alto, grosorMuro) : new Vector3(grosorMuro, alto, largo);
            Cubo("Tramo " + (++n), padre, centro, escala, mat);
        }

        Light Luz(Espacio e)
        {
            var go = new GameObject("Luz " + e.nombre);
            go.transform.SetParent(raizLuces, false);
            go.transform.localPosition = e.Centro + Vector3.up * (alturaMuro - 0.3f);
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1f, 0.95f, 0.85f);
            l.range = Mathf.Max(e.Ancho, e.Fondo) * 1.2f;
            l.intensity = 1.5f;
            l.shadows = LightShadows.Hard; // evita que la luz atraviese los muros

            // Foquito visible en el techo
            var foco = Cubo("Foco", go.transform, Vector3.zero, new Vector3(0.25f, 0.05f, 0.25f), Mat("Foco", Color.white));
            foco.transform.localPosition = Vector3.up * 0.27f;
            Quitar(foco.GetComponent<Collider>());
            return l;
        }

        void CrearApagador(string nombre, Vector3 posicion, Vector3 normal, params Light[] luces)
        {
            var raiz = new GameObject(nombre);
            raiz.transform.SetParent(raizApagadores, false);
            raiz.transform.localPosition = posicion;
            raiz.transform.localRotation = Quaternion.LookRotation(normal);

            var placa = Cubo("Placa", raiz.transform, Vector3.zero, new Vector3(0.08f, 0.12f, 0.02f), Mat("Placa apagador", Color.white));
            placa.transform.localPosition = new Vector3(0f, 0f, 0.01f);

            Quitar(placa.GetComponent<Collider>());

            var palanca = Cubo("Palanca", raiz.transform, Vector3.zero, new Vector3(0.02f, 0.04f, 0.02f), Mat("Palanca apagador", new Color(0.8f, 0.8f, 0.78f)));
            palanca.transform.localPosition = new Vector3(0f, 0.02f, 0.025f);
            Quitar(palanca.GetComponent<Collider>());

            // Zona de interacción (trigger) frente al apagador, del piso a 1.8 m.
            var zona = raiz.AddComponent<BoxCollider>();
            zona.isTrigger = true;
            zona.center = new Vector3(0f, -0.4f, 0.6f);
            zona.size = new Vector3(1.2f, 2f, 1.2f);

            // Script de la clase: lightSwitch (campos privados serializados).
            var ls = raiz.AddComponent<lightSwitch>();
            var listaLuces = new List<GameObject>();
            foreach (var l in luces) listaLuces.Add(l.gameObject);
            AsignarCampo(ls, "light", listaLuces);
            AsignarCampo(ls, "interCanvas", canvasInteraccion);
            AsignarCampo(ls, "lightSwitchAction", new InputAction("Interactuar", InputActionType.Button, "<Keyboard>/e"));
        }

        Canvas CrearCanvasInteraccion()
        {
            var go = new GameObject("Canvas Interaccion");
            go.transform.SetParent(transform, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var escalador = go.AddComponent<CanvasScaler>();
            escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escalador.referenceResolution = new Vector2(1920, 1080);

            var textoGo = new GameObject("Texto");
            textoGo.transform.SetParent(go.transform, false);
            var rt = textoGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 160f);
            rt.sizeDelta = new Vector2(900f, 80f);
            var texto = textoGo.AddComponent<Text>();
            texto.text = "Presiona E para apagar la luz";
            texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            texto.fontSize = 44;
            texto.alignment = TextAnchor.MiddleCenter;
            texto.color = Color.white;
            textoGo.AddComponent<Outline>().effectColor = Color.black;

            go.SetActive(false);
            return canvas;
        }

        static void AsignarCampo(Object destino, string campo, object valor)
        {
            var f = destino.GetType().GetField(campo, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (f == null) { Debug.LogWarning($"{destino.GetType().Name} no tiene el campo '{campo}'"); return; }
            f.SetValue(destino, valor);
        }

        void Letrero(string texto, Vector3 posicion)
        {
            var go = new GameObject("Letrero " + texto);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = posicion;
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var tm = go.AddComponent<TextMesh>();
            tm.text = texto;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontSize = 64;
            tm.characterSize = 0.06f;
            tm.color = new Color(0.15f, 0.15f, 0.15f);
            var fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (fuente != null)
            {
                tm.font = fuente;
                go.GetComponent<MeshRenderer>().sharedMaterial = fuente.material;
            }
        }

        // ---------- utilidades ----------

        Transform Grupo(string nombre)
        {
            var t = new GameObject(nombre).transform;
            t.SetParent(transform, false);
            return t;
        }

        GameObject Cubo(string nombre, Transform padre, Vector3 posicion, Vector3 escala, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = nombre;
            go.transform.SetParent(padre, false);
            go.transform.localPosition = posicion;
            go.transform.localScale = escala;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static void Quitar(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
        }

        Material Mat(string nombre, Color color)
        {
            if (materiales.TryGetValue(nombre, out var cache) && cache != null) return cache;

            if (materialBase == null)
            {
                // Usa el material por defecto del pipeline activo (Built-in o URP).
                var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                materialBase = tmp.GetComponent<Renderer>().sharedMaterial;
                Quitar(tmp);
            }

            Material m;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                // En el editor se guardan como assets para que la escena los conserve.
                const string carpeta = "Assets/VAR-Practica/Materials";
                if (!AssetDatabase.IsValidFolder(carpeta)) AssetDatabase.CreateFolder("Assets/VAR-Practica", "Materials");
                string ruta = carpeta + "/" + nombre + ".mat";
                m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
                if (m == null)
                {
                    m = new Material(materialBase);
                    AssetDatabase.CreateAsset(m, ruta);
                }
                m.color = color;
                EditorUtility.SetDirty(m);
                materiales[nombre] = m;
                return m;
            }
#endif
            m = new Material(materialBase) { name = nombre, color = color };
            materiales[nombre] = m;
            return m;
        }
    }
}
