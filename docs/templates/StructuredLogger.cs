using System;
using System.IO;
using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace Parrot.Core.Infrastructure
{
    /// <summary>
    /// Configuration centralisée du logging structuré pour Parrot
    /// </summary>
    public static class StructuredLogger
    {
        private static Logger _logger;
        private static readonly object _lock = new object();

        /// <summary>
        /// Configure et initialise le logger Serilog pour Parrot
        /// </summary>
        /// <param name="logLevel">Niveau de log minimum</param>
        /// <param name="logDirectory">Répertoire des fichiers de log (optionnel)</param>
        /// <returns>Instance du logger configuré</returns>
        public static ILogger Initialize(LogEventLevel logLevel = LogEventLevel.Information, string logDirectory = null)
        {
            lock (_lock)
            {
                if (_logger != null)
                {
                    return _logger;
                }

                var logDir = logDirectory ?? Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Parrot", "Logs");

                Directory.CreateDirectory(logDir);

                var logConfiguration = new LoggerConfiguration()
                    .MinimumLevel.Is(logLevel)
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .MinimumLevel.Override("System", LogEventLevel.Warning)
                    .Enrich.WithProperty("Application", "Parrot")
                    .Enrich.WithProperty("Version", GetApplicationVersion())
                    .Enrich.WithThreadId()
                    .Enrich.WithProcessId()
                    .WriteTo.Console(
                        outputTemplate: "[{Timestamp:HH:mm:ss.fff} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
                    .WriteTo.File(
                        path: Path.Combine(logDir, "parrot-.log"),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 30,
                        fileSizeLimitBytes: 10 * 1024 * 1024, // 10 MB
                        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj} {Properties:j}{NewLine}{Exception}")
                    .WriteTo.File(
                        path: Path.Combine(logDir, "parrot-errors-.log"),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 90,
                        restrictedToMinimumLevel: LogEventLevel.Warning,
                        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj} {Properties:j}{NewLine}{Exception}");

                // Ajout du sink ETW pour intégration Windows si disponible
                try
                {
                    logConfiguration = logConfiguration.WriteTo.EventLog(
                        source: "Parrot",
                        logName: "Application",
                        restrictedToMinimumLevel: LogEventLevel.Warning);
                }
                catch (Exception)
                {
                    // ETW non disponible, on continue sans
                }

                _logger = logConfiguration.CreateLogger();

                // Configuration du logger global Serilog
                Log.Logger = _logger;

                _logger.Information("StructuredLogger initialisé avec succès");
                _logger.Information("Niveau de log: {LogLevel}", logLevel);
                _logger.Information("Répertoire des logs: {LogDirectory}", logDir);

                return _logger;
            }
        }

        /// <summary>
        /// Obtient le logger configuré (doit être initialisé d'abord)
        /// </summary>
        public static ILogger GetLogger()
        {
            if (_logger == null)
            {
                throw new InvalidOperationException("StructuredLogger n'a pas été initialisé. Appelez Initialize() d'abord.");
            }

            return _logger;
        }

        /// <summary>
        /// Crée un logger contextuel pour une classe spécifique
        /// </summary>
        /// <typeparam name="T">Type de la classe</typeparam>
        /// <returns>Logger avec contexte</returns>
        public static ILogger ForContext<T>()
        {
            return GetLogger().ForContext<T>();
        }

        /// <summary>
        /// Crée un logger contextuel pour un contexte donné
        /// </summary>
        /// <param name="context">Nom du contexte</param>
        /// <returns>Logger avec contexte</returns>
        public static ILogger ForContext(string context)
        {
            return GetLogger().ForContext("SourceContext", context);
        }

        /// <summary>
        /// Ferme et libère les ressources du logger
        /// </summary>
        public static void Shutdown()
        {
            lock (_lock)
            {
                _logger?.Information("Arrêt du StructuredLogger");
                _logger?.Dispose();
                _logger = null;
                Log.CloseAndFlush();
            }
        }

        /// <summary>
        /// Configure le logging pour les tâches d'arrière-plan
        /// (configuration simplifiée pour éviter les problèmes de permissions)
        /// </summary>
        /// <returns>Logger configuré pour tâche d'arrière-plan</returns>
        public static ILogger InitializeForBackgroundTask()
        {
            lock (_lock)
            {
                var backgroundLogger = new LoggerConfiguration()
                    .MinimumLevel.Information()
                    .Enrich.WithProperty("Application", "Parrot.BackgroundTask")
                    .Enrich.WithProperty("Version", GetApplicationVersion())
                    .Enrich.WithThreadId()
                    .WriteTo.Debug()
                    .CreateLogger();

                // Pour les tâches d'arrière-plan, on utilise principalement le debug output
                // car l'accès au système de fichiers peut être limité

                backgroundLogger.Information("Logger pour tâche d'arrière-plan initialisé");

                return backgroundLogger;
            }
        }

        /// <summary>
        /// Log une métrique de performance
        /// </summary>
        /// <param name="logger">Instance du logger</param>
        /// <param name="operation">Nom de l'opération</param>
        /// <param name="duration">Durée en millisecondes</param>
        /// <param name="success">Succès de l'opération</param>
        public static void LogPerformanceMetric(this ILogger logger, string operation, long duration, bool success = true)
        {
            logger.Information("Performance {Operation}: {Duration}ms, Success: {Success}",
                             operation, duration, success);
        }

        /// <summary>
        /// Log un événement métier avec contexte
        /// </summary>
        /// <param name="logger">Instance du logger</param>
        /// <param name="eventType">Type d'événement</param>
        /// <param name="message">Message</param>
        /// <param name="properties">Propriétés additionnelles</param>
        public static void LogBusinessEvent(this ILogger logger, string eventType, string message, object properties = null)
        {
            if (properties != null)
            {
                logger.Information("BusinessEvent {EventType}: {Message} {@Properties}",
                                 eventType, message, properties);
            }
            else
            {
                logger.Information("BusinessEvent {EventType}: {Message}",
                                 eventType, message);
            }
        }

        /// <summary>
        /// Obtient la version de l'application
        /// </summary>
        private static string GetApplicationVersion()
        {
            try
            {
                var assembly = System.Reflection.Assembly.GetExecutingAssembly();
                var version = assembly.GetName().Version;
                return version?.ToString() ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }
    }

    /// <summary>
    /// Extensions utilitaires pour le logging
    /// </summary>
    public static class LoggerExtensions
    {
        /// <summary>
        /// Log le début d'une opération
        /// </summary>
        public static IDisposable BeginOperation(this ILogger logger, string operationName)
        {
            return new OperationScope(logger, operationName);
        }

        /// <summary>
        /// Scope d'opération avec timing automatique
        /// </summary>
        private class OperationScope : IDisposable
        {
            private readonly ILogger _logger;
            private readonly string _operationName;
            private readonly DateTime _startTime;

            public OperationScope(ILogger logger, string operationName)
            {
                _logger = logger;
                _operationName = operationName;
                _startTime = DateTime.UtcNow;

                _logger.Information("Début opération: {Operation}", _operationName);
            }

            public void Dispose()
            {
                var duration = DateTime.UtcNow - _startTime;
                _logger.Information("Fin opération: {Operation}, Durée: {Duration}ms",
                                  _operationName, duration.TotalMilliseconds);
            }
        }
    }
}