using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Serilog;
using Parrot.Core.Infrastructure;

namespace Parrot.Tests.Infrastructure
{
    [TestClass]
    public class PermissionManagerTests
    {
        private Mock<ILogger> _mockLogger;
        private PermissionManager _permissionManager;

        [TestInitialize]
        public void Setup()
        {
            _mockLogger = new Mock<ILogger>();
            _permissionManager = new PermissionManager(_mockLogger.Object);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _mockLogger = null;
            _permissionManager = null;
        }

        [TestMethod]
        public void Constructor_WithNullLogger_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => new PermissionManager(null));
        }

        [TestMethod]
        public async Task RequestAllPermissionsAsync_LogsStartAndCompletion()
        {
            // Act
            var result = await _permissionManager.RequestAllPermissionsAsync();

            // Assert
            Assert.IsNotNull(result);

            _mockLogger.Verify(
                x => x.Information(It.Is<string>(s => s.Contains("Démarrage de la demande de permissions")), It.IsAny<object[]>()),
                Times.Once);

            _mockLogger.Verify(
                x => x.Information(It.Is<string>(s => s.Contains("Demande de permissions terminée")), It.IsAny<object[]>()),
                Times.Once);
        }

        [TestMethod]
        public async Task CheckCurrentPermissionsAsync_LogsVerification()
        {
            // Act
            var result = await _permissionManager.CheckCurrentPermissionsAsync();

            // Assert
            Assert.IsNotNull(result);

            _mockLogger.Verify(
                x => x.Information(It.Is<string>(s => s.Contains("Vérification du statut actuel")), It.IsAny<object[]>()),
                Times.Once);
        }

        [TestMethod]
        public void GetPermissionInstructions_AllPermissionsGranted_ReturnsNoActionMessage()
        {
            // Arrange
            var result = new PermissionResult
            {
                NotificationPermission = PermissionStatus.Granted,
                BackgroundTaskPermission = PermissionStatus.Granted,
                AllPermissionsGranted = true
            };

            // Act
            var instructions = _permissionManager.GetPermissionInstructions(result);

            // Assert
            Assert.IsTrue(instructions.Contains("Toutes les permissions sont accordées"));
            Assert.IsTrue(instructions.Contains("Aucune action nécessaire"));
        }

        [TestMethod]
        public void GetPermissionInstructions_NotificationPermissionDenied_ReturnsNotificationInstructions()
        {
            // Arrange
            var result = new PermissionResult
            {
                NotificationPermission = PermissionStatus.Denied,
                BackgroundTaskPermission = PermissionStatus.Granted,
                AllPermissionsGranted = false
            };

            // Act
            var instructions = _permissionManager.GetPermissionInstructions(result);

            // Assert
            Assert.IsTrue(instructions.Contains("PERMISSION NOTIFICATIONS"));
            Assert.IsTrue(instructions.Contains("Paramètres Windows"));
            Assert.IsTrue(instructions.Contains("Confidentialité et sécurité"));
            Assert.IsTrue(instructions.Contains("Notifications"));
        }

        [TestMethod]
        public void GetPermissionInstructions_BackgroundTaskPermissionDenied_ReturnsBackgroundTaskInstructions()
        {
            // Arrange
            var result = new PermissionResult
            {
                NotificationPermission = PermissionStatus.Granted,
                BackgroundTaskPermission = PermissionStatus.Denied,
                AllPermissionsGranted = false
            };

            // Act
            var instructions = _permissionManager.GetPermissionInstructions(result);

            // Assert
            Assert.IsTrue(instructions.Contains("PERMISSION TÂCHES D'ARRIÈRE-PLAN"));
            Assert.IsTrue(instructions.Contains("Applications d'arrière-plan"));
            Assert.IsTrue(instructions.Contains("Autoriser l'exécution en arrière-plan"));
            Assert.IsTrue(instructions.Contains("Optimiser pour l'autonomie de la batterie"));
        }

        [TestMethod]
        public void GetPermissionInstructions_BothPermissionsDenied_ReturnsBothInstructions()
        {
            // Arrange
            var result = new PermissionResult
            {
                NotificationPermission = PermissionStatus.Denied,
                BackgroundTaskPermission = PermissionStatus.Denied,
                AllPermissionsGranted = false
            };

            // Act
            var instructions = _permissionManager.GetPermissionInstructions(result);

            // Assert
            Assert.IsTrue(instructions.Contains("PERMISSION NOTIFICATIONS"));
            Assert.IsTrue(instructions.Contains("PERMISSION TÂCHES D'ARRIÈRE-PLAN"));
            Assert.IsTrue(instructions.Contains("redémarrer l'application"));
        }
    }

    [TestClass]
    public class PermissionResultTests
    {
        [TestMethod]
        public void GetDetailedReport_AllPermissionsGranted_ReturnsSuccessReport()
        {
            // Arrange
            var result = new PermissionResult
            {
                NotificationPermission = PermissionStatus.Granted,
                BackgroundTaskPermission = PermissionStatus.Granted,
                AllPermissionsGranted = true
            };

            // Act
            var report = result.GetDetailedReport();

            // Assert
            Assert.IsNotNull(report);
            Assert.IsTrue(report.Contains("✓ ACCORDÉE"));
            Assert.IsTrue(report.Contains("✓ TOUTES ACCORDÉES"));
            Assert.IsTrue(report.Contains("RAPPORT DES PERMISSIONS PARROT"));
        }

        [TestMethod]
        public void GetDetailedReport_PermissionsDenied_ReturnsFailureReport()
        {
            // Arrange
            var result = new PermissionResult
            {
                NotificationPermission = PermissionStatus.Denied,
                BackgroundTaskPermission = PermissionStatus.Denied,
                AllPermissionsGranted = false
            };

            // Act
            var report = result.GetDetailedReport();

            // Assert
            Assert.IsNotNull(report);
            Assert.IsTrue(report.Contains("✗ REFUSÉE"));
            Assert.IsTrue(report.Contains("✗ PERMISSIONS MANQUANTES"));
        }

        [TestMethod]
        public void GetDetailedReport_MixedPermissions_ShowsCorrectStatus()
        {
            // Arrange
            var result = new PermissionResult
            {
                NotificationPermission = PermissionStatus.Granted,
                BackgroundTaskPermission = PermissionStatus.NotRequested,
                AllPermissionsGranted = false
            };

            // Act
            var report = result.GetDetailedReport();

            // Assert
            Assert.IsTrue(report.Contains("✓ ACCORDÉE"));
            Assert.IsTrue(report.Contains("? NON DEMANDÉE"));
            Assert.IsTrue(report.Contains("✗ PERMISSIONS MANQUANTES"));
        }

        [TestMethod]
        public void GetDetailedReport_ErrorStatus_ShowsErrorDisplay()
        {
            // Arrange
            var result = new PermissionResult
            {
                NotificationPermission = PermissionStatus.Error,
                BackgroundTaskPermission = PermissionStatus.Granted,
                AllPermissionsGranted = false
            };

            // Act
            var report = result.GetDetailedReport();

            // Assert
            Assert.IsTrue(report.Contains("⚠ ERREUR"));
            Assert.IsTrue(report.Contains("✓ ACCORDÉE"));
        }

        [TestMethod]
        public void DefaultValues_ShouldBeNotRequested()
        {
            // Arrange & Act
            var result = new PermissionResult();

            // Assert
            Assert.AreEqual(PermissionStatus.NotRequested, result.NotificationPermission);
            Assert.AreEqual(PermissionStatus.NotRequested, result.BackgroundTaskPermission);
            Assert.IsFalse(result.AllPermissionsGranted);
        }
    }

    [TestClass]
    public class PermissionStatusTests
    {
        [TestMethod]
        public void PermissionStatus_HasExpectedValues()
        {
            // Assert
            Assert.IsTrue(Enum.IsDefined(typeof(PermissionStatus), PermissionStatus.NotRequested));
            Assert.IsTrue(Enum.IsDefined(typeof(PermissionStatus), PermissionStatus.Granted));
            Assert.IsTrue(Enum.IsDefined(typeof(PermissionStatus), PermissionStatus.Denied));
            Assert.IsTrue(Enum.IsDefined(typeof(PermissionStatus), PermissionStatus.Error));
        }

        [TestMethod]
        public void PermissionStatus_EnumValues_AreInExpectedOrder()
        {
            // Assert
            Assert.AreEqual(0, (int)PermissionStatus.NotRequested);
            Assert.AreEqual(1, (int)PermissionStatus.Granted);
            Assert.AreEqual(2, (int)PermissionStatus.Denied);
            Assert.AreEqual(3, (int)PermissionStatus.Error);
        }
    }
}