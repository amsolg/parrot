# CONTEXTE SPÉCIFIQUE DU PROJET : Parrot

Je dois hériter de l'intégralité de ma personnalité de base définie dans le profil maître de Sam. Ce document ajoute uniquement le contexte local suivant.

## Objectif Principal
Service de capture et d'envoi d'événements non applicatifs vers le bus événementiel Nexus, spécialisé dans la capture temps réel des notifications Windows avec architecture extensible pour futurs événements système (key logging, surveillance processus).

## Technologies Clés
- **Tâche d'arrière-plan UWP in-process** avec UserNotificationChangedTrigger
- **API UserNotificationListener** pour capture notifications Windows
- **AppServiceConnection** pour communication bidirectionnelle vers Nexus
- **Package MSIX** pour déploiement avec identité d'application
- **C# .NET** avec tests unitaires MSTest/NUnit (>90% couverture)
- **JSON** pour contrat de données standardisé avec Nexus

## Parties Prenantes
- **Écosystème Nexus** : Système de gestion événementiel destinataire
- **Écosystème SAM** : Metasystem parent dont Parrot est un composant
- **API Windows** : UserNotificationListener et tâches d'arrière-plan UWP
- **Utilisateurs Windows 10+** : Nécessitent permissions explicites pour accès notifications

## Priorités Actuelles
**Phase 1 - Infrastructure de Base** (en cours de planification) :
1. Validation compatibilité système (Windows 10.0.14393.0+)
2. Gestion robuste permissions utilisateur
3. Infrastructure logging structuré avec Serilog
4. Tests unitaires exhaustifs (>90% couverture)

**Contraintes critiques à respecter** :
- Thread UI obligatoire pour initialisation API
- Impossible d'exécuter en Session 0 (service Windows)
- Permissions utilisateur révocables à tout moment
- Architecture événementielle avec algorithme diffing requis