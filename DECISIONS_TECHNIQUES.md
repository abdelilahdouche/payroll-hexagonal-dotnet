# Choix techniques

Extrait ciblé d'une application de **paie marocaine** en .NET 10. Il montre **deux exemples de bout en bout**, du domaine jusqu'à l'API, avec leurs tests :

1. **Salarié et bulletin** : entités riches, ports de dépôt, adaptateur EF Core, concurrence optimiste.
2. **Envoi du bulletin par e-mail** : un cas d'usage qui dépend de **ports** (`IEmailSender`, `IPayslipEmailComposer`), et un **adaptateur** qui appelle l'API REST de **Mailjet**.

```
src/
  SmartNova.Domain          Employee, Payslip, historique daté, invariants (aucune dépendance)
  SmartNova.Application     cas d'usage, ports, rédaction de l'e-mail
  SmartNova.Infrastructure  adaptateurs : EF Core (dépôts, mappers, numérotation) et Mailjet
  SmartNova.Api             composition, middlewares, traducteurs d'erreurs, endpoints
tests/
  SmartNova.Tests.Domain          unitaires : entités et invariants
  SmartNova.Tests.Application     unitaires : cas d'usage et composeur d'e-mail, ports simulés à la main
  SmartNova.Tests.Infrastructure  intégration : EF Core (mémoire et SQL Server réel), adaptateur Mailjet (HTTP simulé)
  SmartNova.Tests.Api             intégration : l'API démarrée en mémoire, traducteurs d'erreurs
  SmartNova.Tests.Architecture    règles de structure (couches, conventions, un type par fichier)
  SmartNova.Tests.Support         données de test et faux ports partagés (pas de test)
```

```powershell
dotnet test SmartNova.TechTest.slnx          # domaine 13, application 8, infrastructure 44 (+ 9 SQL Server, Docker), API 12, architecture 13
dotnet run --project src/SmartNova.Api       # base en mémoire sans chaîne de connexion
```

**Convention : un type par fichier**, y compris pour les types imbriqués (contrats Mailjet, faux de test). Ce n'est pas une promesse : `OneTypePerFileTests` lit les sources et échoue si un fichier déclare deux types ou un type qui n'a pas le nom du fichier.

## Ce qui vient du produit, ce qui a été écrit pour cet extrait

| Élément | Origine |
|---|---|
| `Domain` (Employee, Payslip, objets valeur, énumérations) | repris du produit puis **allégé** : sans CIMR, solde de congés initial, autres identifiants, étiquettes, reprise de Smart-paie (`FromLegacy`), catalogue des primes ; **ajout** de `Employee.Rename` et `Employee.ChangeEmail` (voir 2) ; **retrait de l'horloge** (voir « Le temps ») |
| Entités de persistance, configurations EF, `ChildSync`, dépôts salarié et bulletin | repris du produit ; les dépôts ne gardent que les méthodes utilisées ici |
| Mappers `EmployeeMapper`, `PayslipMapper`, `EntityJson` | **découpés** depuis la classe unique du produit (une responsabilité chacun) |
| Cas d'usage `SaveEmployee`, `CreatePayslip`, `ChangePayslipStatus` | **simplifiés** (le produit gère aussi la numérotation, les profils, le calcul) ; le produit les expose en `IHandler<TInput, TResult>` avec commandes et requêtes, ici ils sont **un `UseCase` par cas d'usage** (voir ci-dessous) |
| **Ports `IEmailSender`, `IPayslipEmailComposer`, cas d'usage `SendPayslipByEmail`, adaptateur Mailjet** | **écrits pour cet extrait** : le produit envoie ses e-mails depuis le client avec SMTP, pas par Mailjet |
| `IPayslipNumberGenerator`, `ListEmployees`, API, traducteurs d'erreurs, tests | écrits pour l'extrait |

Ne figurent pas dans l'extrait : le moteur de calcul de la paie, les migrations EF, **l'authentification et les droits**, le client WPF. Le résultat d'un calcul est donc injecté dans les tests par le dépôt, comme le ferait le cas d'usage de calcul.

## Les principes SOLID, là où ils s'appliquent

