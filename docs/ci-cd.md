# Git et CI/CD

## Travail par Pull Request

Chaque modification part d'une branche (`feature/...`, `fix/...`, `docs/...`).
Une Pull Request vers `main` doit expliquer l'objectif, contenir des preuves et
obtenir tous les checks verts avant fusion.

Réglages à activer dans **Settings → Branches → Add branch protection rule** :

1. motif `main` ;
2. Require a pull request before merging ;
3. Require approvals (1 si le compte/repository le permet) ;
4. Require status checks: `Build et tests`, `Scan dépôt et secrets`,
   `Image Docker et scan` ;
5. Require branches to be up to date ;
6. Do not allow bypassing et blocage des force-push/deletions.

## Workflow `.github/workflows/ci.yml`

- `quality` restaure, compile avec les avertissements comme erreurs, exécute les
  tests xUnit et archive le rapport TRX/Cobertura.
- `repository-security` utilise Trivy sur les dépendances, secrets et fichiers IaC.
- `image` ne démarre qu'après les deux précédents, construit l'image et la scanne.
- l'image publiée est multi-architecture (`linux/amd64` et `linux/arm64`) afin
  de fonctionner nativement sur les postes Intel/AMD et Apple Silicon ;
- sur une Pull Request, aucune image n'est publiée ;
- sur un push résultant d'un merge dans `main`, les tags SHA et `latest` sont
  envoyés dans `ghcr.io/youva-hch/locatic` avec le `GITHUB_TOKEN` natif.

Le workflow demande seulement `contents: read`; le job de publication reçoit
localement `packages: write`. Aucun secret personnel n'est nécessaire pour GHCR.

## Première Pull Request représentative

La branche `feature/devops-mini-project` regroupe l'ajout de la chaîne DevOps.
Après son push, ouvrir une Pull Request, attendre les checks, ajouter les captures
dans `docs/preuves/`, puis fusionner. Ne pas pousser directement cette branche
sur `main`.
