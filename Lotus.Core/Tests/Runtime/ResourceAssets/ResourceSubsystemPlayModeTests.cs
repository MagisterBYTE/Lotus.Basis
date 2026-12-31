#if UNITY_6000_0_OR_NEWER
using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lotus.Core.ResourceAssets
{
    /// <summary>
    /// PlayMode юнит-тесты для подсистемы ресурсов (CResourceId и XResourcesDispatcher)
    /// </summary>
    [TestFixture]
    public class ResourceSubsystemPlayModeTests
    {
        private Texture2D _testTexture;
        private Material _testMaterial;

        [SetUp]
        public void SetUp()
        {
            _testTexture = new Texture2D(4, 4)
            {
                name = "LotusPlayMode_TestTexture_Alpha"
            };

            var shader = Shader.Find("Hidden/InternalErrorShader") ?? Shader.Find("Standard");
            _testMaterial = new Material(shader)
            {
                name = "LotusPlayMode_TestMaterial_Beta"
            };
        }

        [TearDown]
        public void TearDown()
        {
            if (_testTexture != null)
            {
                UnityEngine.Object.DestroyImmediate(_testTexture);
                _testTexture = null;
            }

            if (_testMaterial != null)
            {
                UnityEngine.Object.DestroyImmediate(_testMaterial);
                _testMaterial = null;
            }
        }

        #region CResourceId Tests
        [Test]
        public void CResourceId_DefaultConstructor_InitializesWithEntityIdNone()
        {
            var resourceId = new CResourceId();

            Assert.That(resourceId.ID, Is.EqualTo(EntityId.None));
            Assert.That(resourceId.Name, Is.Empty);
            Assert.That(resourceId.Path, Is.Empty);
            Assert.That(resourceId.Index, Is.Zero);
            Assert.That(resourceId.Creation, Is.EqualTo(TResourceCreation.Internal));
            Assert.That(resourceId.IsValid, Is.False);
        }

        [Test]
        public void CResourceId_FromUnityObject_CapturesEntityIdAndName()
        {
            var resourceId = new CResourceId(_testTexture, "Textures/Test", TResourceCreation.Temp, 2);

            Assert.That(resourceId.ID, Is.EqualTo(_testTexture.GetEntityId()));
            Assert.That(resourceId.Name, Is.EqualTo(_testTexture.name));
            Assert.That(resourceId.Path, Is.EqualTo("Textures/Test"));
            Assert.That(resourceId.SourceName, Is.EqualTo("Textures/Test"));
            Assert.That(resourceId.Index, Is.EqualTo(2));
            Assert.That(resourceId.Creation, Is.EqualTo(TResourceCreation.Temp));
            Assert.That(resourceId.IsValid, Is.True);
            Assert.That(resourceId.ToString(), Is.EqualTo("Textures/Test"));
        }

        [Test]
        public void CResourceId_EqualityAndComparison_WorkCorrectly()
        {
            var id1 = new CResourceId(_testTexture, "Path/A", TResourceCreation.Internal, 0);
            var id2 = new CResourceId(_testTexture, "Path/A", TResourceCreation.Internal, 0);
            var id3 = new CResourceId(_testMaterial, "Path/B", TResourceCreation.Internal, 1);

            Assert.That(id1, Is.EqualTo(id2));
            Assert.That(id1 == id2, Is.True);
            Assert.That(id1 != id3, Is.True);
            Assert.That(id1.GetHashCode(), Is.EqualTo(id2.GetHashCode()));
            Assert.That(id1.CompareTo(id2), Is.Zero);
            Assert.That(id1.CompareTo(null), Is.GreaterThan(0));
            Assert.That(id1.CompareTo(id3), Is.Not.Zero);
        }
        #endregion

        #region XResourcesDispatcher Tests
        [Test]
        public void Find_ByEntityId_ReturnsCorrectObject()
        {
            var entityId = _testTexture.GetEntityId();

            var found = XResourcesDispatcher.Find<Texture2D>(entityId);

            Assert.That(found, Is.Not.Null);
            Assert.That(found, Is.SameAs(_testTexture));
        }

        [Test]
        public void Find_ByEntityIdWithWrongType_ReturnsNull()
        {
            var entityId = _testTexture.GetEntityId();

            var found = XResourcesDispatcher.Find<Material>(entityId);

            Assert.That(found, Is.Null);
        }

        [Test]
        public void Find_ByEntityIdNone_ReturnsNull()
        {
            var found = XResourcesDispatcher.Find<Texture2D>(EntityId.None);

            Assert.That(found, Is.Null);
        }

        [Test]
        public void Find_ByEntityIdAndName_ReturnsMatchingResource()
        {
            var entityId = _testTexture.GetEntityId();

            var foundExact = XResourcesDispatcher.Find<Texture2D>(entityId, "LotusPlayMode_TestTexture_Alpha");
            var foundFallbackByName = XResourcesDispatcher.Find<Texture2D>(EntityId.None, "LotusPlayMode_TestTexture_Alpha");

            Assert.That(foundExact, Is.SameAs(_testTexture));
            Assert.That(foundFallbackByName, Is.SameAs(_testTexture));
        }

        [Test]
        public void Find_ByName_ReturnsLoadedResource()
        {
            var found = XResourcesDispatcher.Find<Material>("LotusPlayMode_TestMaterial_Beta");

            Assert.That(found, Is.Not.Null);
            Assert.That(found, Is.SameAs(_testMaterial));
        }

        [Test]
        public void Find_ByEmptyOrNonExistentName_ReturnsNull()
        {
            Assert.That(XResourcesDispatcher.Find<Texture2D>(string.Empty), Is.Null);
            Assert.That(XResourcesDispatcher.Find<Texture2D>("NonExistent_Resource_XYZ_999"), Is.Null);
        }

        [Test]
        public void FindMatch_ByPartialName_CaseInsensitiveAndSensitive()
        {
            var foundIgnoreCase = XResourcesDispatcher.FindMatch<Texture2D>("testtexture_alpha", StringComparison.OrdinalIgnoreCase);
            var notFoundOrdinal = XResourcesDispatcher.FindMatch<Texture2D>("testtexture_alpha", StringComparison.Ordinal);

            Assert.That(foundIgnoreCase, Is.SameAs(_testTexture));
            Assert.That(notFoundOrdinal, Is.Null);
        }

        [UnityTest]
        public IEnumerator OnSceneUnload_UnloadsUnreferencedRuntimeAssets()
        {
            var orphanTexture = new Texture2D(2, 2)
            {
                name = "LotusPlayMode_OrphanTexture_ToUnload"
            };
            var orphanId = orphanTexture.GetEntityId();

            Assert.That(XResourcesDispatcher.Find<Texture2D>(orphanId), Is.SameAs(orphanTexture));

            // Разрываем ссылку на локальную переменную и вызываем очистку ресурсов
            orphanTexture = null;

            var unloadOperation = XResourcesDispatcher.OnSceneUnload("TestScene");
            Assert.That(unloadOperation, Is.Not.Null);

            yield return unloadOperation;

            // В PlayMode после UnloadUnusedAssets объект без ссылок должен быть выгружен
            var afterUnload = XResourcesDispatcher.Find<Texture2D>(orphanId);
            Assert.That(afterUnload, Is.Null);
        }
        #endregion
    }
}
#endif