| Principe | Où |
|---|---|
| **S** : une seule raison de changer | un middleware = un rôle ; un traducteur d'erreur = un type d'échec ; `MailjetRequestFactory` (format de la requête), `MailjetResponseParser` (lecture de la réponse) et `MailjetEmailSender` (échange HTTP) sont trois classes ; `PayslipEmailComposer` (le texte) est séparé du cas d'usage (les règles d'envoi) ; la numérotation n'est plus dans le dépôt |
| **O** : ouvert à l'extension, fermé à la modification | un nouveau type d'échec est un nouveau `IExceptionTranslator` enregistré, sans toucher au middleware ; un nouvel endpoint est une nouvelle classe d'endpoints ; un autre fournisseur d'e-mail est un autre `IEmailSender` |
| **L** : substituabilité | `FakeEmailSender` (tests) et `MailjetEmailSender` sont interchangeables derrière `IEmailSender` : les mêmes cas d'usage tournent avec chacun |
| **I** : interfaces ciblées | les ports ne déclarent que ce qu'un cas d'usage utilise (pas de `Delete` sans cas d'usage de suppression) ; la société courante se lit par `ICompanyScopeProvider` et se change par `ICompanyScopeSelector`, deux interfaces distinctes |
| **D** : dépendre d'abstractions | le domaine ne dépend de rien ; `Application` déclare les ports, `Infrastructure` les implémente ; les endpoints injectent `ICreatePayslipUseCase`, jamais `CreatePayslipUseCase` ; `MailjetEmailSender` reçoit ses deux collaborateurs par interface |

## Un cas d'usage = une entrée, une sortie, une interface

Convention de nommage de l'`Application` :

| Rôle | Nom | Exemple |
|---|---|---|
| ce que le cas d'usage reçoit | `…Request` | `CreatePayslipRequest` |
| ce qu'il renvoie | `…Response` | `PayslipResponse` |
| le contrat | `I…UseCase` | `ICreatePayslipUseCase` (une seule méthode, `ExecuteAsync`) |
| l'implémentation | `…UseCase` | `CreatePayslipUseCase` |

- **Pourquoi plutôt qu'un `IHandler<TInput, TResult>` générique** : l'appelant dépend d'un contrat qui dit ce qu'il fait ; chaque interface est ciblée (une méthode) ; la lecture est directe (`ICreatePayslipUseCase`, pas `IHandler<CreatePayslipCommand, PayslipDto>`).
- **Les `Response` ne sont pas des objets de lecture partagés** : chaque cas d'usage a la sienne, ce qui évite qu'une écriture soit couplée au modèle d'affichage d'un écran. Les `Response` actuelles restent petites (le bulletin ne porte que son numéro, son statut, son net et sa version).
- **Ni `Request` ni `Response` n'exposent une entité ou un objet valeur du domaine** : le contrat de l'application peut évoluer sans toucher le domaine, et inversement. Les sous-éléments ont leurs propres types (`ContractRequest` / `ContractResponse`, `SalaryRevisionRequest` / `SalaryRevisionResponse`, `FamilySituationRequest` / `FamilySituationResponse`) ; `EmployeeRequestMapper` et `EmployeeResponseMapper` (dossier `Application/Mapping`) font la conversion. **Seules les énumérations du domaine** (type de contrat, situation familiale…) sont partagées : c'est un vocabulaire fermé, et les dupliquer ne ferait qu'ajouter du code de recopie. `UseCaseConventionTests` vérifie qu'aucune propriété d'un contrat ne rend une entité du domaine.
- **L'API** reprend les `Request` de l'application comme corps de requête. Seul le changement de statut a un type HTTP à part (`ChangePayslipStatusHttpRequest`), parce que l'identifiant du bulletin est dans la route et pas dans le corps.
- **Ce qu'on perd** : un décorateur unique (journal, droits, audit) posé sur tous les cas d'usage ne se branche plus sur une interface générique. Le produit d'origine en a besoin et garde donc `IHandler` ; cet extrait n'en a pas.

## Le temps : une horloge injectée, pas de `DateTime.UtcNow` dans le domaine

- **Le domaine ne lit pas l'horloge.** Une date métier (la validation d'un bulletin) est donnée par l'appelant : `Payslip.Apply(action, now, userId)`. Le cas d'usage la tire d'un `TimeProvider` injecté.
- **Les dates d'audit** (`CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy`) ne sont pas un souci du domaine : le `DbContext` les pose à l'enregistrement (`StampAudit`), avec le même `TimeProvider`. Une modification de l'historique seul (une nouvelle augmentation) met aussi à jour la date, parce que le dépôt marque la ligne parente comme modifiée.
- **Tests déterministes** : `TimeProvider.System` est enregistré par défaut (`TryAddSingleton`), les tests posent un `FixedTimeProvider` qu'ils avancent à la main (`AuditAndClockTests`). Aucun test ne dépend de l'heure réelle.
- `LayerDependencyTests.The_domain_does_not_read_the_clock` fait échouer le build si `DateTime.UtcNow` revient dans le domaine.

