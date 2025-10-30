using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Serilog;
using Serilog.Events;
using Parrot.Core.Infrastructure;

namespace Parrot.Tests.Infrastructure
{
    [TestClass]
    public class StructuredLoggerTests
    {
        private string _testLogDirectory;

        [TestInitialize]
        public void Setup()
        {
            // Créer un répertoire temporaire pour les tests
            _testLogDirectory = Path.Combine(Path.GetTempPath(), "ParrotTests", Guid.NewGuid().ToString());
            Directory.CreateDirectory(_testLogDirectory);

            // S'assurer que le logger est réinitialisé avant chaque test
            StructuredLogger.Shutdown();
        }

        [TestCleanup]
        public void Cleanup()
        {
            StructuredLogger.Shutdown();

            // Nettoyer le répertoire de test
            if (Directory.Exists(_testLogDirectory))
            {
                try
                {
                    Directory.Delete(_testLogDirectory, true);
                }
                catch
                {
                    // Ignorer les erreurs de nettoyage
                }
            }
        }

        [TestMethod]
        public void Initialize_WithDefaultParameters_ReturnsConfiguredLogger()
        {
            // Act
            var logger = StructuredLogger.Initialize();

            // Assert
            Assert.IsNotNull(logger);
            Assert.IsInstanceOfType(logger, typeof(ILogger));
        }

        [TestMethod]
        public void Initialize_WithCustomLogLevel_ConfiguresCorrectly()
        {
            // Act
            var logger = StructuredLogger.Initialize(LogEventLevel.Debug);

            // Assert
            Assert.IsNotNull(logger);

            // Vérifier que le logger peut enregistrer des messages de debug
            Assert.DoesNotThrowException(() => logger.Debug("Test debug message"));
        }

        [TestMethod]
        public void Initialize_WithCustomDirectory_CreatesDirectory()
        {
            // Act
            var logger = StructuredLogger.Initialize(LogEventLevel.Information, _testLogDirectory);

            // Assert
            Assert.IsNotNull(logger);
            Assert.IsTrue(Directory.Exists(_testLogDirectory));
        }

        [TestMethod]
        public void Initialize_CalledMultipleTimes_ReturnsSameInstance()
        {
            // Act
            var logger1 = StructuredLogger.Initialize();
            var logger2 = StructuredLogger.Initialize();

            // Assert
            Assert.AreSame(logger1, logger2);
        }

        [TestMethod]
        public void GetLogger_AfterInitialization_ReturnsLogger()
        {
            // Arrange
            StructuredLogger.Initialize();

            // Act
            var logger = StructuredLogger.GetLogger();

            // Assert
            Assert.IsNotNull(logger);
        }

        [TestMethod]
        public void GetLogger_BeforeInitialization_ThrowsInvalidOperationException()
        {
            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => StructuredLogger.GetLogger());
        }

        [TestMethod]
        public void ForContext_Generic_ReturnsContextualLogger()
        {
            // Arrange
            StructuredLogger.Initialize();

            // Act
            var contextLogger = StructuredLogger.ForContext<StructuredLoggerTests>();

            // Assert
            Assert.IsNotNull(contextLogger);
            Assert.IsInstanceOfType(contextLogger, typeof(ILogger));
        }

        [TestMethod]
        public void ForContext_String_ReturnsContextualLogger()
        {
            // Arrange
            StructuredLogger.Initialize();

            // Act
            var contextLogger = StructuredLogger.ForContext("TestContext");

            // Assert
            Assert.IsNotNull(contextLogger);
            Assert.IsInstanceOfType(contextLogger, typeof(ILogger));
        }

        [TestMethod]
        public void InitializeForBackgroundTask_ReturnsConfiguredLogger()
        {
            // Act
            var logger = StructuredLogger.InitializeForBackgroundTask();

            // Assert
            Assert.IsNotNull(logger);
            Assert.IsInstanceOfType(logger, typeof(ILogger));
        }

        [TestMethod]
        public void LogPerformanceMetric_WithValidParameters_DoesNotThrow()
        {
            // Arrange
            var logger = StructuredLogger.Initialize();

            // Act & Assert
            Assert.DoesNotThrowException(() => logger.LogPerformanceMetric("TestOperation", 150));
            Assert.DoesNotThrowException(() => logger.LogPerformanceMetric("TestOperation", 250, false));
        }

        [TestMethod]
        public void LogBusinessEvent_WithMessageOnly_DoesNotThrow()
        {
            // Arrange
            var logger = StructuredLogger.Initialize();

            // Act & Assert
            Assert.DoesNotThrowException(() => logger.LogBusinessEvent("TestEvent", "Test message"));
        }

