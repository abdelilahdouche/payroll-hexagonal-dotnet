# SmartNova TechTest

Extrait ciblé d'une application de paie marocaine (.NET 10) : salarié et bulletin (ports, adaptateur EF Core) et envoi du bulletin par e-mail (port, adaptateur Mailjet).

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

## Résilience des appels à Mailjet

Le client HTTP de Mailjet passe par un pipeline (`MailjetResiliencePipeline`, Polly via `Microsoft.Extensions.Http.Resilience`) :
délai total, nouvelles tentatives avec attente exponentielle et jitter, coupe-circuit, délai par tentative.

| Réglage (`Mailjet:`) | Défaut | Rôle |
|---|---|---|
| `TimeoutSeconds` | 15 | limite d'une tentative |
| `TotalTimeoutSeconds` | 60 | limite de l'échange, tentatives comprises |
| `MaxRetryAttempts` | 3 | nouvelles tentatives après la première |
| `RetryDelayMilliseconds` | 500 | attente avant la première (doublée ensuite) |

- **Réessayé :** échec de connexion, 429 (en respectant `Retry-After`), 502, 503, 504.
- **Jamais réessayé :** 400/401/403 (une nouvelle tentative ne changerait rien), 500 et délai dépassé (le message a peut-être déjà été accepté : on risquerait un double envoi).
- **Coupe-circuit :** après des échecs répétés, les appels sont suspendus 30 s et l'appelant reçoit tout de suite une `EmailDeliveryException`.
- **Limite connue :** sans clé d'idempotence côté Mailjet, un 502/504 dont le message était déjà parti peut produire un doublon. Un bulletin en double est jugé moins grave qu'un bulletin perdu.
