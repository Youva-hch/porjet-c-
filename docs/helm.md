# Helm — bonus non activé

La chaîne obligatoire utilise des templates Ansible et des manifests Kubernetes
directs. Ce choix garde Terraform, Ansible et Kubernetes clairement visibles
pour l'évaluation et réduit le risque avant la livraison.

Une évolution possible consiste à convertir `deploy/kubernetes` en chart, à
déplacer image, tag, replicas, service et monitoring dans `values.yaml`, puis à
remplacer les tâches `kubectl apply` par `helm upgrade --install` dans Ansible.
