# Orchestration Ansible

Le playbook vérifie les prérequis, applique Terraform, consomme ses outputs,
génère les manifests configurables et attend que les cinq déploiements soient
disponibles.

```bash
export GRAFANA_ADMIN_PASSWORD='un-mot-de-passe-local-solide'
ansible-playbook playbook.yml --check
ansible-playbook playbook.yml
```

Le mode `--check` ne peut pas simuler toutes les commandes externes. Utilisez-le
pour relire les variables et templates, puis exécutez le playbook normalement.
Le mot de passe et les manifests générés sont ignorés par Git.
