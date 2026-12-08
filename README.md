# Fungiiiii

Fungiiiii est un jeu 3D. Le joueur explore une forêt, cueille des ressources et
capture des champignons au filet. Avec ce qu'il récolte, il fait grandir un
réseau fongique autour de sa Champimaison.

Le jeu est fait avec **Unity 6.3 LTS** et **C#**. Les modèles 3D sont créés
dans **Blender**.

## Installer le projet

1. Installez **Unity Hub**, puis l'éditeur **6000.3.21f1**. Prenez exactement
   cette version : c'est celle de `ProjectSettings/ProjectVersion.txt`.
2. Installez **Git**, **Git LFS** et **jq**.
3. Clonez le dépôt, puis lancez une seule fois :

   ```bash
   ./scripts/setup.sh
   ```

   Ce script active les hooks git, Git LFS et l'outil de fusion des scènes
   Unity. Lisez ce qu'il affiche : il indique ce qui manque.
4. Dans Unity Hub, ouvrez le dossier du dépôt avec *Add project from disk*.

## Lancer le jeu

Ouvrez la scène `Assets/Scenes/Menu/MainMenu.unity`, puis cliquez sur *Play*.
Le jeu démarre sur l'écran d'accueil.

Chaque fonctionnalité a aussi sa scène de test dans `Assets/Scenes/Prototype/`.

## Contribuer

Vous arrivez dans l'équipe ? Commencez par [`docs/demarrer.md`](./docs/demarrer.md).
Cette page explique tout, du ticket jusqu'au merge.

Les règles principales :

- Chaque ticket a sa branche, créée depuis `develop`. On ne travaille jamais
  directement sur `develop` ni sur `main`.
- Une nouvelle fonctionnalité commence par une note de design. Joaquim et Hugo
  la valident avant que le code commence.
- Chaque fonctionnalité a sa doc dans [`docs/features/`](./docs/features). Elle
  décrit ce que fait la fonctionnalité et comment la tester.
- Le code est écrit en anglais. La documentation et les descriptions de PR sont
  écrites en français.
- Aucun texte vu par le joueur n'est écrit en dur dans le code. Il passe par le
  système de traduction.
- Les modèles 3D entrent dans le dépôt au format `.fbx`. Les fichiers `.blend`
  restent sur la machine de l'artiste.
- Les PR visent `develop`. Un autre développeur teste la branche dans Unity
  avant de l'approuver.

## Documentation

| Sujet | Où le trouver |
|---|---|
| Premier ticket, pas à pas | [`docs/demarrer.md`](./docs/demarrer.md) |
| Workflow de l'équipe | [`docs/workflow.md`](./docs/workflow.md) |
| Commandes git | [`docs/git-cheatsheet.md`](./docs/git-cheatsheet.md) |
| Tests manuels communs | [`docs/playbook-tests.md`](./docs/playbook-tests.md) |
| Assets 3D | [`docs/art-pipeline.md`](./docs/art-pipeline.md) |
| Création du projet Unity | [`docs/unity-init.md`](./docs/unity-init.md) |
| Règles pour Claude | [`CLAUDE.md`](./CLAUDE.md) |
| Documentation générale | [Confluence](https://fungiiiii.atlassian.net/wiki/spaces/docs/overview?homepageId=950451) |

Les tâches sont suivies dans **ClickUp**.
