# Architecture

```mermaid
flowchart TB
  Dev[Poste local] -->|branche et Pull Request| PR[GitHub Pull Request]
  PR --> CI[GitHub Actions : build, tests, scans]
  CI -->|main uniquement| GHCR[Image GHCR]
  Dev --> TF[Terraform local]
  TF -->|namespace, PVC et outputs| ANS[Ansible local]
  ANS --> K8S[Kubernetes minikube]
  GHCR --> K8S
  K8S --> NG[Nginx reverse proxy]
  NG --> APP[Locatic ASP.NET Core]
  APP --> PVC[(Volume SQLite)]
  PROM[Prometheus] -->|scrape| APP
  PROM -->|scrape exporter| NG
  PROM -->|état pods et PVC| KSM[kube-state-metrics]
  GRAF[Grafana] -->|requêtes| PROM
```

## Responsabilités

- **GitHub** centralise l'historique, les Pull Requests, les checks obligatoires
  et l'image publiée.
- **GitHub Actions** s'arrête après la publication. Un runner GitHub ne peut pas
  joindre le cluster privé de l'ordinateur étudiant.
- **Terraform** possède le namespace et le PVC. Son état reste local et ignoré.
- **Ansible** relie les outils : prérequis, Terraform, outputs, templates,
  déploiement et attente des rollouts.
- **Nginx** est le seul point d'entrée utilisateur. Le service Locatic reste en
  `ClusterIP` et n'est donc pas exposé hors du cluster.
- **SQLite** est monté dans `/data` sur un PVC `ReadWriteOnce`.
- **Prometheus/Grafana** rendent visibles application, proxy, pods et stockage.

Le choix d'un replica et de la stratégie `Recreate` est intentionnel : plusieurs
processus écrivant simultanément dans un unique fichier SQLite seraient risqués.
