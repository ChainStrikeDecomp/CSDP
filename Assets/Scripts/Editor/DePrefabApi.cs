using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Callbacks;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DePrefabApi
{
    private static HttpListener _listener;
    private static volatile bool _processing = false;
    private static volatile bool _error = false;

    [DidReloadScripts]
    private static void OnScriptsReloaded()
    {
        StartBackgroundService();
    }

    [MenuItem("Assets / DePrefab / Start Service")]
    public static void StartBackgroundService()
    {
        if (_listener == null || !_listener.IsListening)
        {
            _processing = false;
            _error = false;

            _listener = new HttpListener();
            _listener.Prefixes.Add("http://localhost:8182/DePrefabUI/");
            _listener.Prefixes.Add("http://localhost:8182/DePrefab/");
            _listener.Prefixes.Add("http://localhost:8182/DeAtlas/");
            _listener.Prefixes.Add("http://localhost:8182/DeAtlasSG/");
            _listener.Prefixes.Add("http://localhost:8182/CharAnimation/");
            _listener.Prefixes.Add("http://localhost:8182/ImportScriptAnimEffect/");
            _listener.Prefixes.Add("http://localhost:8182/ImportScriptSkillAttackEffect/");
            _listener.Prefixes.Add("http://localhost:8182/ImportScriptSkillDamageEffect/");
            _listener.Prefixes.Add("http://localhost:8182/ImportScriptScreenFlashEffect/");
            _listener.Prefixes.Add("http://localhost:8182/LinkSimpleAnimation/");
            _listener.Prefixes.Add("http://localhost:8182/RelinkProper/");
            _listener.Prefixes.Add("http://localhost:8182/CreateScene/");
            _listener.Prefixes.Add("http://localhost:8182/LoadSceneLightmaps/");
            _listener.Prefixes.Add("http://localhost:8182/Waiting/");
            _listener.Start();

            _listener.BeginGetContext(ReceiveRequest, _listener);
            Debug.Log("Listener is launched on port 8182");
        }
    }

    [MenuItem("Assets / DePrefab / Stop Service")]
    public static void StopBackgroundService()
    {
        if (_listener != null && _listener.IsListening)
        {
            _listener.Stop();
            _listener = null;
            Debug.Log("Listener is stopped");
        }
    }

    private static void ReceiveRequest(IAsyncResult result)
    {
        HttpListenerResponse response;
        byte[] buffer;

        var listener = (HttpListener)result.AsyncState;
        if (listener == null || !listener.IsListening) return;

        try
        {
            HttpListenerContext context = listener.EndGetContext(result);
            listener.BeginGetContext(ReceiveRequest, listener);

            HttpListenerRequest request = context.Request;
            string absolutePath = request.Url.AbsolutePath;

            // Split the path by '/' and clean up empty segments
            string[] segments = absolutePath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

            string endpoint = string.Empty;
            string textParam = string.Empty;
            string textBody = string.Empty;

            if (segments.Length >= 2)
            {
                endpoint = segments[0];
                textParam = Uri.UnescapeDataString(string.Join('/', segments[1..]));
            }

            if (endpoint == "RelinkProper" || endpoint == "LoadSceneLightmaps" || endpoint == "DeAtlasSG")
            {
                using (Stream bodyStream = request.InputStream)
                {
                    using (StreamReader reader = new StreamReader(bodyStream, request.ContentEncoding ?? Encoding.UTF8))
                    {
                        textBody = reader.ReadToEnd();
                    }
                }
            }

            string capturedEndpoint = endpoint;
            string capturedParam = textParam;

            if (endpoint == "Waiting")
            {
                if (_error)
                {
                    // clear the error (to make it easier to handle) but also report it.
                    _error = false;
                    response = context.Response;
                    buffer = System.Text.Encoding.UTF8.GetBytes("error");
                    response.ContentLength64 = buffer.Length;
                    response.OutputStream.Write(buffer, 0, buffer.Length);
                    response.OutputStream.Close();
                    return;
                } 
                else
                {
                    response = context.Response;
                    buffer = System.Text.Encoding.UTF8.GetBytes(_processing.ToString().ToLower());
                    response.ContentLength64 = buffer.Length;
                    response.OutputStream.Write(buffer, 0, buffer.Length);
                    response.OutputStream.Close();
                    return;
                }
            }

            Debug.Log($"Listener request at {capturedEndpoint} {capturedParam}");

            if (_processing)
            {
                response = context.Response;
                buffer = System.Text.Encoding.UTF8.GetBytes("Processing");
                response.ContentLength64 = buffer.Length;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
                return;
            }

            // send to main thread
            _processing = true; // set this here instead of in handler since main thread only runs while focused
            EditorApplication.delayCall += () =>
            {
                HandleReceivedData(capturedEndpoint, capturedParam, textBody);
            };

            response = context.Response;
            buffer = System.Text.Encoding.UTF8.GetBytes("OK");
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.OutputStream.Close();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error in HttpListener callback: {ex.Message}");
        }
    }

    private static void HandleReceivedData(string capturedEndpoint, string capturedParam, string textBody)
    {
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        switch (capturedEndpoint)
        {
            case "DePrefabUI":
                var manager = GameObject.Find("UIManager");
                if (manager == null)
                {
                    Debug.LogError("No UIManager exists in scene!");
                    break;
                }
                try
                {
                    var pf = new ImportDePrefab();
                    pf.StartUnguided($"Assets/ExportedPrefab/ui/prefab/{capturedParam}.json", manager);
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "DePrefab":
                try
                {
                    var pf = new ImportDePrefab();
                    pf.StartUnguided($"Assets/ExportedPrefab/{capturedParam}.json", null);
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "DeAtlas":
                try
                {
                    var pf = new ImportDeAtlas();
                    pf.StartUnguided($"Assets/ExportedPrefab/ui/atlas/{capturedParam}.json");
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "DeAtlasSG":
                try
                {
                    var pf = new ImportDeAtlas();
                    pf.StartUnguided($"Assets/ExportedPrefab/ui/atlas/{capturedParam}.json", textBody);
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "CharAnimation":
                try
                {
                    var controller = Resources.Load<AnimatorController>($"char/animation/controller/{capturedParam}");
                    RelinkCharacterAnimation.LinkAnimationsForCharacterAsset_Internal(controller);
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "LinkSimpleAnimation":
                try
                {
                    var controller = Resources.Load<AnimatorController>(capturedParam);
                    RelinkSimpleAnimation.LinkAnimationsForAsset_Internal(capturedParam, controller);
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "ImportScriptAnimEffect":
                try
                {
                    ScriptableObjectImporter.Create_AnimationEffectScriptableObjectData_Internal($"{Application.dataPath}/ExportedPrefab/{capturedParam}.json");
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "ImportScriptScreenFlashEffect":
                try
                {
                    ScriptableObjectImporter.Create_ScreenFlashEffectScriptableObjectData_Internal($"{Application.dataPath}/ExportedPrefab/{capturedParam}.json");
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "ImportScriptSkillAttackEffect":
                try
                {
                    ScriptableObjectImporter.Create_SkillAttackEffectScriptableObjectData_Internal($"{Application.dataPath}/ExportedPrefab/{capturedParam}.json");
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "ImportScriptSkillDamageEffect":
                try
                {
                    ScriptableObjectImporter.Create_SkillDamageEffectScriptableObjectData_Internal($"{Application.dataPath}/ExportedPrefab/{capturedParam}.json");
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "RelinkProper":
                try
                {
                    var controller = Resources.Load<AnimatorController>(capturedParam);
                    RelinkSimpleAnimation.LinkAnimationsForAsset_FromDump(controller, textBody);
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "LoadSceneLightmaps":
                try
                {
                    SceneDecompHelper.LoadLightmaps(capturedParam, textBody);
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            case "CreateScene":
                try
                {
                    if (!File.Exists(Application.dataPath + $"/Scenes/{capturedParam}.unity"))
                    {
                        Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                        if (EditorSceneManager.SaveScene(newScene, $"Assets/Scenes/{capturedParam}.unity"))
                        {
                            List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
                            bool alreadyInBuild = buildScenes.Exists(scene => scene.path == $"Assets/Scenes/{capturedParam}.unity");

                            if (!alreadyInBuild)
                            {
                                buildScenes.Add(new EditorBuildSettingsScene($"Assets/Scenes/{capturedParam}.unity", true));

                                EditorBuildSettings.scenes = buildScenes.ToArray();
                                Debug.Log($"Successfully added Assets/Scenes/{capturedParam}.unity to Build Settings.");
                            }
                            else
                            {
                                Debug.LogError($"Scene at Assets/Scenes/{capturedParam}.unity is already in the Build Settings.");
                            }
                        }
                        else
                        {
                            Debug.LogError($"Failed to save the scene at Assets/Scenes/{capturedParam}.unity");
                        }
                    }
                    else
                    {
                        Debug.Log($"Scene Assets/Scenes/{capturedParam}.unity already exists.");
                    }
                }
                catch (Exception ex)
                {
                    _error = true;
                    Debug.LogError(ex);
                }
                break;
            default:
                Debug.LogError($"Unknown listener request type {capturedEndpoint}");
                break;
        }
        Debug.Log($"Finished processing {capturedEndpoint} {capturedParam}.");
        EditorUtility.UnloadUnusedAssetsImmediate();
        GC.Collect();
        _processing = false;
    }
}