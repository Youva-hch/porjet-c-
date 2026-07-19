provider "kubernetes" {
  config_path    = pathexpand(var.kubeconfig_path)
  config_context = var.kube_context
}

resource "kubernetes_namespace_v1" "locatic" {
  metadata {
    name = var.namespace
    labels = {
      "app.kubernetes.io/part-of"    = "locatic"
      "app.kubernetes.io/managed-by" = "terraform"
    }
  }
}

resource "kubernetes_persistent_volume_claim_v1" "sqlite" {
  wait_until_bound = false

  metadata {
    name      = "locatic-sqlite"
    namespace = kubernetes_namespace_v1.locatic.metadata[0].name
    labels = {
      "app.kubernetes.io/name"       = "locatic"
      "app.kubernetes.io/component"  = "database"
      "app.kubernetes.io/managed-by" = "terraform"
    }
  }

  spec {
    access_modes       = ["ReadWriteOnce"]
    storage_class_name = var.storage_class_name

    resources {
      requests = {
        storage = var.storage_size
      }
    }
  }
}
