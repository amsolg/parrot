using System;
using System.Threading.Tasks;
using Windows.ApplicationModel.Core;
using Windows.Foundation.Metadata;
using Windows.UI.Notifications.Management;
using Serilog;

namespace Parrot.Core.Infrastructure
{
    /// <summary>
    /// Valide la compatibilité du système avec les API Windows requises par Parrot
    /// </summary>
    public class SystemCompatibilityChecker
    {
        private readonly ILogger _logger;

        public SystemCompatibilityChecker(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Vérifie la compatibilité complète du système
        /// </summary>
        /// <returns>Résultat de compatibilité avec détails</returns>
        public async Task<SystemCompatibilityResult> CheckCompatibilityAsync()
        {
            _logger.Information("Démarrage de la vérification de compatibilité système");

            var result = new SystemCompatibilityResult();

            // Vérification de la version Windows
            result.WindowsVersionSupported = CheckWindowsVersion();

            // Vérification de la disponibilité de l'API UserNotificationListener
            result.UserNotificationListenerAvailable = CheckUserNotificationListenerAPI();

            // Vérification des tâches d'arrière-plan UWP
            result.BackgroundTasksSupported = CheckBackgroundTaskSupport();

            // Vérification des permissions (nécessite thread UI)
            if (CoreApplication.MainView.CoreWindow.Dispatcher.HasThreadAccess)
            {
                result.PermissionsAccessible = await CheckPermissionAccessAsync();
            }
            else
            {
                _logger.Warning("Vérification des permissions ignorée - pas dans le thread UI");
                result.PermissionsAccessible = null;
            }

            result.IsFullyCompatible = result.WindowsVersionSupported &&
                                     result.UserNotificationListenerAvailable &&
                                     result.BackgroundTasksSupported;

            _logger.Information("Vérification de compatibilité terminée: {IsCompatible}", result.IsFullyCompatible);

            return result;
        }

        /// <summary>
        /// Vérifie que la version Windows est suffisante (10.0.14393.0+)
        /// </summary>
        private bool CheckWindowsVersion()
        {
            try
            {
                var version = Environment.OSVersion.Version;
                var isSupported = version.Major >= 10 && version.Build >= 14393;

                _logger.Information("Version Windows: {Version}, Supportée: {IsSupported}",
                                  version, isSupported);

                return isSupported;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Erreur lors de la vérification de la version Windows");
                return false;
            }
        }

        /// <summary>
        /// Vérifie la disponibilité de l'API UserNotificationListener
        /// </summary>
        private bool CheckUserNotificationListenerAPI()
        {
            try
            {
                var isAvailable = ApiInformation.IsTypePresent("Windows.UI.Notifications.Management.UserNotificationListener");

                _logger.Information("API UserNotificationListener disponible: {IsAvailable}", isAvailable);

                return isAvailable;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Erreur lors de la vérification de l'API UserNotificationListener");
                return false;
            }
        }

        /// <summary>
        /// Vérifie le support des tâches d'arrière-plan UWP
        /// </summary>
        private bool CheckBackgroundTaskSupport()
        {
            try
            {
                var isSupported = ApiInformation.IsTypePresent("Windows.ApplicationModel.Background.BackgroundTaskBuilder");

                _logger.Information("Support des tâches d'arrière-plan: {IsSupported}", isSupported);

                return isSupported;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Erreur lors de la vérification du support des tâches d'arrière-plan");
                return false;
            }
        }

        /// <summary>
        /// Teste l'accès aux permissions (DOIT être appelé depuis le thread UI)
        /// </summary>
        private async Task<bool> CheckPermissionAccessAsync()
        {
            try
            {
                // Test d'accès à l'API sans demander les permissions
                var listener = UserNotificationListener.Current;

                _logger.Information("Accès à l'API de permissions: Succès");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Erreur lors de l'accès à l'API de permissions");
                return false;
            }
        }
    }

    /// <summary>
    /// Résultat de la vérification de compatibilité système
    /// </summary>
    public class SystemCompatibilityResult
    {
        /// <summary>
        /// Version Windows supportée (10.0.14393.0+)
        /// </summary>
        public bool WindowsVersionSupported { get; set; }

        /// <summary>
        /// API UserNotificationListener disponible
        /// </summary>
        public bool UserNotificationListenerAvailable { get; set; }

        /// <summary>
        /// Support des tâches d'arrière-plan UWP
        /// </summary>
        public bool BackgroundTasksSupported { get; set; }

        /// <summary>
        /// Accès aux permissions possible (null si non testé)
        /// </summary>
        public bool? PermissionsAccessible { get; set; }

        /// <summary>
        /// Système entièrement compatible
        /// </summary>
        public bool IsFullyCompatible { get; set; }

        /// <summary>
        /// Rapport détaillé de compatibilité
        /// </summary>
        public string GetDetailedReport()
        {
            var report = "=== RAPPORT DE COMPATIBILITÉ PARROT ===\n\n";

            report += $"Windows 10.0.14393.0+ : {(WindowsVersionSupported ? "✓ SUPPORTÉ" : "✗ NON SUPPORTÉ")}\n";
            report += $"API UserNotificationListener : {(UserNotificationListenerAvailable ? "✓ DISPONIBLE" : "✗ INDISPONIBLE")}\n";
            report += $"Tâches d'arrière-plan UWP : {(BackgroundTasksSupported ? "✓ SUPPORTÉ" : "✗ NON SUPPORTÉ")}\n";

            if (PermissionsAccessible.HasValue)
            {
                report += $"Accès permissions : {(PermissionsAccessible.Value ? "✓ ACCESSIBLE" : "✗ INACCESSIBLE")}\n";
            }
            else
            {
                report += "Accès permissions : ? NON TESTÉ (pas dans thread UI)\n";
            }

            report += $"\nSTATUT GLOBAL : {(IsFullyCompatible ? "✓ COMPATIBLE" : "✗ INCOMPATIBLE")}\n";

            if (!IsFullyCompatible)
            {
                report += "\nACTIONS REQUISES :\n";
                if (!WindowsVersionSupported)
                    report += "- Mettre à jour vers Windows 10 version 1607 (build 14393) ou plus récente\n";
                if (!UserNotificationListenerAvailable)
                    report += "- Vérifier que les fonctionnalités Windows sont à jour\n";
                if (!BackgroundTasksSupported)
                    report += "- Vérifier le support UWP sur le système\n";
            }

            return report;
        }
    }
}