using System;
using System.Collections.Generic;
using UnityEngine;

public class StopComponentsOnTutorial : MonoBehaviour
{
    [Serializable]
    class StopComponentInfo
    {
        public Behaviour Component;
        [HideInInspector] public bool OldEnabled;
    };

    
    [SerializeField] private List<StopComponentInfo> _stopComponents;
    [SerializeField] private TutorialDisplay _tutorialDisplay;

    private bool _oldEnabled = false;


    private void Update()
    {
        bool tutorialStop = _tutorialDisplay.GetTutoorialStop();


        if (tutorialStop == _oldEnabled) return;

        _oldEnabled = tutorialStop;

        if (tutorialStop)
            Disable();
        else
            Enable();
    }


    private void Enable()
    {
        foreach (var component in _stopComponents)
        {
            if (!component.OldEnabled) continue;

            component.Component.enabled = true;
        }
    }

    private void Disable()
    {
        foreach (var component in _stopComponents)
        {
            component.OldEnabled = component.Component.enabled;

            component.Component.enabled = false;
        }
    }
}
