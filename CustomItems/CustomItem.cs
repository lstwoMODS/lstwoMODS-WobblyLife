using UnityEngine;

namespace CustomItems
{
    [CreateAssetMenu(fileName ="New Custom Item", menuName ="lstwoMods/Create New Custom Item")]
    public class CustomItem : ScriptableObject
    {
        [Header("Basic Information")]
        public string itemName;

        public string itemDescription;

        public Sprite itemSprite;

        [Header("Extra Properties")]
        [InspectorName("Spawn at (Custom spawn position) instead of in front of player")]
        public bool spawnAtPos = false;

        [InspectorName("Custom spawn position")]
        [Tooltip("The name displayed on the custom items page")]
        public Vector3 customSpawnPos = Vector3.zero;

        [Header("Prefab (MUST HAVE HAWKNETWORKBEHAVIOUR COMPONENT ON ROOT)")]
        public GameObject prefab;
    }
}
