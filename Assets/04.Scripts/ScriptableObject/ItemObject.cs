using UnityEngine;

public interface IInteractable
{
    string GetInteractPrompt();
    void OnInteract();
}

[DisallowMultipleComponent]
public class ItemObject : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData data;

    public string GetInteractPrompt()
    {
        if (data == null) return string.Empty;
        return $"{data.displayName}\n{data.description}";
    }

    public void OnInteract()
    {
        if (data == null) return;

        var pc = CharacterManager.Instance?.Player?.Condition;
        if (data.applyOnPickup && data.consumables != null && pc != null)
        {
            foreach (var c in data.consumables)
            {
                switch (c.type)
                {
                    case ConsumableType.Stamina:
                        pc.FreezeStamina(5f);
                        break;
                    case ConsumableType.Health:
                        pc.Heal(c.value);
                        break;
                }
            }
            Destroy(gameObject);
            return;
        }

        CharacterManager.Instance?.Player?.Pick(data);
        Destroy(gameObject);
    }
}