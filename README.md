# 🏨 ReservationHotel — Chaîne DevOps Complète

Application de gestion de réservations hôtelières déployée avec une chaîne DevOps de bout en bout.

---

## 📐 Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        GitHub Repository                        │
│  main ◄── dev ◄── feat/* / bugfix/* / hotfix/*                 │
└──────────────────────────┬──────────────────────────────────────┘
                           │ push / PR
                           ▼
┌─────────────────────────────────────────────────────────────────┐
│                    GitHub Actions CI Pipeline                   │
│  1. Build & Test (.NET 8)                                       │
│  2. SonarQube (qualité du code)                                 │
│  3. DevSkim + OWASP (sécurité code & dépendances)              │
│  4. Docker Build + Trivy (scan image)                           │
│  5. Push image → Docker Hub                                     │
│  6. Update k8s/app-deployment.yml (nouveau tag)                 │
└──────────────────────────┬──────────────────────────────────────┘
                           │ commit k8s manifest
                           ▼
┌─────────────────────────────────────────────────────────────────┐
│                    ArgoCD (GitOps)                              │
│  Détecte le changement → Sync automatique → Kubernetes         │
└──────────────────────────┬──────────────────────────────────────┘
                           │ deploy
                           ▼
┌─────────────────────────────────────────────────────────────────┐
│              Kubernetes (Minikube / Cluster)                    │
│  Namespace: reservationhotel                                    │
│  ├── Deployment: reservationhotel-app (2 replicas)             │
│  ├── Deployment: sqlserver                                      │
│  ├── Deployment: prometheus                                     │
│  └── Deployment: grafana                                        │
└──────────────────────────┬──────────────────────────────────────┘
                           │ scrape /metrics
                           ▼
┌─────────────────────────────────────────────────────────────────┐
│              Prometheus + Grafana (Monitoring)                  │
│  Métriques : requêtes HTTP, uptime, mémoire                    │
│  Dashboard Grafana : http://localhost:3000                      │
└─────────────────────────────────────────────────────────────────┘
```

## 🛠️ Stack Technique

| Composant       | Technologie                        |
|-----------------|------------------------------------|
| Application     | ASP.NET Core 8 (C#, MVC)           |
| Base de données | SQL Server 2022                    |
| Conteneurisation| Docker                             |
| Orchestration   | Kubernetes (Minikube)              |
| CI/CD           | GitHub Actions                     |
| GitOps          | ArgoCD                             |
| Qualité code    | SonarQube                          |
| Sécurité        | Trivy, DevSkim, OWASP              |
| Monitoring      | Prometheus + Grafana               |

---

## 🚀 Lancement rapide (développement local)

### Prérequis
- Docker Desktop
- .NET SDK 8.0

### Avec Docker Compose
```bash
cd docker
docker compose up -d
```

L'application sera disponible sur : http://localhost:8080

### Sans Docker (développement)
```bash
dotnet restore
dotnet run
```

---

## ☸️ Déploiement Kubernetes

### 1. Démarrer Minikube
```bash
minikube start --memory=4096 --cpus=2
```

### 2. Appliquer les manifests
```bash
kubectl apply -f k8s/namespace.yml
kubectl apply -f k8s/secret.yml
kubectl apply -f k8s/sqlserver-deployment.yml
kubectl apply -f k8s/app-deployment.yml
kubectl apply -f k8s/monitoring.yml
```

### 3. Installer ArgoCD
```bash
kubectl create namespace argocd
kubectl apply -n argocd -f https://raw.githubusercontent.com/argoproj/argo-cd/stable/manifests/install.yaml
kubectl apply -f k8s/argocd-app.yml
```

### 4. Accéder aux services
```bash
minikube service reservationhotel-service -n reservationhotel
minikube service grafana-service -n reservationhotel
minikube service prometheus-service -n reservationhotel
```

---

## 🔐 Secrets GitHub Actions requis

| Secret              | Description                        |
|---------------------|------------------------------------|
| `DOCKER_USERNAME`   | Nom d'utilisateur Docker Hub       |
| `DOCKER_PASSWORD`   | Token Docker Hub                   |
| `SONAR_TOKEN`       | Token SonarQube                    |
| `SONAR_HOST_URL`    | URL du serveur SonarQube           |
| `ARGOCD_SERVER`     | Adresse du serveur ArgoCD          |
| `ARGOCD_PASSWORD`   | Mot de passe admin ArgoCD          |

---

## 📊 Endpoints

| Endpoint    | Description                        |
|-------------|------------------------------------|
| `/`         | Page d'accueil                     |
| `/health`   | Health check (Kubernetes probes)   |
| `/metrics`  | Métriques Prometheus               |

---

## 🌿 Stratégie Git

```
main        ← production (protégée)
dev         ← intégration
feat/*      ← nouvelles fonctionnalités
bugfix/*    ← corrections de bugs
hotfix/*    ← corrections urgentes en production
```

---

## 📁 Structure du projet

```
reservationhotel/
├── Controllers/          # Contrôleurs MVC
├── Models/               # Modèles de données
├── Services/             # Logique métier
├── Views/                # Vues Razor
├── Data/                 # Contexte BDD + Seeder
├── docker/               # Docker Compose + configs
│   ├── prometheus/
│   └── grafana/
├── k8s/                  # Manifests Kubernetes
├── .github/workflows/    # Pipelines CI/CD
├── Dockerfile
└── README.md
```
