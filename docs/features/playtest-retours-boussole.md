# Retours du playtest du 04/12 : maison sur la boussole, munitions, troncs, graine

- **Ticket ClickUp :** aucun. Retours de Hugo (owner) après un playtest, traités comme les précédents sans ticket. Écart volontaire au workflow, à noter dans la PR.
- **Note de design validée :** aucune sous-tâche de validation. Hugo a choisi chaque point le 04/12, en conversation (voir « Décisions »).
- **Branche :** `feat/playtest-retours-boussole`
- **Auteur :** Hugo Bernier
- **Statut :** En cours. Compilé et testé avec l'Editor Unity 6000.3.21f1 en batchmode le 04/12 : EditMode 389/389, PlayMode des fixtures touchées 29/29. Rien n'a encore été regardé à l'écran.

## Docs précédents

- [boucle-playtest](./boucle-playtest.md) — la boussole montre aussi une maison sur la Champimaison ; la case du lance-pierre montre le nombre de cailloux ; l'objectif « Plante la graine » devient « Plante la graine dans un trou de terre ».
- [spongeus-fougere](./spongeus-fougere.md) — le Champonge ne marche plus en ligne droite à travers les troncs : il s'arrête contre eux et glisse sur le côté.

## Ce que fait la feature

**Boussole**

- [ ] Tant que la graine n'est pas plantée, la boussole ne montre que le « ! » jaune de l'objectif.
- [ ] Une fois la graine plantée, une petite maison crème reste sur la bande de la boussole, à l'endroit de la Champimaison, quel que soit l'objectif. Comme le « ! », elle reste collée au bord de la bande quand la Champimaison est derrière le joueur.
- [ ] Le « ! » continue de montrer l'objectif du moment (la fougère pleine la plus proche tant qu'il manque de l'eau, par exemple). Quand l'objectif est la Champimaison elle-même, le « ! » disparaît : la maison seule la montre.

**Munitions**

- [ ] Dans la barre rapide, la case du lance-pierre montre en bas à droite le nombre de cailloux du sac, à la place du nombre d'une pile (le lance-pierre ne s'empile pas). Le nombre suit chaque tir et chaque ramassage.
- [ ] À 0, le nombre reste affiché, en rouge terne.
- [ ] Les autres cases (cailloux compris) ne montrent pas de compteur de munitions.
- [ ] Une autre arme (un arc plus tard) aura le même compteur sans code de plus : il suffit de lui donner sa munition dans son asset d'objet.

**Troncs et rochers**

- [ ] Les champignons sauvages (Champonge, Champoule) ne traversent plus les troncs d'arbres, l'arbre géant ni les gros rochers : en se promenant, en allant boire ou en fuyant, ils s'arrêtent contre eux et glissent sur le côté.
- [ ] Bloqué contre un tronc pendant sa promenade, un champignon choisit un autre point au lieu de pousser contre.
- [ ] Les compagnons qui suivent le joueur font de même ; quand ils sont trop loin, ils réapparaissent derrière le joueur comme avant.
- [ ] Les champignons se croisent entre eux et passent à travers le joueur, comme avant. Le sol, même en pente, ne les arrête pas.

**Graine**

- [ ] L'objectif « Plante la graine » devient « Plante la graine dans un trou de terre » (en anglais « Plant the seed in a hole in the ground »).

## Hors périmètre

- L'icône de maison est une forme dessinée par le code, comme les autres marques de l'interface ; l'icône définitive est à faire par un humain (Charte IA).
- Le compteur de munitions n'apparaît que dans la barre rapide, pas dans les cases de l'inventaire.
- Pas de NavMesh : un champignon fuyant droit sur un tronc reste contre lui jusqu'à ce qu'il se calme ; il ne cherche pas de chemin pour le contourner.
- Un champignon qui apparaît dans un tronc n'est pas déplacé ; il peut en sortir, pas y rentrer.

## Implémentation

