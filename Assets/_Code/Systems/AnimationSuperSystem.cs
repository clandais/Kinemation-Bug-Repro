using Latios;
using Latios.Transforms.Systems;
using Unity.Entities;

namespace _Code.Systems
{
    [UpdateBefore(typeof(TransformSuperSystem))]
    public partial class AnimationSuperSystem : RootSuperSystem
    {
        protected override void CreateSystems()
        {
            GetOrCreateAndAddUnmanagedSystem<SingleClipAnimationSystem>();
        }
    }
}