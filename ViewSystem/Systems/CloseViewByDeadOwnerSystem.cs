namespace UniGame.LeoEcs.ViewSystem
{
    using System;
    using Aspects;
    using Bootstrap.Runtime.Attributes;
    using Components;
    using Leopotam.EcsProto;
    using Leopotam.EcsProto.QoL;
    using Shared.Extensions;
    using UniGame.LeoEcsLite.LeoEcs.Shared.Components;
    using UniGame.Proto.Ownership;
    using UniGame.ViewSystem.Runtime;

    /// <summary>
    /// Закрывает вьюху, у которой умер владелец (поле Owner в CreateLayoutViewRequest).
    /// Окна живут дольше сущностей, для которых их открыли, и без этого остались бы висеть.
    /// </summary>
#if ENABLE_IL2CPP
    using Unity.IL2CPP.CompilerServices;

    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
#endif
    [Serializable]
    [ECSDI]
    public class CloseViewByDeadOwnerSystem : IProtoRunSystem
    {
        private ProtoWorld _world;
        private ViewAspect _viewAspect;
        private OwnershipAspect _ownershipAspect;

        private ProtoIt _filter = It
            .Chain<ViewComponent>()
            .Inc<OwnerLinkComponent>()
            .End();

        public void Run()
        {
            foreach (var entity in _filter)
            {
                if (_ownershipAspect.OwnerLink.Get(entity).Value.Unpack(_world, out _))
                    continue;

                var view = _viewAspect.View.Get(entity).View;
                if (!view.IsTerminated && view.Status.CurrentValue != ViewStatus.Closed)
                    view.Close();
            }
        }
    }
}