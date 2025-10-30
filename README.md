# Parrot

## Vue d'Ensemble
Parrot est un service de capture et d'envoi d'événements non applicatifs vers un bus événementiel, intégré à l'écosystème SAM. Il se spécialise dans la capture des notifications Windows en temps réel avec transmission vers le système de gestion événementiel **Nexus**.

## Objectifs
- **Capture temps réel** : Intercepter les notifications Windows dès leur apparition/disparition
- **Transmission fiable** : Envoi sécurisé vers l'écosystème Nexus via AppServiceConnection
- **Architecture robuste** : Récupération automatique après crash, gestion d'erreurs complète
- **Extensibilité** : Base pour futures captures (key logging, surveillance processus)

## Prérequis Système
- **Windows 10** version 10.0.17763.0 minimum (version 1809, octobre 2018)
- **Session utilisateur** active (impossible en Session 0)
- **Permissions utilisateur** : Consentement explicite pour accès aux notifications
- **Package MSIX** : Déploiement via identité d'application

## Architecture
Parrot utilise une **tâche d'arrière-plan UWP in-process** avec approche événementielle :
- **UserNotificationChangedTrigger** : Activation automatique sur changements
- **Algorithme de diffing** : Détection précise des ajouts/suppressions
- **AppServiceConnection** : Communication bidirectionnelle vers Nexus
- **Persistance d'état** : Récupération après redémarrage

## État Actuel
🚧 **Projet en phase de conception** - Aucune implémentation code disponible

### Documentation Complétée
- [ARCHITECTURE.md](ARCHITECTURE.md) - Spécifications techniques détaillées
- [STATUS.md](STATUS.md) - État actuel et prochaines étapes
- [ROADMAP.md](ROADMAP.md) - Plan de développement en 7 phases
- [DECISIONS.md](DECISIONS.md) - Log des décisions architecturales

## Plan de Développement
Le développement suit une approche incrémentale en **7 phases** :

1. **Infrastructure de Base** : Validation API, permissions, logging
2. **Acquisition Notifications** : Lecture et parsing des données
3. **Gestion d'État** : Diffing et persistance
4. **Tâche d'Arrière-Plan** : Intégration événementielle
5. **Communication IPC** : Interface vers Nexus
6. **Intégration** : Orchestration complète
7. **Packaging** : Déploiement MSIX

## Prochaines Étapes
### Phase 1 - Infrastructure de Base
- Créer solution Visual Studio avec projet UWP
- Implémenter `SystemCompatibilityChecker` et `PermissionManager`
- Configurer infrastructure de logging structuré
- Développer suite de tests unitaires (>90% couverture)

## Contraintes Techniques
### Limitations API
- **Pas d'historique** : Accès uniquement aux notifications actuellement visibles
- **Thread UI obligatoire** : Initialisation depuis thread d'interface utilisateur
- **Permissions révocables** : L'utilisateur peut révoquer l'accès à tout moment

### Dépendances Critiques
- **Écosystème Nexus** : Contrat de données et interface de communication
- **API Windows** : UserNotificationListener et tâches d'arrière-plan UWP

## Standards de Qualité
- **Tests unitaires** : Minimum 90% de couverture de code
- **Tests d'intégration** : Validation des flux de bout en bout
- **Performance** : Latence < 100ms pour traitement de notification
- **Fiabilité** : Temps de fonctionnement > 99.9%

## Contrat de Données
Format JSON standardisé pour communication avec Nexus :
```json
{
  "version": "1.0",
  "eventType": "NotificationAdded|NotificationRemoved",
  "notification": {
    "id": 12345,
    "timestampUtc": "2023-10-27T10:00:00Z",
    "appName": "Microsoft Outlook",
    "title": "Mise à jour du projet",
    "body": "Le dernier rapport est maintenant disponible"
  }
}
```

## Documentation Technique
- **[ARCHITECTURE.md](ARCHITECTURE.md)** - Spécifications techniques complètes
- **[STATUS.md](STATUS.md)** - État actuel du projet
- **[ROADMAP.md](ROADMAP.md)** - Planification et priorités
- **[DECISIONS.md](DECISIONS.md)** - Décisions architecturales

---
*Projet de l'écosystème SAM - Service de capture d'événements système*