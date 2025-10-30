using System;
using System.Threading.Tasks;
using Windows.ApplicationModel.Background;
using Windows.UI.Notifications.Management;
using Serilog;

namespace Parrot.Core.Infrastructure
{
    /// <summary>
    /// Gestionnaire des permissions utilisateur pour l'accès aux notifications Windows
    /// </summary>
    public class PermissionManager
    {
        private readonly ILogger _logger;

        public PermissionManager(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Vérifie et demande toutes les permissions nécessaires
        /// </summary>
        /// <returns>Résultat des permissions avec détails</returns>
        public async Task<PermissionResult> RequestAllPermissionsAsync()
        {
            _logger.Information("Démarrage de la demande de permissions");

            var result = new PermissionResult();

            // Vérification des permissions notifications
            result.NotificationPermission = await RequestNotificationPermissionAsync();

            // Vérification des permissions tâches d'arrière-plan
            result.BackgroundTaskPermission = await RequestBackgroundTaskPermissionAsync();

            result.AllPermissionsGranted = result.NotificationPermission == PermissionStatus.Granted &&
                                         result.BackgroundTaskPermission == PermissionStatus.Granted;

            _logger.Information("Demande de permissions terminée. Toutes accordées: {AllGranted}",
                              result.AllPermissionsGranted);

            return result;
        }

        /// <summary>
        /// Vérifie le statut actuel des permissions sans les demander
        /// </summary>
        /// <returns>Statut actuel des permissions</returns>
        public async Task<PermissionResult> CheckCurrentPermissionsAsync()
        {
            _logger.Information("Vérification du statut actuel des permissions");

            var result = new PermissionResult();

            // Vérification permission notifications
            try
            {
                var accessStatus = UserNotificationListener.Current.AccessStatus;
                result.NotificationPermission = ConvertToPermissionStatus(accessStatus);

                _logger.Information("Permission notifications: {Status}", result.NotificationPermission);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Erreur lors de la vérification des permissions notifications");
                result.NotificationPermission = PermissionStatus.Error;
            }

            // Vérification permission tâches d'arrière-plan
            try
            {
                var backgroundAccessStatus = await BackgroundExecutionManager.RequestAccessAsync();
                result.BackgroundTaskPermission = ConvertToPermissionStatus(backgroundAccessStatus);

                _logger.Information("Permission tâches d'arrière-plan: {Status}", result.BackgroundTaskPermission);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Erreur lors de la vérification des permissions tâches d'arrière-plan");
                result.BackgroundTaskPermission = PermissionStatus.Error;
            }

            result.AllPermissionsGranted = result.NotificationPermission == PermissionStatus.Granted &&
                                         result.BackgroundTaskPermission == PermissionStatus.Granted;

            return result;
        }

        /// <summary>
        /// Demande la permission d'accès aux notifications utilisateur
        /// DOIT être appelé depuis le thread UI
        /// </summary>
        private async Task<PermissionStatus> RequestNotificationPermissionAsync()
        {
            try
            {
                _logger.Information("Demande de permission d'accès aux notifications");

                var accessStatus = await UserNotificationListener.Current.RequestAccessAsync();
                var status = ConvertToPermissionStatus(accessStatus);

                _logger.Information("Résultat permission notifications: {Status} ({RawStatus})",
                                  status, accessStatus);

                return status;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Erreur lors de la demande de permission notifications");
                return PermissionStatus.Error;
            }
        }

        /// <summary>
        /// Demande la permission pour les tâches d'arrière-plan
        /// </summary>
        private async Task<PermissionStatus> RequestBackgroundTaskPermissionAsync()
        {
            try
            {
                _logger.Information("Demande de permission pour tâches d'arrière-plan");

                var accessStatus = await BackgroundExecutionManager.RequestAccessAsync();
                var status = ConvertToPermissionStatus(accessStatus);

                _logger.Information("Résultat permission tâches d'arrière-plan: {Status} ({RawStatus})",
                                  status, accessStatus);

                return status;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Erreur lors de la demande de permission tâches d'arrière-plan");
                return PermissionStatus.Error;
            }
        }

        /// <summary>
        /// Convertit UserNotificationListenerAccessStatus vers PermissionStatus
        /// </summary>
        private PermissionStatus ConvertToPermissionStatus(UserNotificationListenerAccessStatus accessStatus)
        {
            return accessStatus switch
            {
                UserNotificationListenerAccessStatus.Allowed => PermissionStatus.Granted,
                UserNotificationListenerAccessStatus.Denied => PermissionStatus.Denied,
                UserNotificationListenerAccessStatus.Unspecified => PermissionStatus.NotRequested,
                _ => PermissionStatus.Error
            };
        }

        /// <summary>
        /// Convertit BackgroundAccessStatus vers PermissionStatus
        /// </summary>
        private PermissionStatus ConvertToPermissionStatus(BackgroundAccessStatus accessStatus)
        {
            return accessStatus switch
            {
                BackgroundAccessStatus.AllowedSubjectToSystemPolicy => PermissionStatus.Granted,
                BackgroundAccessStatus.AllowedMayUseActiveRealTimeConnectivity => PermissionStatus.Granted,
                BackgroundAccessStatus.AllowedWithAlwaysOnRealTimeConnectivity => PermissionStatus.Granted,
                BackgroundAccessStatus.DeniedByUser => PermissionStatus.Denied,
                BackgroundAccessStatus.DeniedBySystemPolicy => PermissionStatus.Denied,
                BackgroundAccessStatus.Unspecified => PermissionStatus.NotRequested,
                _ => PermissionStatus.Error
            };
        }

        /// <summary>
        /// Fournit des instructions à l'utilisateur pour accorder manuellement les permissions
        /// </summary>
        public string GetPermissionInstructions(PermissionResult result)
        {
            if (result.AllPermissionsGranted)
                return "Toutes les permissions sont accordées. Aucune action nécessaire.";

            var instructions = "INSTRUCTIONS POUR ACCORDER LES PERMISSIONS :\n\n";

            if (result.NotificationPermission != PermissionStatus.Granted)
            {
                instructions += "PERMISSION NOTIFICATIONS :\n";
                instructions += "1. Ouvrir Paramètres Windows > Confidentialité et sécurité\n";
                instructions += "2. Cliquer sur 'Notifications' dans la section 'Autorisations d'application'\n";
                instructions += "3. Activer 'Autoriser les applications à accéder aux notifications'\n";
                instructions += "4. Localiser 'Parrot' dans la liste et activer l'accès\n\n";
            }

            if (result.BackgroundTaskPermission != PermissionStatus.Granted)
            {
                instructions += "PERMISSION TÂCHES D'ARRIÈRE-PLAN :\n";
                instructions += "1. Ouvrir Paramètres Windows > Applications\n";
                instructions += "2. Cliquer sur 'Applications d'arrière-plan'\n";
                instructions += "3. Localiser 'Parrot' et activer 'Autoriser l'exécution en arrière-plan'\n";
                instructions += "4. S'assurer que 'Optimiser pour l'autonomie de la batterie' est désactivé\n\n";
            }

            instructions += "Après avoir modifié les paramètres, redémarrer l'application.";

            return instructions;
        }
    }

