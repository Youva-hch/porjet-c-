output "namespace" {
  description = "Namespace transmis au playbook Ansible."
  value       = kubernetes_namespace_v1.locatic.metadata[0].name
}

output "sqlite_pvc_name" {
  description = "PVC SQLite transmis au déploiement applicatif."
  value       = kubernetes_persistent_volume_claim_v1.sqlite.metadata[0].name
}

output "kube_context" {
  description = "Contexte que les commandes Ansible doivent utiliser."
  value       = var.kube_context
}
