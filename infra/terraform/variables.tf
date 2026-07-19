variable "kubeconfig_path" {
  description = "Chemin du kubeconfig local."
  type        = string
  default     = "~/.kube/config"
}

variable "kube_context" {
  description = "Contexte Kubernetes ciblé."
  type        = string
  default     = "minikube"
}

variable "namespace" {
  description = "Namespace de l'application et du monitoring."
  type        = string
  default     = "locatic"

  validation {
    condition     = can(regex("^[a-z0-9]([-a-z0-9]*[a-z0-9])?$", var.namespace))
    error_message = "Le namespace doit être un nom DNS Kubernetes valide."
  }
}

variable "storage_size" {
  description = "Capacité demandée pour la base SQLite."
  type        = string
  default     = "1Gi"
}

variable "storage_class_name" {
  description = "StorageClass minikube utilisée par le PVC."
  type        = string
  default     = "standard"
}
