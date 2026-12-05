namespace UniGame.LeoEcs.ViewSystem.UiToolkit.Converters
{
    using System;
    using Components;
    using Converter.Runtime;
    using Leopotam.EcsProto;
    using Shared.Extensions;
    using UnityEngine;
    using UnityEngine.UIElements;

    /// <summary>
    /// Регистрирует элементы панели UI Toolkit на сущности этого объекта, так же как элементы вьюхи.
    /// Нужен для панелей вне системы вьюх, например табличек в мире. Элементы принадлежат сущности объекта
    /// и умирают вместе с ней.
    /// </summary>
#if ENABLE_IL2CPP
    using Unity.IL2CPP.CompilerServices;

    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
#endif
    [Serializable]
    public class UiToolkitDocumentConverter : GameObjectConverter
    {
        [SerializeField]
        private UIDocument document;

        protected override void OnApply(GameObject target, ProtoWorld world, ProtoEntity entity)
        {
            if (document == null)
            {
                Debug.LogError($"[ViewSystem] {target.name}: no UIDocument");
                return;
            }

            ref var component = ref world.GetOrAddComponent<UiToolkitDocumentComponent>(entity);
            component.Document = document;
        }
    }
}