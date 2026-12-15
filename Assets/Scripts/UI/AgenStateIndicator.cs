using UnityEngine;
using TMPro;

public class AgentStateIndicator : MonoBehaviour
{
    [SerializeField] private TMP_Text stateText;

    private GuardFSM guardFSM;
    private HunterAI hunterAI;
    private SentryFSM sentryFSM;

    private void Awake()
    {
        guardFSM = GetComponent<GuardFSM>();
        hunterAI = GetComponent<HunterAI>();
        sentryFSM = GetComponent<SentryFSM>();
    }

    private void LateUpdate() // display behaviour
    {
        if (guardFSM != null)
        {
            stateText.text = guardFSM.CurrentStateName;
        }
        else if (hunterAI != null)
        {
            stateText.text = hunterAI.CurrentStateName;
        }
        else if (sentryFSM != null)
        {
            stateText.text = sentryFSM.CurrentStateName;
        }
    }
}