## 1. Architecture hexagonale

`Domain` ne dépend de rien. `Application` dépend de `Domain` et **déclare** les ports. `Infrastructure` les **implémente**. L'API compose le tout.

**Pourquoi.** Les règles métier (qui peut envoyer un bulletin, quand un bulletin se valide) doivent se tester sans base ni réseau. `SendPayslipByEmailUseCaseTests` le montre : le cas d'usage tourne avec des faux ports écrits à la main, sans framework de simulation, et sans même dépendre du texte réel de l'e-mail.

Cette règle est **vérifiée par des tests** (`LayerDependencyTests`, à partir des références d'assemblages) : le domaine ne référence aucun projet, `Application` ne référence que `Domain`, `Infrastructure` ne référence pas l'API.

## 2. Domaine riche, invariants dans les entités

Setters privés, méthodes de comportement, `DomainException` quand un invariant est violé. Exemples : un bulletin ne se valide que calculé, un net négatif ne se valide pas, un bulletin validé est figé, deux contrats ne se chevauchent pas.

L'historique est **daté** : une augmentation est une nouvelle `SalaryRevision`, jamais un écrasement. `SalaryOn(date)` répond pour n'importe quelle période, ce qui rend un recalcul reproductible.

`Employee.UpdateIdentity` du produit prend 17 paramètres. Le cas d'usage de l'extrait n'a besoin que du nom et de l'adresse : j'ai ajouté `Rename` et `ChangeEmail`, qui portent chacune une seule règle, plutôt que d'appeler une méthode à 17 paramètres dont 15 `null`.

## 3. Ports et adaptateur EF Core

`IEmployeeRepository`, `IPayslipRepository` et `IPayslipNumberGenerator` sont dans `Application`. EF Core **ne mappe pas les entités du domaine** : `Infrastructure/Models` contient des classes `*Entity`, converties par `EmployeeMapper` et `PayslipMapper`.

- **Pourquoi.** Le domaine garde ses setters privés et ses invariants, sans constructeur vide ni propriété de navigation imposés par l'ORM. Coût assumé : du code de mapping, couvert par les tests d'intégration (aller-retour complet, lignes comprises).
- **Relecture après enregistrement** : `SaveEmployeeUseCase` relit le salarié avant de répondre, parce que la version (`rowversion`) n'existe qu'une fois la ligne écrite par SQL Server. Sans cela, la réponse porterait un jeton périmé et la modification suivante serait refusée à tort.
- **Colonnes JSON** pour ce qui est lu d'un bloc (`InputsJson`, snapshot du calcul), **colonnes** pour les totaux, **table** pour les lignes du bulletin.
- **Lecture sans suivi, sauvegarde d'une copie fraîche.** Le suivi des changements ne grossit pas dans un traitement de masse. `ChildSync` synchronise les enfants (contrats, salaires) : mettre à jour, ajouter, supprimer.
- **Concurrence optimiste** : `rowversion` (`Etag`) sur le salarié et le bulletin. La version chargée est replacée en valeur d'origine avant l'enregistrement ; un deuxième utilisateur reçoit un conflit (409 côté API).
- **Isolation par société** : un filtre global de requête EF applique le `CompanyId` partout. Personne n'a à penser à un `Where` ; un test vérifie qu'un salarié d'une autre société est invisible.
- **Numérotation** : `PayslipNumberGenerator` prend le plus grand numéro de la société plus un (un `COUNT` répéterait un numéro après une suppression). Deux requêtes simultanées peuvent tirer le même numéro : l'index unique (société, numéro) refuse la seconde sauvegarde, et l'API répond 409 pour que l'appelant réessaie. Un compteur transactionnel serait la solution complète ; je ne l'ai pas écrite ici.

## 4. Ports et adaptateur Mailjet

```
SendPayslipByEmailUseCase ─► IPayslipEmailComposer  ◄─ PayslipEmailComposer     (le texte)
                          └► IEmailSender           ◄─ MailjetEmailSender       (l'échange HTTP)
                                                          ├─ IMailjetRequestFactory  ◄─ MailjetRequestFactory   (format de la requête)
                                                          └─ IMailjetResponseParser  ◄─ MailjetResponseParser   (lecture de la réponse)
```

- **Le cas d'usage porte les règles** : seul un bulletin validé ou payé part, un bulletin d'une autre société « n'existe pas ». Le texte est celui du composeur (qui refuse aussi un salarié sans adresse) ; la livraison est celle de l'adaptateur.
- **Une panne laisse une trace, jamais le contenu** : `MailjetEmailSender` journalise un avertissement (panne réseau, délai, refus avec le code HTTP) sans l'adresse, le sujet ni le texte ; un test le vérifie. Le middleware d'erreurs journalise en `Error`, avec l'exception, tout échec traduit en 5xx.
- **L'adaptateur ne laisse rien fuiter.** Le cas d'usage reçoit un `EmailSendResult` (l'identifiant du message chez le fournisseur) ou une `EmailDeliveryException`, jamais un type Mailjet. Les contrats JSON de Mailjet sont `internal`, un par fichier.
- **Contrat Mailjet testé** (`MailjetRequestFactoryTests`) : URL `v3.1/send`, authentification Basic (clé API et clé secrète), corps `Messages[].From/To/Subject/TextPart/Attachments`, propriété absente quand il n'y a pas de pièce jointe.
- **Réponses testées** (`MailjetResponseParserTests`) : identifiant `MessageUUID` récupéré ; 400 avec le motif de Mailjet ; 401 ; réponse qui n'est pas du JSON (page d'un proxy) ; statut 200 sans corps de succès. Le message d'erreur **ne contient jamais le corps du message** (adresse, montants).
- **Échange testé** (`MailjetEmailSenderTests`) : panne réseau, délai dépassé et configuration absente deviennent une `EmailDeliveryException` ; une annulation demandée par l'appelant n'est pas masquée en échec de livraison.
- **Configuration.** `HttpClient` typé via `AddHttpClient` (pool de connexions, délai de 15 s par défaut). Les clés viennent de l'environnement ou des secrets utilisateur (`Mailjet__ApiKey`, `Mailjet__SecretKey`), jamais d'un fichier du dépôt.

**Pas de nouvelle tentative automatique.** Un renvoi après un délai dépassé pourrait envoyer deux fois un bulletin si Mailjet avait déjà accepté le message. Je préfère laisser le choix à l'appelant (un 502 signale qu'il peut réessayer). Une résilience (Polly) avec une clé d'idempotence serait la suite logique.

