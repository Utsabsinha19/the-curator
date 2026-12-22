using System.Collections;
using NUnit.Framework;
using TheQuietCurator.Core.State;
using TheQuietCurator.Perception;
using UnityEngine;
using UnityEngine.TestTools;

namespace TheQuietCurator.Tests.PlayMode
{
    public sealed class PerceptionPlayModeTests
    {
        [UnityTest]
        public IEnumerator ForceModeInstant_ReachesExactEndpoints()
        {
            var go = new GameObject("PerceptionManagerTest");
            var manager = go.AddComponent<PerceptionManager>();

            yield return null;

            manager.ForceMode(PerceptionMode.AICurated, instant: true);
            Assert.AreEqual(1f, manager.BlendValue, 0.0001f);
            Assert.IsTrue(manager.IsLocked);

            manager.ForceMode(PerceptionMode.RawReality, instant: true);
            Assert.AreEqual(0f, manager.BlendValue, 0.0001f);

            manager.ReleaseLock();
            Assert.IsFalse(manager.IsLocked);

            // PER-04 / PER-05: Narrative lock rejects player toggle; unlock restores input
            manager.ForceMode(PerceptionMode.AICurated, instant: true);
            manager.RequestPlayerToggle();
            Assert.AreEqual(PerceptionMode.AICurated, manager.TargetMode);

            manager.ReleaseLock();
            manager.RequestPlayerToggle();
            Assert.AreEqual(PerceptionMode.RawReality, manager.TargetMode);

            Object.Destroy(go);
        }
    }
}
