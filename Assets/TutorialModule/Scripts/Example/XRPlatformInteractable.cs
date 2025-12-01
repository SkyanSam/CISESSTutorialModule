using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRPlatformInteractable : XRBaseInteractable
{
    [Range(0f,1f)] public float lerp = 0.1f;
    public Transform attachTransform;
    private IXRInteractor _interactor;
    
    protected override void OnEnable()
    {
        base.OnEnable();
        selectEntered.AddListener(OnSelectEntered);
        selectExited.AddListener(OnSelectExited);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        selectEntered.RemoveListener(OnSelectEntered);
        selectExited.RemoveListener(OnSelectExited);
    }

    private void OnSelectEntered(SelectEnterEventArgs eventArgs)
    {
        _interactor = eventArgs.interactorObject;
    }

    private void OnSelectExited(SelectExitEventArgs eventArgs)
    {
        _interactor = null;
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);

        if (updatePhase != XRInteractionUpdateOrder.UpdatePhase.Dynamic) return;
        if (_interactor == null) return;
        
        FollowInteractor();
    }

    private void FollowInteractor()
    {
        var targetPositionDelta = _interactor.transform.position - attachTransform.position;
        var newPosition = transform.position + targetPositionDelta * lerp;
        
        var targetForward = Vector3.ProjectOnPlane(_interactor.transform.forward, Vector3.up).normalized;
        var targetRotation = Quaternion.LookRotation(targetForward);
        var targetRotationDelta = targetRotation * Quaternion.Inverse(attachTransform.rotation);
        var newRotation = Quaternion.Slerp(transform.rotation, transform.rotation * targetRotationDelta, lerp);

        transform.position = newPosition;
        transform.rotation = newRotation;
    }
}
