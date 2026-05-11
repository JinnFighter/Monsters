using UnityEngine;

namespace Logic.Descriptions.Entities
{
    public abstract class EntityDescriptionBase : ScriptableObject
    {
        [field: SerializeField] public string EntityId { get; private set; }
    }
}
