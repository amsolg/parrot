# ROADMAP - Parrot

## Vue d'Ensemble
Parrot est conçu comme un service de capture d'événements système non applicatifs, intégré à l'écosystème SAM. Le développement suit une approche incrémentale en 7 phases, chacune apportant de la valeur et étant testable indépendamment.

## Vision Long Terme
Créer une plateforme extensible de capture d'événements système capable de :
- Capturer les notifications Windows en temps réel
- Étendre vers le key logging et surveillance de processus
- Transmettre de manière fiable vers l'écosystème Nexus
- Maintenir une architecture robuste et performante

## Phases de Développement

### Phase 1 : Infrastructure de Base et Validation API
**Objectif** : Établir les fondations robustes du système

**Composants Clés** :
- `SystemCompatibilityChecker` : Validation de disponibilité API
- `PermissionManager` : Gestion du cycle de vie des permissions
- `StructuredLogger` : Infrastructure de journalisation
- Suite de tests unitaires complète

**Critères de Succès** :
- Validation API UserNotificationListener fonctionnelle
- Gestion permissions utilisateur robuste
- Logging structuré opérationnel
- Couverture tests > 90%

**Livrables** :
- Solution Visual Studio configurée
- Composants de base implémentés et testés
- Infrastructure de développement établie

### Phase 2 : Acquisition et Parsing des Notifications
**Objectif** : Capacité de lecture et extraction des données de notifications

**Composants Clés** :
- `NotificationListenerWrapper` : Abstraction API native
- `NotificationDataExtractor` : Extraction de données
- `NotificationData` : Modèle de données structuré
- `AppInfoData` : Informations application source

**Critères de Succès** :
- Lecture fiable des notifications Windows
- Extraction complète des métadonnées
- Modèle de données validé
- Gestion d'erreurs robuste

**Livrables** :
- API d'acquisition de notifications
- Modèles de données complets
- Tests de parsing exhaustifs

### Phase 3 : Gestion d'État et Détection des Changements
**Objectif** : Système de diffing pour détecter les changements

**Composants Clés** :
- `NotificationStateManager` : Persistance d'état
- `NotificationDiffer` : Algorithme de comparaison
- `StateRecoveryManager` : Récupération après crash
- `ChangeDetector` : Identification des changements

**Critères de Succès** :
- Détection précise des ajouts/suppressions
- Persistance d'état entre redémarrages
- Récupération automatique après panne
- Performance optimisée pour gros volumes

**Livrables** :
- Système de gestion d'état complet
- Algorithme de diffing optimisé
- Mécanismes de récupération

### Phase 4 : Tâche d'Arrière-Plan UWP
**Objectif** : Intégration avec le système d'événements Windows

**Composants Clés** :
- `BackgroundTaskRegistrar` : Enregistrement de tâches
- `BackgroundActivationHandler` : Gestionnaire d'activation
- `TaskLifecycleManager` : Gestion du cycle de vie
- `DeferralManager` : Gestion des deferrals

**Critères de Succès** :
- Enregistrement automatique de tâche d'arrière-plan
- Activation fiable sur changements de notifications
- Gestion gracieuse des timeouts
- Respect des quotas système

**Livrables** :
- Tâche d'arrière-plan fonctionnelle
- Gestion complète du cycle de vie
- Mécanismes de surveillance

### Phase 5 : Communication Inter-Processus
**Objectif** : Interface de communication vers Nexus

**Composants Clés** :
- `ParrotAppService` : Service de communication
- `MessageHandler` : Traitement des messages
- `EventSerializer` : Sérialisation JSON
- `ConnectionManager` : Gestion des connexions

**Critères de Succès** :
- Communication bidirectionnelle stable
- Sérialisation conforme au contrat Nexus
- Gestion multiple clients simultanés
- Reconnexion automatique

**Livrables** :
- Service de communication complet
- Contrat de données validé
- Interface client robuste

### Phase 6 : Intégration et Orchestration
**Objectif** : Assemblage de tous les composants

**Composants Clés** :
- `ParrotService` : Orchestrateur principal
- `ComponentCoordinator` : Coordination inter-composants
- `ErrorRecoveryManager` : Récupération d'erreurs
- Suite de tests d'intégration

**Critères de Succès** :
- Flux de bout en bout fonctionnel
- Récupération automatique d'erreurs
- Performance validée sous charge
- Tests d'intégration passants

**Livrables** :
- Service principal intégré
- Tests de bout en bout
- Métriques de performance

### Phase 7 : Packaging et Déploiement
**Objectif** : Préparation pour production

**Composants Clés** :
- `Package.appxmanifest` : Configuration MSIX
- Scripts de build automatisés
- Documentation d'installation
- Tests de déploiement

**Critères de Succès** :
- Package MSIX valide et signé
- Installation silencieuse fonctionnelle
- Mise à jour automatique
- Documentation complète

**Livrables** :
- Package de déploiement
- Processus d'installation
- Documentation utilisateur

## Dépendances Critiques

### Dépendances Externes
- **Écosystème Nexus** : Contrat de données et interface de communication
- **Plateforme Windows** : API UserNotificationListener et tâches d'arrière-plan UWP
- **Visual Studio** : Outils de développement UWP et packaging MSIX

### Dépendances Internes
- **Phase 1 → Phase 2** : Infrastructure de base requise pour acquisition
- **Phase 2 → Phase 3** : Modèles de données nécessaires pour gestion d'état
- **Phase 3 → Phase 4** : Gestion d'état requis pour tâche d'arrière-plan
- **Phase 4 → Phase 5** : Tâche d'arrière-plan nécessaire pour communication
- **Phase 5 → Phase 6** : Communication requise pour intégration complète
- **Phase 6 → Phase 7** : Système complet nécessaire pour packaging

## Métriques de Progression

### Indicateurs de Qualité
- **Couverture de tests** : Maintenir > 90% à chaque phase
- **Performance** : Latence < 100ms pour traitement de notification
- **Fiabilité** : Temps de fonctionnement > 99.9%
- **Efficacité énergétique** : Impact minimal sur batterie

### Jalons de Validation
- **Tests unitaires** : 100% des composants testés
- **Tests d'intégration** : Flux complets validés
- **Tests de performance** : Métriques validées sous charge
- **Tests de déploiement** : Installation et mise à jour validées

## Extensions Futures

### Extensibilité Système
Après la phase 7, le système pourra être étendu pour :
- **Key Logging** : Capture des saisies clavier
- **Surveillance Processus** : Monitoring ouverture/fermeture processus
- **Événements Système** : Autres types d'événements Windows

### Intégration Écosystème
- **Analytics** : Métriques d'utilisation et performance
- **Configuration** : Interface de gestion centralisée
- **Monitoring** : Surveillance en temps réel

## Prochaines Actions Immédiates

### Actions Phase 1
1. **Créer solution Visual Studio** avec projet UWP
2. **Implémenter SystemCompatibilityChecker** avec validation API
3. **Développer PermissionManager** pour permissions utilisateur
4. **Configurer infrastructure logging** avec Serilog
5. **Écrire tests unitaires** pour chaque composant

### Préparation Phase 2
1. **Rechercher API UserNotificationListener** en détail
2. **Analyser structure notifications Windows** existantes
3. **Définir modèle de données** final
4. **Préparer environnement test** avec notifications simulées