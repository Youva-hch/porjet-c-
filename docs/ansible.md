# Ansible

Le playbook `infra/ansible/playbook.yml` s'exécute sur `localhost` sans SSH.

## Ordre d'orchestration

1. vérifier Docker, minikube, kubectl et Terraform ;
2. confirmer que minikube fonctionne et qu'un mot de passe Grafana local existe ;
3. initialiser, valider et appliquer Terraform ;
4. lire le namespace et le PVC depuis `terraform output` ;
5. générer dans `.generated/` les manifests contenant image, tag et secret ;
6. charger facultativement une image Docker locale dans minikube ;
7. appliquer Locatic, Nginx et le monitoring avec kubectl ;
8. attendre les cinq rollouts et afficher pods, services et PVC.

Variables importantes dans `group_vars/all.yml` : image/tag, politique de pull,
replicas, type de service Nginx et NodePort. Elles peuvent être remplacées avec
`-e cle=valeur`.

Le mot de passe Grafana vient exclusivement de l'environnement :

```bash
export GRAFANA_ADMIN_PASSWORD='choisir-au-moins-12-caracteres'
ansible-playbook playbook.yml
```

Le dossier `.generated/` est en mode `0700`, ses fichiers sont en `0600` et le
dossier est ignoré par Git. L'affichage de la tâche de templating utilise
également `no_log`.
