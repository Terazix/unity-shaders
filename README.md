# Shaders Unity

![L'eau et l'herbe dans la scène de démo](apercu.jpg)

Projet de shaders fait à deux en une semaine, en troisième année à GTech (janvier 2026). On a monté une petite scène jouable avec Unity 6 et URP pour montrer les effets en mouvement.

## Ma partie

L'eau, faite avec Shader Graph. Elle a des vagues, de la réfraction et de l'écume là où elle touche les rochers. Chaque effet est dans son propre sub-graph, dans `Assets/Scenes/WaterShader`.

J'ai aussi fait l'effet de distorsion, et modifié les shaders d'herbe et de feuilles du pack Anime Trees pour les adapter à la scène.

Lukas s'est occupé du personnage et des autres effets : slash, fumée, rayon et dissolve. On a travaillé tous les deux sur les effets d'impact.

## Lancer le projet

Le plus simple est de télécharger `Build.zip`, qui contient la démo compilée pour Windows. Il y a aussi une vidéo dans `Shader-Video.zip`.

| Touche | Action |
|---|---|
| ZQSD | Se déplacer |
| Maj | Courir |
| A | Dash |
| Clic gauche / droit | Attaque légère / lourde |
| E | Sort |

Les modèles, les animations, l'herbe et les arbres viennent de packs externes que je ne peux pas republier. Ils ne sont pas dans le dépôt, donc les scènes seront incomplètes si on ouvre le projet dans Unity (6000.1.17f1).
