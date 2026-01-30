# ARCHITECTURE

## ARCHITECTURE GLOBALE

```
┌─────────────────────────────────────────────────────────────┐
│                    Blazor WebAssembly                        │
│                    (Frontend Client)                         │
└─────────────────────┬───────────────────────────────────────┘
                      │
                      ▼
┌─────────────────────────────────────────────────────────────┐
│                    API Gateway (Ocelot)                      │
│                    Port: 5000                                │
└────┬─────────────────┬─────────────────┬────────────────────┘
     │                 │                 │
     ▼                 ▼                 ▼
┌──────────┐    ┌──────────┐    ┌──────────┐    ┌──────────────┐
│ Catalog  │    │  User    │    │  Loan    │    │ Notification │
│ Service  │    │ Service  │    │ Service  │    │   Service    │
│ :5001    │    │ :5002    │    │ :5003    │    │   (TODO)     │
└────┬─────┘    └────┬─────┘    └────┬─────┘    └──────┬───────┘
     │               │               │                 │
     └───────────────┴───────────────┴─────────────────┘
                           │
                           ▼
              ┌────────────────────────┐
              │   PostgreSQL / RabbitMQ │
              └────────────────────────┘
```

La solution est composée de 4 bloques :

- Un front end en **Blazor WebAssembly**
- Une **API Gateway Ocelot**
- Un back end composé de **4 micro-services**:
  - Catalog Service:
  - User Service
  - Loan Service
  - Notification Service
- Un base de donnée **PostgreSQL**
- Un message broker **RabbitMQ**

## Architecture Hexagonale

```
Service/
├── Domain/              # Coeur metier (aucune dependance externe)
│   ├── Entities/        # Entites du domaine
│   └── Ports/           # Interfaces (contrats)
├── Application/         # Cas d'utilisation
│   └── Services/        # Services applicatifs
├── Infrastructure/      # Implementations des ports
│   ├── Persistence/     # DbContext, Repositories
│   ├── HttpClients/     # Clients HTTP pour communication inter-services
│   └── Security/        # Implementations securite (JWT, hashing)
└── Api/                 # Point d'entree
    └── Controllers/     # Controllers REST
```

L'architecture hexagonale est une manière de découper son projet afin de réduire le couplage des différents composants de l'application. Ces composants tournent autour du domain applicatif et sont facilements remplacables grâce au couplage faible.

## Patterns utilisés

- Hexagonale: une façon de structurer sont projets favorisant le couplage faible
- Repository: une abstraction de l'accès à la couche de donnée, les repositorys n'ont pas de logique métier contrairement aux services qui les utilisent
- Dto: Le dto est un objet qui permet de transférer la donnée entre plusieurs couche d'une application ou à une autre application (retour d'une api). Il permet de découpler les entités du reste de l'application et cache certains champs qui ne sont pas nécessaires dépendant du contexte
- Injection de dépendance (Dependancy Injection ou DI): L'injection de dépendance est un pattern qui permet d'injecter un objet dont une classe a besoin via le constructeur plutôt que l'initialiser manuellement dans la classe. Cette injection est géré par le conteneur de dépendance. Ce pattern permet également de gérer le principe d'inversion de dépendance. En effet il permet à une classe de dépendre d'une interface plutôt que de son implémentation, c'est le conteneur de dépendance qui va décider quelle implémentation injecter en fonction de l'inteface et de la configuration

## Dépendances entre service

Le `LoanService` est dépendant de `UserService` et de `CatalogService` pour pouvoir récupérer les données nécessaires à la création d'un emprunt. Il faut récupérer les informations de l'utilisateur, du livre et mettre à jour la disponibilité du livre.

## Pertinence des choix architecturaux
BookHub étant une startup, le choix de l'architecture en micro-service est questionnable. C'est une architecture certes scalable mais plus complexe à maintenir et à prendre en main pour des développeurs n'ayant jamais travaillé en micro-services. Un monorepos pour le backend aurait été plus simple à maintenir.

Le choix de l'architecture hexagonale est plus pertinent. Il a également une certaines complexité due aux nombreux découpages, mais ces derniers permettent également d'éviter de créer des bugs dans différentes parties de l'application.

### Partie 1 : Analyse et Documentation

#### 1.1 Analyse de l'Architecture Existante

- Identifier les **patterns** utilises (Repository, Hexagonal Architecture, etc.)
- Lister les **dependances** entre les services
- Analyser les **choix techniques** et leur pertinence

#### 1.2 Documentation Technique

Creer les documents suivants dans le dossier `docs/` :

- `ARCHITECTURE.md` : Description de l'architecture globale et hexagonale
- `API_REFERENCE.md` : Documentation des endpoints REST
- `DEPLOYMENT.md` : Guide de deploiement
- `CONTRIBUTING.md` : Guide de contribution au projet

#### Livrables attendus :

- Diagrammes d'architecture (PNG/SVG + source)
- Documentation technique complete
- Fichier `docs/ADR/` avec les Architecture Decision Records
