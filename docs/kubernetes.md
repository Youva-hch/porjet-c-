# Kubernetes

## Locatic

Le Deployment utilise l'image configurable, un utilisateur non privilégié,
des limites CPU/mémoire et les probes :

- `/health/live` vérifie le processus ;
- `/health/ready` vérifie également la connexion SQLite ;
- `/metrics` expose les métriques Prometheus.

`ConnectionStrings__Locatic=Data Source=/data/locatic.db` dirige EF Core vers le
PVC créé par Terraform. La stratégie `Recreate` et un replica évitent les accès
concurrents incompatibles avec une base SQLite unique.

## Nginx

Nginx écoute sur 8080 dans un conteneur non privilégié et transmet toutes les
requêtes à `http://locatic:8080`. Son service est le seul `NodePort` (30080 par
défaut). Locatic reste `ClusterIP`.

Un sidecar `nginx-prometheus-exporter` lit `stub_status` uniquement via
localhost et expose les métriques sur le port 9113.

## Configuration

Ansible rend les templates Jinja avant application. On peut modifier :

- `locatic_image`, `locatic_tag`, `locatic_image_pull_policy` ;
- `locatic_replicas` (conserver 1 avec SQLite) ;
- `nginx_service_type` et `nginx_node_port` ;
- la capacité/StorageClass dans Terraform ;
- les variables ASP.NET Core dans le template applicatif.

```bash
kubectl get pods,services,pvc -n locatic
kubectl describe deployment locatic -n locatic
kubectl logs deployment/locatic -n locatic
kubectl logs deployment/nginx -c nginx -n locatic
```