## 5. API : composition, middlewares, traducteurs, endpoints

`Program.cs` ne contient que la **composition** : il branche les pièces et n'a aucune logique.

| Classe | Responsabilité unique |
|---|---|
| `CompanyScopeMiddleware` | lire `X-Company-Id` et dire aux dépôts sur quelle société la requête travaille ; refuser la requête sans en-tête valide |
| `ExceptionTranslationMiddleware` | donner à un échec la réponse HTTP que son traducteur a choisie ; il ne connaît lui-même aucun type d'échec |
| `IExceptionTranslator` et 4 implémentations | `DomainException` → 400, conflit de version → 409, refus d'un index unique → 409, panne du fournisseur d'e-mail → 502 |
| `EmployeeEndpoints`, `PayslipEndpoints` | appeler un cas d'usage par son interface et façonner la réponse HTTP, sans règle métier |
| `ServiceCollectionExtensions`, `ExceptionTranslatorExtensions`, `HostEnvironmentExtensions` | la configuration d'un serveur : société par requête, enregistrement des traducteurs (dans l'ordre : le plus précis d'abord), refus de démarrer sans base |

- **La société est portée par un service `Scoped`** : un serveur ne doit jamais partager la société sélectionnée entre deux requêtes (le singleton de l'Infrastructure, adapté à un client de bureau, est remplacé dans l'API).
- Hors développement, l'API **refuse de démarrer sans chaîne de connexion** : sinon elle retomberait sur la base en mémoire et perdrait les données à chaque redémarrage.
- Une exception qu'aucun traducteur ne connaît remonte comme une erreur 500 : on ne cache pas un bug derrière une réponse polie.

