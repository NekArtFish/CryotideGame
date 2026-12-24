using System.Collections.Generic;
using UnityEngine;

public enum EquipmentSlot
{
    Head,
    RightHand,
    RightShoulder,
    Back
}

public class OperativeRig : MonoBehaviour
{
    [Header("Точки крепления (Sockets)")]
    [SerializeField] private Transform headSocket;
    [SerializeField] private Transform rightHandSocket;
    [SerializeField] private Transform rightShoulderSocket;
    [SerializeField] private Transform backSocket;

    [Header("Тестовые префабы (можно оставить пустыми)")]
    [SerializeField] private GameObject defaultHelmet;
    [SerializeField] private GameObject defaultWeapon;
    [SerializeField] private GameObject defaultShoulderModule;
    [SerializeField] private GameObject defaultBackModule;

    private readonly Dictionary<EquipmentSlot, GameObject> _equippedItems = new();

    private void Start()
    {
        if (defaultHelmet != null) EquipItem(EquipmentSlot.Head, defaultHelmet);
        if (defaultWeapon != null) EquipItem(EquipmentSlot.RightHand, defaultWeapon);
        if (defaultShoulderModule != null) EquipItem(EquipmentSlot.RightShoulder, defaultShoulderModule);
        if (defaultBackModule != null) EquipItem(EquipmentSlot.Back, defaultBackModule);
    }

    public void EquipItem(EquipmentSlot slot, GameObject itemPrefab)
    {
        UnequipItem(slot);

        if (itemPrefab == null) return;

        Transform targetSocket = GetSocket(slot);
        if (targetSocket == null) return;

        GameObject instance = Instantiate(itemPrefab, targetSocket);
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;

        _equippedItems[slot] = instance;
    }

    public void UnequipItem(EquipmentSlot slot)
    {
        if (_equippedItems.TryGetValue(slot, out GameObject currentItem) && currentItem != null)
        {
            Destroy(currentItem);
        }
        _equippedItems.Remove(slot);
    }

    private Transform GetSocket(EquipmentSlot slot) => slot switch
    {
        EquipmentSlot.Head => headSocket,
        EquipmentSlot.RightHand => rightHandSocket,
        EquipmentSlot.RightShoulder => rightShoulderSocket,
        EquipmentSlot.Back => backSocket,
        _ => null
    };
}
