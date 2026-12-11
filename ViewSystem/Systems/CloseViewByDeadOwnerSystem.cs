namespace UniGame.LeoEcs.ViewSystem
{
    using System;
    using Aspects;
    using Bootstrap.Runtime.Attributes;
    using Components;
    using Game.Ecs.Core.Components;
    using Leopotam.EcsProto;
    using Leopotam.EcsProto.QoL;
    using Shared.Extensions;
    using UniGame.Proto.Ownership;
    using UniGame.ViewSystem.Runtime;

    /// <summary>
    /// Закрывает окно, когда умирает тот, для кого его открыли (Owner в CreateLayoutViewRequest).
    /// Само окно живёт дольше и без этой системы так и висело бы на экране.
    /// Обычно сущность окна умирает вместе с владельцем, ведь она его ребёнок.
    /// Поэтому закрываем и окно, чья сущность помечена к смерти, пока её ещё не удалили.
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

        private ProtoIt _dyingFilter = It
            .Chain<ViewComponent>()
            .Inc<PrepareToDeathComponent>()
            .End();

        public void Run()
        {
            foreach (var entity in _dyingFilter)
                Close(entity);
            foreach (var entity in _filter)
            {
                if (_ownershipAspect.OwnerLink.Get(entity).Value.Unpack(_world, out _))
                    continue;

                Close(entity);
            }
        }

        private void Close(ProtoEntity entity)
        {
            var view = _viewAspect.View.Get(entity).View;
            if (!view.IsTerminated && view.Status.CurrentValue != ViewStatus.Closed)
                view.Close();
        }
    }
}