# Preuves de validation locale — 19 juillet 2026

Environnement : macOS arm64, .NET 8.0.27, Docker 29.2.1, Terraform 1.15.7,
minikube 1.38.1 et Kubernetes 1.35.1.

## Application et image

- `dotnet build Locatic.sln -c Release` : 0 avertissement, 0 erreur.
- `dotnet test` : 4 tests réussis sur 4.
- `docker build -t locatic:dev .` : image construite.
- smoke test du conteneur : `/` et `/health/ready` retournent HTTP 200.
- utilisateur observé dans l'image : UID 1654, non-root.
- Trivy : 0 vulnérabilité HIGH/CRITICAL corrigible dans l'image, 0 secret et
  0 mauvaise configuration HIGH/CRITICAL dans le dépôt après durcissement.

## Orchestration

`ansible-playbook` termine avec `ok=17`, `failed=0`. Terraform crée le namespace
`locatic` et le PVC suivant :

```text
locatic-sqlite   Bound   pvc-04768bd2-47e8-45a0-a393-b21efe229fae   1Gi   RWO   standard
```

Les déploiements Locatic, Nginx, kube-state-metrics, Prometheus et Grafana ont
tous atteint l'état disponible.

## Passage obligatoire par Nginx

Une requête effectuée vers le service Nginx a retourné :

```text
HTTP/1.1 200 OK
Server: nginx/1.28.0
<title>Tableau de bord — Locatic
```

Le service applicatif `locatic` est de type `ClusterIP`; seul Nginx est NodePort.

## Monitoring

Résultat Prometheus de la requête `up` :

```text
kube-state-metrics  1
locatic             1
nginx               1
prometheus          1
```

Les alertes `LocaticIndisponible`, `NginxIndisponible` et
`VolumeSQLiteNonLie` étaient toutes `inactive`. L'API Grafana a confirmé le
dashboard UID `locatic-services`, titre `Locatic - État des services`.

## Persistance SQLite

Le pod `locatic-594bf597c7-8kfm6` a été supprimé volontairement. Kubernetes a
créé `locatic-594bf597c7-kdc5r`, remonté le même PVC, puis l'application a de
nouveau répondu via Nginx avec 3 voitures, 3 marques, 3 modèles et 2 clients.
Cela prouve que la base n'était pas stockée dans le système de fichiers du pod.

## Preuves GitHub

La Pull Request représentative est la
[PR #1 — Ajouter la chaîne DevOps complète](https://github.com/Youva-hch/porjet-c-/pull/1).
Son premier passage CI a validé les trois checks obligatoires :

```text
Build et tests          success (37 s)
Scan dépôt et secrets  success (19 s)
Image Docker et scan   success (50 s)
```

La branche `main` est protégée : Pull Request obligatoire, branche à jour,
résolution des conversations, historique linéaire, trois checks obligatoires,
force-push et suppression interdits. Le package GHCR est vérifié après fusion.

Un contrôle supplémentaire sur Apple Silicon a montré qu'une image GHCR
uniquement `amd64` subissait l'émulation. Le pipeline a donc été adapté pour
publier un manifest multi-architecture `linux/amd64` et `linux/arm64`.
