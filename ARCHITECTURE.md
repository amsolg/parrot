# ARCHITECTURE - Parrot

## Vue d'Ensemble du Projet

Parrot est un service de capture et d'envoi d'événements non applicatifs vers un bus événementiel, en respectant un contrat de données avec le système de gestion événementiel **Nexus**.

### Portée Complète du Projet
Parrot vise à intercepter et capturer divers types d'événements système non applicatifs :
- **Notifications Windows** (priorité initiale)
- **Key logging** (surveillance des saisies clavier)
- **Gestion des processus** (ouverture/fermeture de processus Windows)
- **Autres événements système** (extensibilité future)

### Objectif Initial
La première phase se concentre exclusivement sur la **capture des notifications Windows**, établissant l'architecture de base qui servira de fondation pour les fonctionnalités futures.

## Architecture Cible

### Composants Principaux
- **Service d'écoute** : Tâche d'arrière-plan UWP pour capturer les notifications Windows
- **Interface de communication** : App Service Connection pour transmettre les événements vers Nexus
- **Contrat de données** : Format JSON standardisé pour les événements

## API Fondamentale : UserNotificationListener

### Contraintes Critiques
- **Prérequis système** : Windows 10 version 10.0.17763.0 minimum (version 1809, octobre 2018)
- **Permission utilisateur** : Consentement explicite requis via `RequestAccessAsync()`
- **Thread UI obligatoire** : L'initialisation doit s'effectuer depuis un thread d'interface utilisateur
- **Session utilisateur** : Impossible d'exécuter en Session 0 (service Windows traditionnel)

### Vérification de compatibilité
```csharp
if (ApiInformation.IsTypePresent("Windows.UI.Notifications.Management.UserNotificationListener"))
{
    // API supportée
}
else
{
    // Système non compatible
}
```

## Architecture Recommandée

### Choix Technique : Tâche d'Arrière-Plan UWP In-Process
**Justification** :
- Accès natif aux API WinRT
- Résolution native des contraintes de session utilisateur
- Gestion événementielle optimale via `UserNotificationChangedTrigger`
- Efficacité énergétique maximale

### Rejet des Alternatives
- **Service Windows traditionnel** : Isolation Session 0 incompatible
- **Worker Service .NET** : Complexité architecturale inutile pour les mêmes contraintes

## Approche Événementielle vs Polling

### Choix : Approche Événementielle
**Avantages** :
- Efficacité énergétique optimale (pas de cycles CPU inutiles)
- Latence quasi-nulle
- Logique simplifiée
- Alignement avec la conception de la plateforme Windows

### Mécanisme
- Déclencheur : `UserNotificationChangedTrigger`
- Type de notification : `NotificationKinds.Toast`
- Activation automatique par l'OS lors de changements

## Pipeline d'Implémentation

### Étape 1 : Configuration et Permissions
1. **Application hôte minimale** (UWP/WinUI3/WPF empaquetée MSIX)
2. **Demande de permissions** :
   - `UserNotificationListener.Current.RequestAccessAsync()`
   - `BackgroundExecutionManager.RequestAccessAsync()`
3. **Déclaration dans manifeste** : Capacité "User Notification Listener"

### Étape 2 : Enregistrement de la Tâche
```csharp
var builder = new BackgroundTaskBuilder();
builder.Name = "NotificationListenerTask";
builder.SetTrigger(new UserNotificationChangedTrigger(NotificationKinds.Toast));
// Mode in-process : TaskEntryPoint laissé vide
var task = builder.Register();
```

### Étape 3 : Logique Principale (OnBackgroundActivated)
```csharp
protected override void OnBackgroundActivated(BackgroundActivatedEventArgs args)
{
    var deferral = args.TaskInstance.GetDeferral();
    try
    {
        // Logique de traitement des notifications
        await ProcessNotificationChanges();
    }
    finally
    {
        deferral.Complete();
    }
}
```

### Étape 4 : Gestion d'État et Diffing
Le `UserNotificationChangedTrigger` est "aveugle" - il signale un changement sans préciser lequel.

**Logique requise** :
1. **État initial** : Snapshot complet via `GetNotificationsAsync()`
2. **Lors du déclenchement** : Nouveau snapshot complet
3. **Comparaison** : Diff entre ancien et nouvel état
4. **Identification** : Notifications ajoutées/supprimées
5. **Transmission** : Envoi des changements au système aval
6. **Mise à jour** : Sauvegarde du nouvel état

