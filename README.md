# 🚀 CopyBoost - Outil de copie haute performance

Application Windows de copie de fichiers développée avec **C#** et **.NET 8.0**, utilisant **Robocopy** pour des transferts ultra-rapides.


## 📱 Fonctionnalités

- 🚀 **Copie ultra-rapide** : Utilise Robocopy avec multi-threading
- 📁 **Fichiers et dossiers** : Copie de fichiers individuels ou dossiers entiers
- 🔄 **Mode Miroir** : Synchronisation parfaite source/destination
- 📊 **Progression en temps réel** : Barre de progression et logs détaillés
- 🛡️ **Gestion des erreurs** : Ignore les fichiers verrouillés si nécessaire
- 📝 **Logs complets** : Suivi détaillé de chaque opération
- ⚡ **Multi-threading** : Jusqu'à 128 flux parallèles
- 🎨 **Interface moderne** : Design sombre et épuré

---

## 📸 Captures d'écran

| Écran | Description |
|-------|-------------|
| <img src="captures/1.png" width="400"/> | **Interface principale** - CopyBoost en action |

---

## 🛠️ Prérequis

Avant de commencer, assurez-vous d'avoir installé :

| Outil | Version minimale | Téléchargement |
|-------|------------------|----------------|
| **.NET SDK** | 8.0 | [Télécharger](https://dotnet.microsoft.com/download) |
| **Visual Studio** | 2022 | [Télécharger](https://visualstudio.microsoft.com/) |
| **Git** | 2.30+ | [Télécharger](https://git-scm.com/) |

---

## 📥 Installation
---
### 1️⃣ Cloner le projet


### Via HTTPS
git clone https://github.com/Johanes-mg/CopyBoost.git


### Accéder au dossier
cd CopyBoost

---

### 2️⃣ Ouvrir dans Visual Studio

## Visual Studio
Lancer le programme

Sélectionnez le dossier CopyBoost puis CopyBoost.csproj

## Nettoyer
dotnet clean

## Restaurer les dépendances
dotnet restore

## Compiler en Release
dotnet build -c Release

## Compiler en Debug
dotnet build -c Debug

## Générer un exécutable unique sans dépendances .NET
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish

---

#### 📂 Où trouver l'executable Debug ?
CopyBoost\bin\Debug\net8.0-windows\CopyBoost.exe

#### 📂 Où trouver l'executable Release ? 
~CopyBoost\bin\Release\net8.0-windows\CopyBoost.exe

#### 📂 Où trouver l'executable Publish(executable simple) ? 
~CopyBoost\bin\Release\net8.0-windows\CopyBoost.exe

---

## Auteur

Johanès Falitiana

## Licence

MIT
