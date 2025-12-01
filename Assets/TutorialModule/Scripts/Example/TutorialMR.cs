using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.XR.ARFoundation;

public class TutorialMR : MonoBehaviour
{
    [SerializeField] private Camera mixedRealityCamera;
    [SerializeField] private ARSession arSession;
    [SerializeField] private ARCameraManager arCameraManager;
    void Start()
    {
        if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
        {
            urp.supportsHDR = false;
            Debug.Log("Set pipeline HDR support to: " + urp.supportsHDR);
        }
        if (mixedRealityCamera.GetUniversalAdditionalCameraData() is { } cameraData)
        {
            cameraData.SetRenderer(1);
            Debug.Log($"Set camera renderer to {cameraData.scriptableRenderer}");
            cameraData.allowHDROutput = false;
            cameraData.renderPostProcessing = false;
            Debug.Log($"Set URP properties for mixed reality.");
        }
        arSession.enabled = true;
        arCameraManager.enabled = true;
        mixedRealityCamera.clearFlags = CameraClearFlags.Color;
        mixedRealityCamera.backgroundColor = Color.clear;
        arSession.Reset();
        Debug.Log("Mixed Reality is enabled.");
    }
}
