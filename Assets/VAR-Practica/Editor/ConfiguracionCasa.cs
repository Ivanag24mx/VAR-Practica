using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace VARPractica.Editor
{
    /// <summary>
    /// Al abrir el proyecto por primera vez crea la escena "Casa" con la casa, el sol y el jugador.
    /// Menú: VAR-Practica > Crear escena de la casa / Reconstruir casa.
    /// </summary>
    [InitializeOnLoad]
    public static class ConfiguracionCasa
    {
        const string RutaEscena = "Assets/VAR-Practica/Scenes/Casa.unity";
        const string RutaAudioAmbiente = "Assets/VAR-Practica/Audio/pajaros.mp3";
        const string RutaControles = "Assets/VAR-Practica/Input/ControlesCasa.inputactions";

        static ConfiguracionCasa()
        {
            EditorApplication.delayCall += () =>
            {
                if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (!File.Exists(RutaEscena)) CrearEscena();
            };
        }

        [MenuItem("VAR-Practica/Crear escena de la casa")]
        public static void CrearEscena()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Quitar la cámara por defecto (el jugador trae la suya) y ajustar el sol.
            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
                Object.DestroyImmediate(cam.gameObject);
            foreach (var luz in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                luz.gameObject.name = "Sol";
                luz.shadows = LightShadows.Soft;
                luz.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }

            var casa = new GameObject("Casa VAR-Practica");
            casa.AddComponent<ConstructorCasa>().Construir();

            var jugador = new GameObject("Jugador");
            jugador.tag = "Player"; // lightSwitch revisa CompareTag("Player")
            jugador.transform.position = new Vector3(8.5f, 0f, -3f);
            var cc = jugador.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            var camGo = new GameObject("Camara");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(jugador.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            var camara = camGo.AddComponent<Camera>();
            camara.nearClipPlane = 0.05f;
            camGo.AddComponent<AudioListener>();
            jugador.AddComponent<AudioSource>().playOnAwake = false;

            // Script de la clase: Script_Moves, con las acciones de ControlesCasa.inputactions
            var mov = jugador.AddComponent<Script_Moves>();
            var so = new SerializedObject(mov);
            so.FindProperty("moveValues").objectReferenceValue = Accion("Move");
            so.FindProperty("mLook").objectReferenceValue = Accion("Look");
            so.FindProperty("camera").objectReferenceValue = camGo.transform;
            so.FindProperty("speed").floatValue = 3f;
            so.FindProperty("rotSpeed").floatValue = 0.15f;
            so.ApplyModifiedPropertiesWithoutUndo();

            // Sonido ambiente: pájaros en loop
            var ambiente = new GameObject("Ambiente Pajaros");
            var fuente = ambiente.AddComponent<AudioSource>();
            fuente.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(RutaAudioAmbiente);
            fuente.loop = true;
            fuente.playOnAwake = true;
            fuente.volume = 0.5f;
            fuente.spatialBlend = 0f;
            if (fuente.clip == null) Debug.LogWarning("VAR-Practica: no encontré el audio en " + RutaAudioAmbiente);

            Directory.CreateDirectory(Path.GetDirectoryName(RutaEscena));
            EditorSceneManager.SaveScene(escena, RutaEscena);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(RutaEscena, true) };
            AssetDatabase.Refresh();
            Debug.Log("VAR-Practica: escena creada en " + RutaEscena);
        }

        static InputActionReference Accion(string nombre)
        {
            AssetDatabase.ImportAsset(RutaControles);
            var r = AssetDatabase.LoadAllAssetsAtPath(RutaControles)
                .OfType<InputActionReference>()
                .FirstOrDefault(x => x.action != null && x.action.name == nombre);
            if (r == null) Debug.LogWarning($"VAR-Practica: no encontré la acción '{nombre}' en {RutaControles}. Asígnala a mano en Script_Moves.");
            return r;
        }

        [MenuItem("VAR-Practica/Reconstruir casa")]
        public static void Reconstruir()
        {
            var constructor = Object.FindFirstObjectByType<ConstructorCasa>();
            if (constructor == null)
            {
                Debug.LogWarning("VAR-Practica: no hay un ConstructorCasa en la escena abierta.");
                return;
            }
            constructor.Construir();
            EditorSceneManager.MarkSceneDirty(constructor.gameObject.scene);
        }
    }
}
