# SmartNova TechTest

Extrait ciblé d'une application de paie marocaine (.NET 10) : salarié et bulletin (ports, adaptateur EF Core) et envoi du bulletin par e-mail (port, adaptateur Mailjet).
Les choix et leurs limites sont expliqués dans [DECISIONS_TECHNIQUES.md](DECISIONS_TECHNIQUES.md).

## Lancer les tests

```powershell
dotnet test SmartNova.TechTest.slnx
```

Aucun service externe n'est nécessaire : base EF en mémoire, Mailjet simulé par un gestionnaire HTTP.

Les tests de `tests/SmartNova.Tests.Infrastructure/SqlServer` démarrent un vrai SQL Server avec **Testcontainers** : il faut un moteur Docker. Sans Docker ils sont ignorés (avec la raison), pas en échec.

## Lancer l'API

```powershell
dotnet run --project src/SmartNova.Api
```

Sans chaîne de connexion, l'API démarre en développement sur une base en mémoire. Hors développement, elle refuse de démarrer sans `ConnectionStrings__SmartNova` (SQL Server).
Chaque requête doit porter l'en-tête `X-Company-Id` (GUID de la société). **Il n'y a pas d'authentification dans cet extrait.**

## Configurer Mailjet

Les clés ne sont jamais dans le dépôt : variables d'environnement ou secrets utilisateur.

```powershell
dotnet user-secrets --project src/SmartNova.Api set "Mailjet:ApiKey" "<clé API>"
dotnet user-secrets --project src/SmartNova.Api set "Mailjet:SecretKey" "<clé secrète>"
dotnet user-secrets --project src/SmartNova.Api set "Mailjet:SenderEmail" "<expéditeur validé chez Mailjet>"
```

Équivalent en variables d'environnement : `Mailjet__ApiKey`, `Mailjet__SecretKey`, `Mailjet__SenderEmail`.
