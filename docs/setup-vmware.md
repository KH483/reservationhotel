# Guide d'installation — VMware Workstation

Ce guide explique comment configurer l'environnement DevOps complet sur une VM Ubuntu dans VMware Workstation.

---

## 1. Configuration de la VM

**Recommandations VM Ubuntu 22.04 LTS :**
- RAM : 6 Go minimum (8 Go recommandé)
- CPU : 4 vCPUs
- Disque : 50 Go
- Réseau : NAT ou Bridged

---

## 2. Installation des outils

### Docker
```bash
sudo apt update
sudo apt install -y ca-certificates curl gnupg
sudo install -m 0755 -d /etc/apt/keyrings
curl -fsSL https://download.docker.com/linux/ubuntu/gpg | sudo gpg --dearmor -o /etc/apt/keyrings/docker.gpg
echo "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.gpg] https://download.docker.com/linux/ubuntu $(lsb_release -cs) stable" | sudo tee /etc/apt/sources.list.d/docker.list
sudo apt update
sudo apt install -y docker-ce docker-ce-cli containerd.io docker-compose-plugin
sudo usermod -aG docker $USER
newgrp docker
```

### kubectl
```bash
curl -LO "https://dl.k8s.io/release/$(curl -L -s https://dl.k8s.io/release/stable.txt)/bin/linux/amd64/kubectl"
sudo install -o root -g root -m 0755 kubectl /usr/local/bin/kubectl
```

### Minikube
```bash
curl -LO https://storage.googleapis.com/minikube/releases/latest/minikube-linux-amd64
sudo install minikube-linux-amd64 /usr/local/bin/minikube
minikube start --driver=docker --memory=4096 --cpus=2
```

### ArgoCD CLI
```bash
curl -sSL -o /usr/local/bin/argocd https://github.com/argoproj/argo-cd/releases/latest/download/argocd-linux-amd64
chmod +x /usr/local/bin/argocd
```

### .NET SDK 8
```bash
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt update
sudo apt install -y dotnet-sdk-8.0
```

---

## 3. Déploiement ArgoCD sur Minikube

```bash
# Installer ArgoCD
kubectl create namespace argocd
kubectl apply -n argocd -f https://raw.githubusercontent.com/argoproj/argo-cd/stable/manifests/install.yaml

# Attendre que les pods soient prêts
kubectl wait --for=condition=available --timeout=300s deployment/argocd-server -n argocd

# Récupérer le mot de passe admin initial
kubectl -n argocd get secret argocd-initial-admin-secret -o jsonpath="{.data.password}" | base64 -d

# Exposer l'interface ArgoCD
kubectl port-forward svc/argocd-server -n argocd 8443:443 &

# Accéder à : https://localhost:8443
# Login : admin / <mot de passe récupéré>
```

### Créer l'application ArgoCD
```bash
# Se connecter
argocd login localhost:8443 --username admin --password <MOT_DE_PASSE> --insecure

# Créer l'application (remplacer l'URL du repo)
argocd app create reservationhotel \
  --repo https://github.com/VOTRE_USERNAME/reservationhotel.git \
  --path k8s \
  --dest-server https://kubernetes.default.svc \
  --dest-namespace reservationhotel \
  --sync-policy automated \
  --auto-prune \
  --self-heal

# Vérifier
argocd app get reservationhotel
```

---

## 4. SonarQube local (optionnel)

```bash
docker run -d \
  --name sonarqube \
  -p 9000:9000 \
  -e SONAR_ES_BOOTSTRAP_CHECKS_DISABLE=true \
  sonarqube:community

# Accéder à : http://localhost:9000
# Login : admin / admin (changer au premier login)
```

---

## 5. Vérification finale

```bash
# Vérifier les pods
kubectl get pods -n reservationhotel

# Accéder à l'application
minikube service reservationhotel-service -n reservationhotel

# Accéder à Grafana
minikube service grafana-service -n reservationhotel

# Vérifier les métriques
curl http://$(minikube ip):$(kubectl get svc reservationhotel-service -n reservationhotel -o jsonpath='{.spec.ports[0].nodePort}')/metrics
```
