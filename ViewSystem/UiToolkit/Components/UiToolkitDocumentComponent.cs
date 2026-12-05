namespace UniGame.LeoEcs.ViewSystem.UiToolkit.Components
{
    using System;
    using Leopotam.EcsProto;
    using Proto;
    using UnityEngine.UIElements;

    /// <summary>
    /// Панель UI Toolkit вне системы вьюх, например табличка в мире. Её элементы получают сущности,
    /// как элементы вьюхи, и принадлежат сущности с этим компонентом.
    /// </summary>
#if ENABLE_IL2CPP
    using Unity.IL2CPP.CompilerServices;

    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
#endif
    [Serializable]
    public struct UiToolkitDocumentComponent : IProtoAutoReset<UiToolkitDocumentComponent>
    {
        public UIDocument Document;

        public void SetHandlers(IProtoPool<UiToolkitDocumentComponent> pool) => pool.SetResetHandler(AutoReset);

        public static void AutoReset(ref UiToolkitDocumentComponent component)
        {
            component.Document = null;
        }
    }
}