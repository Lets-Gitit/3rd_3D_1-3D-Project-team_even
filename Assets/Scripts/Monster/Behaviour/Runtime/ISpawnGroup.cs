using HybridShooter.Core.Data.Defs;
using UnityEngine;

namespace HybridShooter.Monster.Behaviour
{
    // 같은 Wave·StartDelay의 Crowd 행마다 독립된 묶음을 반환한다.
    public interface ISpawnGroupFactory
    {
        ISpawnGroup Create(WaveDef wave, WaveSpawnerDef spawner);
    }

    public interface ISpawnGroup
    {
        // Factory.Spawn 직후, 완료 통지보다 먼저 동기 호출된다.
        void Assign(GameObject monster);
        // 예약 소진 또는 취소. 개체 사망/반환을 의미하지 않는다.
        void Complete();
    }
}
