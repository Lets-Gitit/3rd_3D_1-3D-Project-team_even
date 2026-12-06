using System;
using HybridShooter.Core.Data.Defs;
using HybridShooter.Monster.Movement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HybridShooter.Monster.Behaviour
{
    internal sealed class CrowdSpawnGroupFactory : ISpawnGroupFactory
    {
        private readonly CrowdController template;
        public CrowdSpawnGroupFactory(CrowdController template) => this.template = template;

        public ISpawnGroup Create(WaveDef wave, WaveSpawnerDef spawner)
        {
            if (template == null)
                throw new InvalidOperationException($"웨이브 {wave.Id} 스포너 {spawner.Id}: Crowd 패턴인데 CrowdController 템플릿이 없다 (MonsterWaveDirector 의 Crowd Controller Template 을 연결해야 한다)");
            CrowdController crowd = Object.Instantiate(template);
            crowd.name = $"Crowd (웨이브 {wave.Id}, {spawner.StartDelay}초)";
            return new CrowdSpawnGroup(crowd);
        }
    }

    internal sealed class CrowdSpawnGroup : ISpawnGroup
    {
        public CrowdController Crowd { get; }
        public CrowdSpawnGroup(CrowdController crowd) => Crowd = crowd;
        public void Assign(GameObject monster) => monster.GetComponent<MonsterMovement>().JoinCrowd(Crowd);
        public void Complete() => Crowd.MarkSpawnFinished();
    }
}