    /// <summary>
    /// Statut d'une permission
    /// </summary>
    public enum PermissionStatus
    {
        /// <summary>Permission non encore demandée</summary>
        NotRequested,

        /// <summary>Permission accordée</summary>
        Granted,

        /// <summary>Permission refusée par l'utilisateur</summary>
        Denied,

        /// <summary>Erreur lors de la vérification</summary>
        Error
    }

    /// <summary>
    /// Résultat de la vérification/demande de permissions
    /// </summary>
    public class PermissionResult
    {
        /// <summary>
        /// Statut de la permission d'accès aux notifications
        /// </summary>
        public PermissionStatus NotificationPermission { get; set; } = PermissionStatus.NotRequested;

        /// <summary>
        /// Statut de la permission pour les tâches d'arrière-plan
        /// </summary>
        public PermissionStatus BackgroundTaskPermission { get; set; } = PermissionStatus.NotRequested;

        /// <summary>
        /// Toutes les permissions nécessaires sont accordées
        /// </summary>
        public bool AllPermissionsGranted { get; set; }

        /// <summary>
        /// Rapport détaillé des permissions
        /// </summary>
        public string GetDetailedReport()
        {
            var report = "=== RAPPORT DES PERMISSIONS PARROT ===\n\n";

            report += $"Permission Notifications : {GetStatusDisplay(NotificationPermission)}\n";
            report += $"Permission Tâches d'Arrière-Plan : {GetStatusDisplay(BackgroundTaskPermission)}\n";

            report += $"\nSTATUT GLOBAL : {(AllPermissionsGranted ? "✓ TOUTES ACCORDÉES" : "✗ PERMISSIONS MANQUANTES")}\n";

            return report;
        }

        private string GetStatusDisplay(PermissionStatus status)
        {
            return status switch
            {
                PermissionStatus.Granted => "✓ ACCORDÉE",
                PermissionStatus.Denied => "✗ REFUSÉE",
                PermissionStatus.NotRequested => "? NON DEMANDÉE",
                PermissionStatus.Error => "⚠ ERREUR",
                _ => "? INCONNU"
            };
        }
    }
}