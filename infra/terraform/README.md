# Infrastructure Terraform locale

Ce module cible le contexte `minikube` du kubeconfig local. Il possède uniquement
le namespace `locatic` et le PVC SQLite. Les workloads restent orchestrés par
Ansible afin de conserver une responsabilité claire entre les outils.

```bash
terraform init
terraform fmt -check
terraform validate
terraform plan
terraform apply
terraform output
```

Le fichier `.terraform.lock.hcl` doit être versionné. Les fichiers d'état et les
vrais fichiers `*.tfvars` sont ignorés par Git.
