# Monitoring

Prometheus 3 collecte toutes les 15 secondes :

- `locatic:8080/metrics` : requêtes HTTP, durée, processus et runtime .NET ;
- `nginx:9113/metrics` : disponibilité, connexions et requêtes Nginx ;
- `kube-state-metrics:8080` : phases des pods, Deployments et PVC ;
- Prometheus lui-même.

Les alertes `LocaticIndisponible`, `NginxIndisponible` et
`VolumeSQLiteNonLie` sont chargées dès le démarrage.

Grafana configure automatiquement la datasource Prometheus et le dashboard
**Locatic - État des services**. Il affiche la disponibilité des quatre briques,
l'état du PVC, le débit HTTP, les connexions Nginx et les phases des pods.

```bash
kubectl port-forward -n locatic service/prometheus 9090:9090
kubectl port-forward -n locatic service/grafana 3000:3000
```

- Prometheus : <http://localhost:9090/targets> et `/alerts` ;
- Grafana : <http://localhost:3000>, utilisateur `admin`, mot de passe fourni au
  playbook via l'environnement.

Exemples PromQL :

```promql
up
sum(rate(http_requests_received_total{job="locatic"}[5m])) by (code)
nginx_connections_active{job="nginx"}
kube_persistentvolumeclaim_status_phase{persistentvolumeclaim="locatic-sqlite",phase="Bound"}
```

Prometheus et Grafana utilisent un `emptyDir` : leur historique disparaît avec
leur pod, ce qui est une limite acceptée pour ce cluster pédagogique local.
