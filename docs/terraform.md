# Terraform

Le module `infra/terraform` utilise le provider officiel
`hashicorp/kubernetes` verrouillé par `.terraform.lock.hcl`.

## Ressources possédées

- `kubernetes_namespace_v1.locatic` : isolation de l'application ;
- `kubernetes_persistent_volume_claim_v1.sqlite` : stockage `ReadWriteOnce` de
  la base SQLite, 1 Gi par défaut, StorageClass `standard` de minikube.

## Variables et outputs

Les variables configurent kubeconfig, contexte, namespace, capacité et
StorageClass. `terraform.tfvars.example` est versionné, les vrais `*.tfvars` ne
le sont pas. Les outputs `namespace`, `sqlite_pvc_name` et `kube_context` sont
consommés par Ansible.

```bash
cd infra/terraform
terraform init
terraform fmt -check -recursive
terraform validate
terraform plan
terraform apply
terraform output
```

L'état est local car l'exercice cible une machine individuelle. `*.tfstate`,
les backups et `.terraform/` sont ignorés ; seul le lock du provider est commité.

Pour supprimer cette infrastructure pédagogique, retirer d'abord les workloads
avec `kubectl`, puis exécuter `terraform destroy` après avoir vérifié le plan.
Cette opération supprime le PVC et donc la base SQLite.
