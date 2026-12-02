# MediaLib

Application de gestion de médiathèque en **architecture microservices** (.NET 10).

## Architecture

| Projet | Rôle | URL (HTTPS) |
|---|---|---|
| MediaLib.Identity.Api | Comptes, rôles, JWT, refresh token | https://localhost:7001 |
| MediaLib.Catalog.Api | Livres, auteurs, catégories | https://localhost:7145 |
| MediaLib.Loans.Api | Emprunts (appelle Catalog) | https://localhost:7003 |
| MediaLib.Gateway | Point d'entrée unique (YARP) | https://localhost:7000 |
| MediaLib.Web / .Client | Interface Blazor WebAssembly | https://localhost:7100 |
| MediaLib.Shared | DTO et constantes partagés | (bibliothèque) |

Chaque microservice possède sa propre base SQLite (`identity.db`, `catalog.db`, `loans.db`).

## Prérequis

- SDK .NET 10, Visual Studio 2026
- Clé JWT identique dans les secrets utilisateur d'Identity, Catalog et Loans :
  ```json
  { "Jwt": { "Key": "une-cle-secrete-d-au-moins-32-caracteres-123!" } }
  ```

## Lancer le projet

1. Clic droit sur la solution > Configurer les projets de démarrage > Plusieurs projets.
2. Mettre « Commencer » pour Identity.Api, Catalog.Api, Loans.Api, Gateway et Web (Shared et Web.Client : Aucun).
3. F5, puis ouvrir https://localhost:7100.

Les bases sont créées et alimentées automatiquement au démarrage (30 livres, 10 auteurs, 5 catégories).

## Comptes de test

| Rôle | Email | Mot de passe |
|---|---|---|
| Membre | membre@medialib.tn | Membre123 |
| Bibliothécaire | biblio@medialib.tn | Biblio123 |
| Admin | admin@medialib.tn | Admin123 |

## Règles métier

- 5 emprunts en cours maximum par utilisateur, durée de 21 jours
- Un livre sans exemplaire disponible ne peut pas être emprunté
- ISBN unique (10 ou 13 chiffres)
- Un auteur ou une catégorie lié à un livre ne peut pas être supprimé
- Mot de passe : 8 caractères minimum, une majuscule, un chiffre
- Verrouillage du compte après 5 échecs de connexion

## Sécurité

- Authentification JWT (access token de 15 min) + refresh token avec rotation, stocké haché
- Autorisation par rôles et politiques (`PeutGererCatalogue`, `PeutEmprunter`, `EstAdmin`)
- Rate limiting sur les routes d'authentification
- CORS limité à l'origine de l'application Blazor

### Stockage du jeton côté Blazor

Le jeton est conservé dans le `localStorage` du navigateur.

- **Risque XSS** : un script injecté pourrait lire le jeton. Parades : Blazor encode par défaut ce qu'il affiche, l'access token est de courte durée, le refresh token est renouvelé à chaque usage (rotation) et stocké haché côté serveur.
- **Risque CSRF** : écarté, car le jeton n'est pas envoyé automatiquement comme un cookie ; il est ajouté explicitement dans l'en-tête `Authorization`.
- **Alternative** : cookie HttpOnly avec un serveur intermédiaire (BFF), plus protecteur contre le vol de jeton mais plus lourd à mettre en place.

## Documentation des API

Swagger : `/swagger` et Scalar : `/scalar` sur chaque service (Identity, Catalog, Loans).