using UnityEngine;

public class RunStopFromTutorial : MonoBehaviour
{
    [SerializeField] private TutorialDisplay _display;

    private MashroomRun _run;


    private void Awake()
    {
        _run = GetComponent<MashroomRun>();

        if(!_run)
            enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (_display.GetTutoorialStop())

            _run.SetRunInfo(2);
        else
            _run.SetRunInfo(0);
    }
}
