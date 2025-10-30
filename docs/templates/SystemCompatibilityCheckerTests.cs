using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Serilog;
using Parrot.Core.Infrastructure;

namespace Parrot.Tests.Infrastructure
{
    [TestClass]
    public class SystemCompatibilityCheckerTests
    {
        private Mock<ILogger> _mockLogger;
        private SystemCompatibilityChecker _checker;

        [TestInitialize]
        public void Setup()
        {
            _mockLogger = new Mock<ILogger>();
            _checker = new SystemCompatibilityChecker(_mockLogger.Object);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _mockLogger = null;
            _checker = null;
        }

        [TestMethod]
        public void Constructor_WithNullLogger_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new SystemCompatibilityChecker(null));
        }

        [TestMethod]
        public async Task CheckCompatibilityAsync_ValidSystem_ReturnsCompatibleResult()
        {
            // Act
            var result = await _checker.CheckCompatibilityAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.WindowsVersionSupported);
            Assert.IsTrue(result.UserNotificationListenerAvailable);
            Assert.IsTrue(result.BackgroundTasksSupported);

            // Vérification que le logging a été effectué
            _mockLogger.Verify(
                x => x.Information(It.Is<string>(s => s.Contains("Démarrage de la vérification")), It.IsAny<object[]>()),
                Times.Once);
        }

        [TestMethod]
        public async Task CheckCompatibilityAsync_ValidatesWindowsVersion()
        {
            // Act
            var result = await _checker.CheckCompatibilityAsync();

            // Assert
            Assert.IsNotNull(result);

            // Sur un système Windows 10+, devrait être supporté
            Assert.IsTrue(result.WindowsVersionSupported);

            // Vérification du logging de la version
            _mockLogger.Verify(
                x => x.Information(It.Is<string>(s => s.Contains("Version Windows")), It.IsAny<object[]>()),
                Times.Once);
        }

        [TestMethod]
        public async Task CheckCompatibilityAsync_ValidatesUserNotificationListenerAPI()
        {
            // Act
            var result = await _checker.CheckCompatibilityAsync();

            // Assert
            Assert.IsNotNull(result);

            // Sur Windows 10+ avec API disponible
            Assert.IsTrue(result.UserNotificationListenerAvailable);

            // Vérification du logging de l'API
            _mockLogger.Verify(
                x => x.Information(It.Is<string>(s => s.Contains("API UserNotificationListener")), It.IsAny<object[]>()),
                Times.Once);
        }

        [TestMethod]
        public async Task CheckCompatibilityAsync_ValidatesBackgroundTaskSupport()
        {
            // Act
            var result = await _checker.CheckCompatibilityAsync();

            // Assert
            Assert.IsNotNull(result);

            // Sur une plateforme UWP compatible
            Assert.IsTrue(result.BackgroundTasksSupported);

            // Vérification du logging du support
            _mockLogger.Verify(
                x => x.Information(It.Is<string>(s => s.Contains("Support des tâches d'arrière-plan")), It.IsAny<object[]>()),
                Times.Once);
        }

        [TestMethod]
        public async Task CheckCompatibilityAsync_LogsCompletionStatus()
        {
            // Act
            var result = await _checker.CheckCompatibilityAsync();

            // Assert
            _mockLogger.Verify(
                x => x.Information(It.Is<string>(s => s.Contains("Vérification de compatibilité terminée")), It.IsAny<object[]>()),
                Times.Once);
        }

        [TestMethod]
        public async Task CheckCompatibilityAsync_SetsIsFullyCompatibleCorrectly()
        {
            // Act
            var result = await _checker.CheckCompatibilityAsync();

            // Assert
            var expectedCompatibility = result.WindowsVersionSupported &&
                                      result.UserNotificationListenerAvailable &&
                                      result.BackgroundTasksSupported;

            Assert.AreEqual(expectedCompatibility, result.IsFullyCompatible);
        }
    }

    [TestClass]
    public class SystemCompatibilityResultTests
    {
        [TestMethod]
        public void GetDetailedReport_FullyCompatibleSystem_ReturnsSuccessReport()
        {
            // Arrange
            var result = new SystemCompatibilityResult
            {
                WindowsVersionSupported = true,
                UserNotificationListenerAvailable = true,
                BackgroundTasksSupported = true,
                PermissionsAccessible = true,
                IsFullyCompatible = true
            };

            // Act
            var report = result.GetDetailedReport();

            // Assert
            Assert.IsNotNull(report);
            Assert.IsTrue(report.Contains("✓ SUPPORTÉ"));
            Assert.IsTrue(report.Contains("✓ DISPONIBLE"));
            Assert.IsTrue(report.Contains("✓ COMPATIBLE"));
            Assert.IsFalse(report.Contains("ACTIONS REQUISES"));
        }

        [TestMethod]
        public void GetDetailedReport_IncompatibleSystem_ReturnsFailureReport()
        {
            // Arrange
            var result = new SystemCompatibilityResult
            {
                WindowsVersionSupported = false,
                UserNotificationListenerAvailable = false,
                BackgroundTasksSupported = true,
                PermissionsAccessible = null,
                IsFullyCompatible = false
            };

            // Act
            var report = result.GetDetailedReport();

            // Assert
            Assert.IsNotNull(report);
            Assert.IsTrue(report.Contains("✗ NON SUPPORTÉ"));
            Assert.IsTrue(report.Contains("✗ INDISPONIBLE"));
            Assert.IsTrue(report.Contains("✗ INCOMPATIBLE"));
            Assert.IsTrue(report.Contains("ACTIONS REQUISES"));
            Assert.IsTrue(report.Contains("Mettre à jour vers Windows 10"));
        }

        [TestMethod]
        public void GetDetailedReport_UntestedPermissions_ShowsUntestedStatus()
        {
            // Arrange
            var result = new SystemCompatibilityResult
            {
                WindowsVersionSupported = true,
                UserNotificationListenerAvailable = true,
                BackgroundTasksSupported = true,
                PermissionsAccessible = null,
                IsFullyCompatible = true
            };

            // Act
            var report = result.GetDetailedReport();

            // Assert
            Assert.IsTrue(report.Contains("? NON TESTÉ"));
            Assert.IsTrue(report.Contains("pas dans thread UI"));
        }

        [TestMethod]
        public void GetDetailedReport_PartiallyCompatible_ShowsRelevantActions()
        {
            // Arrange
            var result = new SystemCompatibilityResult
            {
                WindowsVersionSupported = true,
                UserNotificationListenerAvailable = false,
                BackgroundTasksSupported = false,
                PermissionsAccessible = true,
                IsFullyCompatible = false
            };

            // Act
            var report = result.GetDetailedReport();

            // Assert
            Assert.IsTrue(report.Contains("ACTIONS REQUISES"));
            Assert.IsTrue(report.Contains("Vérifier que les fonctionnalités Windows"));
            Assert.IsTrue(report.Contains("Vérifier le support UWP"));
            Assert.IsFalse(report.Contains("Mettre à jour vers Windows 10"));
        }
    }
}