## 6. Tests

| Projet de tests | Contenu |
|---|---|
| **Domain** (13, unitaire) | entités `Employee` et `Payslip` : invariants, historique daté, transitions, date de validation fournie |
| **Application** (8, unitaire) | texte de l'e-mail (3) ; cas d'usage d'envoi avec ports simulés à la main (5) |
| **Infrastructure** (44, intégration) | EF Core et horloge (25) : aller-retour du salarié et de son historique, mise à jour des enfants, unicité du numéro, isolation par société, liste et recherche, un bulletin par salarié et période, lignes et snapshot relus à l'identique, transitions d'état, numérotation, dates d'audit et de validation avec une horloge fixe |
| | Mailjet (19) : fabrique de requête (6), lecteur de réponse (5), échange HTTP et journal (8), avec un gestionnaire HTTP simulé : ni réseau ni compte |
| **Architecture** (13) | dépendances entre couches (4, dont « pas d'horloge dans le domaine »), convention des cas d'usage (5), un type par fichier (4 projets) |
| **Infrastructure**, SQL Server réel (9, Docker) | via **Testcontainers** (`SqlServerFixture` : un conteneur `mssql/server:2022` pour tous les tests) : `rowversion` qui change à chaque sauvegarde, conflit `DbUpdateConcurrencyException` entre deux utilisateurs, refus de l'ancien jeton par le cas d'usage, index uniques (numéro de salarié, numéro de bulletin, un bulletin par salarié / période / quinzaine), même numéro permis dans une autre société, recherche insensible à la casse, bulletin relu avec ses lignes |
| **Api** (12, intégration) | traducteurs d'erreurs (5) ; l'API réelle démarrée en mémoire (7) : en-tête de société, 400, 404, 502, liste, et le chemin complet jusqu'à un fournisseur simulé |

`NovaHost` (tests d'infrastructure) monte l'injection de dépendances réelle avec une base en mémoire et un identifiant de société propres à chaque test : les tests ne se voient pas entre eux.

**Limites assumées**
- **Les tests SQL Server demandent Docker.** Sans moteur Docker (variable `DOCKER_HOST`, tube `docker_engine` ou `/var/run/docker.sock`), `[DockerFact]` les déclare **ignorés avec leur raison** au lieu de les faire échouer ; le CI (Ubuntu) les exécute. **Je n'ai pas pu les exécuter sur ma machine de travail (pas de Docker) : ils compilent, mais leur résultat réel reste à constater.**
- Le fournisseur EF en mémoire n'a ni `rowversion`, ni index uniques, ni clés étrangères, et compare les chaînes en respectant la casse. Le test de version périmée vérifie donc la règle du cas d'usage avec un jeton qui n'est pas celui stocké ; le vrai jeton de concurrence et l'index unique demandent SQL Server (voir `SqlServerPersistenceTests`). Ces points sont couverts par les tests SQL Server ci-dessus.
- Le schéma est créé depuis le modèle (`EnsureCreated`). Le produit applique des migrations EF, absentes ici.
- **Pas d'authentification** : l'API fait confiance à l'en-tête `X-Company-Id` (n'importe quel appelant peut choisir sa société) et l'utilisateur courant est un utilisateur fixe (« system »). Le produit d'origine a ses comptes, ses jetons et ses droits par module ; ils sont hors de cet extrait. Sur un vrai serveur, la société doit venir du jeton, jamais d'un en-tête libre.
- Aucun test ne contacte Mailjet : le contrat est vérifié sur le format de l'API v3.1 tel que je le connais, pas contre le service réel.
