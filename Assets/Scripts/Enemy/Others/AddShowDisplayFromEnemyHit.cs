using UnityEngine;

public class AddShowDisplayFromEnemyHit : MonoBehaviour
{
    [SerializeField] private TutorialDisplay _tutorialDisplay;
    
    private void Awake()
    {
        GetComponent<EnemyBeAttacked>()?.SetReaction(ShowDisplay);
        enabled = false;
    }

    private void ShowDisplay(ItemParameter item)
    {
        _tutorialDisplay.SetDisPlayFlag(4, true);

        GetComponent<EnemyBeAttacked>()?.RemoveReaction(ShowDisplay);
    }
}
