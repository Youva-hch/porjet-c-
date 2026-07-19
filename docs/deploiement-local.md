# Déploiement local

## Prérequis

```bash
docker info
minikube version
kubectl version --client
terraform version
ansible --version
```

## Depuis une image GHCR publiée

```bash
minikube start --driver=docker --cpus=3 --memory=5120
cd infra/ansible
export GRAFANA_ADMIN_PASSWORD='choisir-au-moins-12-caracteres'
ansible-playbook playbook.yml
```

Le playbook applique automatiquement Terraform avant Kubernetes. Il est
idempotent : une deuxième exécution met à jour seulement ce qui a changé.

## Depuis une image locale

À la racine du dépôt :

```bash
docker build -t locatic:dev .
cd infra/ansible
export GRAFANA_ADMIN_PASSWORD='choisir-au-moins-12-caracteres'
ansible-playbook playbook.yml \
  -e locatic_image=locatic \
  -e locatic_tag=dev \
  -e locatic_image_pull_policy=Never \
  -e load_local_image=true
```

## Vérifications

```bash
kubectl get all,pvc -n locatic
minikube service nginx -n locatic --url
kubectl port-forward -n locatic service/prometheus 9090:9090
kubectl port-forward -n locatic service/grafana 3000:3000
```

L'accès applicatif doit afficher un header `Server: nginx`; le service `locatic`
ne possède aucune adresse externe.