        [TestMethod]
        public void LogBusinessEvent_WithProperties_DoesNotThrow()
        {
            // Arrange
            var logger = StructuredLogger.Initialize();
            var properties = new { UserId = 123, Action = "TestAction" };

            // Act & Assert
            Assert.DoesNotThrowException(() => logger.LogBusinessEvent("TestEvent", "Test message", properties));
        }

        [TestMethod]
        public void BeginOperation_ReturnsDisposableScope()
        {
            // Arrange
            var logger = StructuredLogger.Initialize();

            // Act
            using var scope = logger.BeginOperation("TestOperation");

            // Assert
            Assert.IsNotNull(scope);
            Assert.IsInstanceOfType(scope, typeof(IDisposable));
        }

        [TestMethod]
        public void BeginOperation_WhenDisposed_DoesNotThrow()
        {
            // Arrange
            var logger = StructuredLogger.Initialize();

            // Act & Assert
            Assert.DoesNotThrowException(() =>
            {
                using (logger.BeginOperation("TestOperation"))
                {
                    // Simuler une opération
                    System.Threading.Thread.Sleep(10);
                }
            });
        }

        [TestMethod]
        public void Shutdown_AfterInitialization_DoesNotThrow()
        {
            // Arrange
            StructuredLogger.Initialize();

            // Act & Assert
            Assert.DoesNotThrowException(() => StructuredLogger.Shutdown());
        }

        [TestMethod]
        public void Shutdown_CalledMultipleTimes_DoesNotThrow()
        {
            // Arrange
            StructuredLogger.Initialize();

            // Act & Assert
            Assert.DoesNotThrowException(() =>
            {
                StructuredLogger.Shutdown();
                StructuredLogger.Shutdown();
            });
        }

        [TestMethod]
        public void Initialize_CreatesLogFiles_InSpecifiedDirectory()
        {
            // Act
            StructuredLogger.Initialize(LogEventLevel.Information, _testLogDirectory);

            // Log quelque chose pour déclencher la création des fichiers
            var logger = StructuredLogger.GetLogger();
            logger.Information("Test log message");

            // Force le flush des logs
            StructuredLogger.Shutdown();

            // Assert
            var logFiles = Directory.GetFiles(_testLogDirectory, "parrot-*.log");
            Assert.IsTrue(logFiles.Length > 0, "Aucun fichier de log créé");
        }
    }

    [TestClass]
    public class LoggerExtensionsIntegrationTests
    {
        [TestInitialize]
        public void Setup()
        {
            StructuredLogger.Shutdown();
        }

        [TestCleanup]
        public void Cleanup()
        {
            StructuredLogger.Shutdown();
        }

        [TestMethod]
        public void PerformanceMetricLogging_IntegrationTest()
        {
            // Arrange
            var logger = StructuredLogger.Initialize();

            // Act - Simuler une opération avec mesure de performance
            var startTime = DateTime.UtcNow;
            System.Threading.Thread.Sleep(50); // Simuler du travail
            var duration = (DateTime.UtcNow - startTime).TotalMilliseconds;

            // Assert
            Assert.DoesNotThrowException(() => logger.LogPerformanceMetric("IntegrationTest", (long)duration, true));
        }

        [TestMethod]
        public void BusinessEventLogging_IntegrationTest()
        {
            // Arrange
            var logger = StructuredLogger.Initialize();
            var eventData = new
            {
                UserId = 12345,
                Action = "NotificationProcessed",
                Timestamp = DateTime.UtcNow,
                Success = true
            };

            // Act & Assert
            Assert.DoesNotThrowException(() => logger.LogBusinessEvent("NotificationEvent", "Notification traitée avec succès", eventData));
        }

        [TestMethod]
        public void OperationScope_IntegrationTest()
        {
            // Arrange
            var logger = StructuredLogger.Initialize();

            // Act & Assert - Simuler une opération complète avec scope
            Assert.DoesNotThrowException(() =>
            {
                using (logger.BeginOperation("CompleteNotificationProcessing"))
                {
                    logger.Information("Démarrage du traitement");
                    System.Threading.Thread.Sleep(25); // Simuler du travail
                    logger.LogPerformanceMetric("SubOperation", 10);
                    logger.Information("Traitement terminé");
                }
            });
        }

        [TestMethod]
        public void ContextualLogging_IntegrationTest()
        {
            // Arrange
            StructuredLogger.Initialize();

            // Act
            var contextLogger = StructuredLogger.ForContext<LoggerExtensionsIntegrationTests>();

            // Assert
            Assert.DoesNotThrowException(() =>
            {
                contextLogger.Information("Message depuis contexte de classe");
                contextLogger.LogBusinessEvent("TestEvent", "Test depuis contexte", new { TestProperty = "TestValue" });
            });
        }
    }
}