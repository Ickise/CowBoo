using UnityEngine;

public class ToolManager : MonoBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private ToolBase vacuum;
    [SerializeField] private ToolBase soundMaker;

    private ToolBase activeTool;

    private void Start()
    {
        activeTool = soundMaker;
        soundMaker.gameObject.SetActive(true);
        vacuum.gameObject.SetActive(false);
    }

    private void Update()
    {
        var isVacuumHeld = inputReader.RightTriggerIsPressed;
        var isSoundHeld = inputReader.LeftTriggerIsPressed;

        if (isVacuumHeld == isSoundHeld) return;

        SwitchTool(isVacuumHeld ? vacuum : soundMaker);
    }

    private void SwitchTool(ToolBase newTool)
    {
        if (activeTool == newTool) return;

        activeTool.gameObject.SetActive(false);
        newTool.gameObject.SetActive(true);
        activeTool = newTool;
    }
}