| Partie | Fichiers |
|---|---|
| Maison sur la boussole | `Runtime/UI/Compass.cs` (`homeMark`, `IsHomeShown`, `HomePosition`, `Bind` prend la Champimaison) ; `Runtime/UI/HouseMarkGraphic.cs` (nouveau) ; `Runtime/Game/ObjectiveTarget.cs` (`Home`) ; `GameBootstrap.cs` ; `Compass.prefab` (objet `Home`) |
| Munitions | `Runtime/Core/ItemDefinition.cs` (`ammunition`) ; `Runtime/UI/AmmoCount.cs` (nouveau) ; `HotbarSlot.cs` (`Show` reçoit l'inventaire, `Ammo`) ; `Hotbar.cs` (`View`) ; `HotbarSlot.prefab` (objet `Ammo`) ; `Assets/Data/Items/Slingshot.asset` (munition : caillou) ; `GameBootstrap.cs` (le lance-pierre tire la munition de son objet) |
| Troncs et rochers | `Runtime/World/WalkObstacles.cs` (nouveau, avec `IWalker`) ; `Runtime/Capture/WildMushroom.cs` (`MoveTo`) ; `Runtime/Companions/Companion.cs` (`Update`) |
| Graine | `UI_fr.asset`, `UI_en.asset` (entrée `objective.plant_seed`) |

## Décisions

- **Une maison toujours visible, en plus du « ! »** (choix de Hugo, 04/12), plutôt qu'une maison à la place du « ! » seulement quand l'objectif est la Champimaison : le joueur retrouve toujours sa maison. Les deux marques ne se superposent jamais : à moins de 1 m de la Champimaison, l'objectif est elle, et la maison suffit.
- **Juste le nombre de munitions** (choix de Hugo), sans mini-icône de caillou : la case reste lisible. Taille 26 (texte courant), comme le nombre d'une pile.
- **La munition est une donnée de l'objet** (`ItemDefinition.ammunition`) : le compteur et le lance-pierre lisent la même, une seule source. Un arc n'aura qu'à nommer ses flèches.
- **« Dans un trou de terre »** (choix de Hugo) : reprend la description de la graine (« Plante-la dans un trou de terre »). « Trou de taupe » était plus imagé, mais aucune taupe ne se voit dans le jeu.
- **Les troncs arrêtent les champignons par un test de physique**, sans NavMesh : avant chaque pas, une sphère de la largeur du champignon est lancée à 30 cm du sol dans la direction du pas. Ce qui la touche bloque, sauf le sol (surface tournée vers le haut), les autres créatures (`IWalker`), le joueur et ce qui a un `Rigidbody`. Seuls les troncs (capsules des arbres du Terrain) et les rochers ont des colliders solides dans la forêt. Remplace la décision de [spongeus-fougere](./spongeus-fougere.md) : « Le Champonge marche en ligne droite, sans collider ni NavMesh ».

## Tests

### Automatisés (Unity Test Runner)

| Test | Mode | Couvre | Résultat |
|---|---|---|---|
| `CompassPlayModeTests.TheMark_IsInTheMiddle_FacingTheSeed_AndAtTheEdge_WithTheSeedBehind` | PlayMode | pas de maison avant la plantation. **Modifié** | ✅ |
| `CompassPlayModeTests.Planted_AHouse_StaysOnTheChampimaison_AndAloneShowsIt_WhenItIsTheObjective` | PlayMode | maison au milieu face à la Champimaison ; « ! » sur la fougère en plus ; maison seule quand l'objectif est la Champimaison | ✅ |
| `SlingshotPlayModeTests.TheSlingshotSlot_ShowsThePebblesLeft_InDullRedAtNone` | PlayMode | nombre de cailloux, baisse au tir, 0 en rouge terne, rien sur les autres cases | ✅ |
| `WalkObstaclesPlayModeTests.AStepAtATrunk_StopsAtItsSurface` | PlayMode | arrêt contre un tronc | ✅ |
| `WalkObstaclesPlayModeTests.AStepGrazingATrunk_SlidesAlongIt` | PlayMode | glisse sur le côté | ✅ |
| `WalkObstaclesPlayModeTests.TheGround_ItsOwnBody_AndOtherWalkers_DoNotBlock` | PlayMode | le sol, son propre corps et les autres créatures ne bloquent pas | ✅ |
| `WalkObstaclesPlayModeTests.AWildMushroom_FleeingAtATreeTrunk_DoesNotGoThroughIt` | PlayMode | un champignon sauvage qui fuit droit sur un tronc de la forêt ne le traverse pas | ✅ |

### Manuels (dans Unity)

| # | Étapes | Résultat attendu | OK |
|---|---|---|---|
| 1 | Ouvrir `Assets/Scenes/Game/Game.unity`, Play, passer l'intro. Regarder la boussole. | Le « ! » jaune seul, sur la graine. Pas de maison. | |
| 2 | Planter la graine, s'éloigner de 20 m et tourner sur soi. | Une petite maison crème reste sur la Champimaison ; derrière soi, elle colle au bord de la bande. Le « ! » montre une fougère tant qu'il manque de l'eau. | |
| 3 | Récupérer l'eau du palier. | Le « ! » disparaît, la maison reste. | |
| 4 | Fabriquer le lance-pierre, le mettre dans la barre rapide sans caillou. | En bas à droite de la case, « 0 » en rouge terne. | |
| 5 | Ramasser 3 cailloux, puis tirer une fois. | « 3 » en crème, puis « 2 ». | |
| 6 | Dans la brume, effrayer un Champonge près d'un tronc pour qu'il fuie vers lui. | Il s'arrête contre le tronc ou glisse sur le côté ; il ne passe jamais à travers. | |
| 7 | Suivre un Champonge qui se promène entre les arbres pendant une minute. | Il ne traverse aucun tronc ni rocher et ne reste pas collé contre l'un d'eux. | |
| 8 | Avec un compagnon, marcher en zigzag entre des arbres. | Il contourne les troncs en glissant ; trop loin, il réapparaît derrière le joueur. | |
| 9 | Avant de planter, lire l'objectif en haut à droite. | « Plante la graine dans un trou de terre », sur une ou deux lignes, sans dépasser du cadre. | |

## Limitations connues

- La maison et le compteur n'ont pas été regardés à l'écran : seulement vérifiés par les tests (valeurs, pas l'apparence).
- Un champignon qui fuit droit sur un tronc reste contre lui tant qu'il fuit ; la réapparition à 25 m continue de débloquer un Champonge coincé.
- Le test de la sphère tourne à chaque pas de chaque champignon qui bouge ; l'effet sur les FPS dans la brume n'a pas été mesuré.

## Modifié par
