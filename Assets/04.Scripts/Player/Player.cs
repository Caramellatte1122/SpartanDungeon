using System;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerCondition))]
[DisallowMultipleComponent]
public class Player : MonoBehaviour
{
    public event Action<ItemData> OnItemPicked;

    [field: SerializeField] public Transform DropPosition { get; private set; }

    public PlayerController Controller { get; private set; }
    public PlayerCondition Condition { get; private set; }

    public ItemData itemData; 
    public Action addItem; 

    private void Awake()
    {
        Controller = GetComponent<PlayerController>();
        Condition = GetComponent<PlayerCondition>();
        Condition.Bind(Controller);

        if (CharacterManager.Instance != null)
            CharacterManager.Instance.Player = this;
        else
            Debug.LogWarning("[Player] CharacterManager.Instance is NULL.");
    }

    public void Pick(ItemData item)
    {
        itemData = item;
        addItem?.Invoke();
        OnItemPicked?.Invoke(item);
    }
}