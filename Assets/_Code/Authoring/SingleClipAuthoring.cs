using Latios.Authoring;
using Latios.Kinemation;
using Latios.Kinemation.Authoring;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace _Code
{
    public class SingleClipAuthoring : MonoBehaviour
    {
        [SerializeField] AnimationClip clip;


        [TemporaryBakingType]
        struct SingleClipSmartBakeItem : ISmartBakeItem<SingleClipAuthoring>
        {
            SmartBlobberHandle<SkeletonClipSetBlob> m_blob;

            public bool Bake(SingleClipAuthoring authoring, IBaker baker)
            {
                if (!authoring.clip) return false;

                baker.AddComponent<SingleClip>(baker.GetEntity(TransformUsageFlags.Dynamic));
                var clips = new NativeArray<SkeletonClipConfig>(1, Allocator.Temp);
                clips[0] = new SkeletonClipConfig
                {
                    clip     = authoring.clip,
                    settings = SkeletonClipCompressionSettings.kDefaultSettings
                };

                m_blob = baker.RequestCreateBlobAsset(baker.GetComponent<Animator>(), clips);

                return true;
            }

            public void PostProcessBlobRequests(EntityManager entityManager, Entity entity)
            {
                entityManager.SetComponentData(entity, new SingleClip
                {
                    Blob = m_blob.Resolve(entityManager)
                });
            }
        }

        class SingleClipBaker : SmartBaker<SingleClipAuthoring, SingleClipSmartBakeItem> { }
    }
    
    public struct SingleClip : IComponentData
    {
        public BlobAssetReference<SkeletonClipSetBlob> Blob;
    }
}