using Latios;
using Latios.Kinemation;
using Latios.Transforms;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

namespace _Code.Systems
{
    public partial struct SingleClipAnimationSystem : ISystem
    {
        EntityQuery m_query;

        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            m_query = state.Fluent()
                .WithAspect<TransformAspect>()
                .With<BoneIndex, BoneOwningSkeletonReference>()
                .Build();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            state.Dependency = new ExposedJob
            {
                ClipLookup = SystemAPI.GetComponentLookup<SingleClip>(true),
                Et         = (float)SystemAPI.Time.ElapsedTime
            }.ScheduleParallel(m_query, state.Dependency);
        }

        [BurstCompile]
        partial struct ExposedJob : IJobEntity
        {
            [ReadOnly] public ComponentLookup<SingleClip> ClipLookup;
            public            float                       Et;

            void Execute(TransformAspect transform, in BoneIndex boneIndex, in BoneOwningSkeletonReference skeletonRef)
            {
                if (boneIndex.index <= 0 || !ClipLookup.HasComponent(skeletonRef.skeletonRoot))
                    return;

                ref var clip = ref ClipLookup[skeletonRef.skeletonRoot].Blob.Value.clips[0];
                var clipTime = clip.LoopToClipTime(Et);

                transform.localTransformQvvs = clip.SampleBone(boneIndex.index, clipTime);
            }
        }
    }
}