## Communication Inter-Processus

### Mécanisme : AppServiceConnection
**Justification** :
- Canal bidirectionnel fiable
- Interopérabilité UWP ↔ Win32
- Gestion automatique du cycle de vie
- Support des données structurées (ValueSet)

### Configuration
1. **Déclaration manifeste** : Extension `windows.appService`
2. **Hébergement** : Dans la même tâche d'arrière-plan
3. **Gestion multi-déclencheurs** : UserNotificationChanged + AppServiceTrigger

## Contrat de Données

### Format JSON Standardisé
```json
{
  "version": "1.0",
  "eventType": "NotificationAdded|NotificationRemoved",
  "notification": {
    "id": 12345,
    "timestampUtc": "2023-10-27T10:00:00Z",
    "appName": "Microsoft Outlook",
    "title": "Mise à jour du projet",
    "body": "Le dernier rapport est maintenant disponible",
    "appLogoBase64": "iVBORw0KGgoAAAANSUhEUgAA..."
  }
}
```

## Exigences de Production

### Résilience
- **Gestion d'erreurs** : Try-catch sur tous les appels API
- **Reconnexion automatique** : Stratégie exponential backoff
- **Idempotence** : Gestion des doublons potentiels

### Performance
- **Travail minimal** : Logique d'arrière-plan optimisée
- **Respect des quotas** : CPU et mémoire limités par l'OS
- **Arrêt gracieux** : Respect du CancellationToken

### Persistance d'État
- **Stockage local** : `ApplicationData.Current.LocalFolder`
- **Survie aux redémarrages** : État persisté sur disque
- **Récupération** : Chargement de l'état au démarrage

### Observabilité
- **Journalisation structurée** : Serilog/NLog recommandé
- **Événements clés** :
  - Démarrage/arrêt du service
  - Changements de permissions
  - État des connexions IPC
  - Exceptions capturées

## Déploiement

### Package MSIX Obligatoire
- **Identité d'application** : Requise pour les tâches d'arrière-plan UWP
- **Manifeste** : `Package.appxmanifest` avec déclarations de service
- **Pipeline moderne** : Installation via Windows Package Manager

### Fichiers Critiques
- `Package.appxmanifest` : Déclarations de capacités et services
- Application hôte : Point d'entrée pour les permissions
- Tâche d'arrière-plan : Logique de capture et transmission

## Limitations Connues

### Pas d'Historique
- **Accès limité** : Notifications actuellement visibles uniquement
- **Pas de récupération** : Notifications supprimées perdues définitivement
- **Architecture temps réel** : Conçu pour un flux éphémère

### Dépendances Système
- **Windows 10+** : API non disponible sur versions antérieures
- **Session utilisateur** : Impossible d'exécuter en mode service système
- **Permissions utilisateur** : Révocables à tout moment

## Extensibilité Future

### Architecture Modulaire
L'architecture basée sur les tâches d'arrière-plan UWP peut être étendue pour supporter d'autres types d'événements système :

#### Key Logging
- Utilisation d'un hook clavier bas niveau (SetWindowsHookEx)
- Nécessitera un service Win32 traditionnel ou un processus privilégié
- Contraintes de sécurité et permissions élevées

#### Surveillance des Processus
- API WMI (Win32_ProcessStartTrace, Win32_ProcessStopTrace)
- EventLog monitoring pour les événements de processus
- Integration possible avec ETW (Event Tracing for Windows)

#### Points d'Extension
- Interface commune pour tous les types d'événements
- Factory pattern pour l'instanciation des gestionnaires d'événements
- Configuration centralisée des types d'événements actifs

## Stratégie de Tests

### Environnement de Tests
- **Framework** : MSTest ou NUnit pour tests unitaires
- **Mocking** : Moq pour les dépendances externes
- **Simulation** : Tests avec notifications Windows simulées
- **CI/CD** : Intégration continue avec validation automatique

### Couverture de Code
- **Objectif** : Minimum 90% de couverture de code
- **Outils** : Coverlet pour la mesure de couverture
- **Exclusions** : Code de plateforme et bindings Windows

### Tests de Régression
- Suite complète de tests automatisés
- Validation sur multiples versions de Windows
- Tests de performance et de mémoire