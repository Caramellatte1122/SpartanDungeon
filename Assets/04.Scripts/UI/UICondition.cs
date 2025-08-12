using UnityEngine;

[DefaultExecutionOrder(-10)]
public class UICondition : MonoBehaviour
{
    public Condition health;
    public Condition stamina;

    private void Start()
    {
        if (CharacterManager.Instance?.Player?.Condition != null)
        {
            CharacterManager.Instance.Player.Condition.uiCondition = this;
        }
        else
        {
            Debug.LogWarning("[UICondition] Check: CharacterManager/Player/Condition");
        }
    }
}