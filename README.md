# Locatic — mini-projet DevOps WEB2

[![CI DevSecOps](https://github.com/Youva-hch/porjet-c-/actions/workflows/ci.yml/badge.svg)](https://github.com/Youva-hch/porjet-c-/actions/workflows/ci.yml)

Locatic est l'application ASP.NET Core MVC du projet de POO : gestion des
marques, modèles, voitures, clients et réservations avec SQLite. Ce dépôt ajoute
une chaîne DevSecOps complète sans remplacer le métier existant.

## Chaîne réalisée

`Pull Request → tests et scans GitHub Actions → image GHCR sur main → Terraform
local → Ansible local → Kubernetes minikube → Nginx → Locatic + SQLite`

Prometheus collecte les métriques de Locatic, Nginx et Kubernetes. Grafana est
provisionné avec le dashboard **Locatic - État des services**. GitHub Actions ne
tente jamais d'accéder au minikube local.

## Démarrage rapide

Prérequis : .NET 8, Docker, minikube, kubectl, Terraform >= 1.6 et Ansible.

```bash
dotnet restore Locatic.sln
dotnet build Locatic.sln --configuration Release
dotnet test Locatic.sln --configuration Release
docker build -t locatic:dev .
minikube start --driver=docker --cpus=3 --memory=5120
cd infra/ansible
export GRAFANA_ADMIN_PASSWORD='choisir-au-moins-12-caracteres'
ansible-playbook playbook.yml \
  -e locatic_image=locatic \
  -e locatic_tag=dev \
  -e locatic_image_pull_policy=Never \
  -e load_local_image=true
```

Après publication dans GHCR, la dernière commande suffit sans les quatre
variables `-e` : le playbook utilise `ghcr.io/youva-hch/locatic:latest`.

```bash
minikube service nginx -n locatic --url
kubectl -n locatic port-forward service/prometheus 9090:9090
kubectl -n locatic port-forward service/grafana 3000:3000
```

## Structure

- `src/` : application POO en architecture Domain/Application/Infrastructure/Web.
- `tests/` : tests métier xUnit et collecte de couverture.
- `.github/` : workflow CI DevSecOps, Dependabot et modèle de Pull Request.
- `infra/terraform/` : namespace et PVC SQLite.
- `infra/ansible/` : orchestration locale et variables configurables.
- `deploy/kubernetes/` : application, Nginx, Prometheus, Grafana et kube-state-metrics.
- `docs/` : architecture, procédures, exploitation et preuves.

## Documentation

- [Architecture](docs/architecture.md)
- [Git et CI/CD](docs/ci-cd.md)
- [Déploiement local](docs/deploiement-local.md)
- [Terraform](docs/terraform.md)
- [Ansible](docs/ansible.md)
- [Kubernetes](docs/kubernetes.md)
- [Monitoring](docs/monitoring.md)
- [Exploitation et rollback](docs/exploitation.md)
- [Validation locale observée](docs/preuves/validation-locale.md)

## Sécurité

Les fichiers `.env`, `*.tfstate`, `*.tfvars`, bases SQLite, manifests générés et
preuves contenant des données locales sont ignorés. Le mot de passe Grafana est
fourni uniquement par `GRAFANA_ADMIN_PASSWORD`. L'application et les principaux
conteneurs fonctionnent sans privilèges et avec des limites de ressources.

## Limites connues

SQLite impose une seule instance applicative en écriture : la stratégie
Kubernetes est donc `Recreate` avec un replica par défaut. Le stockage Prometheus
et Grafana est volontairement éphémère pour ce cluster pédagogique. Helm reste
un bonus non nécessaire au fonctionnement de la chaîne principale.
