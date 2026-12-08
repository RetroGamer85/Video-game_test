<p align="center">
  <img src="Docs/banner.png" alt="DAISY – Part 1" width="100%">
</p>

# DAISY – Part 1

*A first-person PS1-style horror game, made with Unity 6 by **Eclypse Interactive**.*
*Jeu d'horreur à la première personne au style PS1, fait avec Unity 6. 🇫🇷 Version française plus bas.*

> **Some doors should stay closed.**

Marck, aka **UrbexMarck45**, explores abandoned places for his followers. Tonight, he's chasing a legend: a psychiatric hospital, closed for years and lost deep in the woods.

They say a patient, **Daisy Marshall**, killed several doctors before the hospital shut down… and that she was left behind inside. Nobody ever saw her again. But something in there never left.

Flashlight in hand, search the offices, find the keys, read the forgotten files, and uncover what really happened inside these walls. And above all: don't get caught.

**Status:** 🚧 in development. A free playable demo is planned on itch.io: https://r3tro-gamer85.itch.io/daisy

---

## 🎮 Features (planned for the demo)

- First-person exploration in the dark, with only a flashlight
- Documents and archives to piece the story together
- Locked doors and keys to find
- A presence roaming the corridors
- Retro 90s look: low-poly models, pixel-art textures, low-resolution rendering, fog

## 🗺️ Roadmap

- [x] **Step 1 – PS1 atmosphere:** darkness, fog, flashlight, low-res rendering, post-processing
- [ ] **Step 2 – Interaction (E):** key pickup and locked door
- [ ] **Step 3 – Documents:** readable notes and journal
- [ ] **Step 4 – The presence:** patrol and chase

## ⌨️ Controls

| Action | Key |
|---|---|
| Move | WASD (QWERTY) / ZQSD (AZERTY) |
| Look | Mouse |
| Run | Shift |
| Flashlight | F |
| Interact | E *(in progress)* |
| Free the mouse | Esc |

## 🛠️ Tech

- **Engine:** Unity 6 (6000.6.10f1), Universal Render Pipeline (URP)
- **Input:** new Input System (`Keyboard.current` / `Mouse.current`)
- **PS1 look:** Render Scale 0.4 + Nearest-Neighbor upscaling, no anti-aliasing, Exponential Squared fog, vignette + film grain
- **3D models:** made in Blender (low-poly, 128×128 pixel-art textures)

## 📁 Project structure

```
Video-game_test/                      ← Unity project (this repository)
├── Assets/
│   ├── Scenes/
│   │   └── SampleScene.unity         – test corridor scene
│   ├── Script/
│   │   ├── FirstPersonPlayer.cs      – mouse look, movement, run, gravity, flashlight
│   │   ├── Interactable.cs           – base for anything the player can use with E
│   │   ├── Interactor.cs             – detects what the player looks at, presses E
│   │   └── PlayerInventory.cs        – keys and items picked up
│   ├── Settings/
│   │   ├── PC_RPAsset.asset          – URP quality (render scale, upscaling)
│   │   ├── PC_Renderer.asset
│   │   └── DefaultVolumeProfile.asset – post-processing
│   └── InputSystem_Actions.inputactions
├── Packages/                         – Unity packages list
└── ProjectSettings/                  – Unity project settings
```

3D source files (`.blend`) are kept outside this repository.

## 📓 Devlogs

Detailed notes for each step: what was done, the code explained, bugs and lessons learned.
- [Step 1 – PS1 atmosphere](Devlogs/devlog-etape-01-ambiance-ps1.md)

---

## 🇫🇷 Version française

> **Certaines portes devraient rester fermées.**

Marck, alias **UrbexMarck45**, explore des lieux abandonnés pour ses abonnés. Ce soir, il s'attaque à une légende : un hôpital psychiatrique fermé depuis des années, perdu au milieu des bois.

On raconte qu'une patiente, **Daisy Marshall**, y aurait tué plusieurs médecins avant que l'hôpital ne ferme… en l'abandonnant à l'intérieur. Personne ne l'a jamais revue. Mais quelque chose, là-dedans, n'est jamais parti.

**Statut :** 🚧 en développement. Une démo gratuite est prévue sur itch.io.
La structure du projet, les contrôles et la feuille de route sont détaillés plus haut. Le détail de chaque étape est dans le dossier `Devlogs/`.

---

## ⚖️ License

© 2026 MATHYAS AMOROS VAUCLAIRE [RetroGamer85] (Eclypse Interactive). All rights reserved.

The source code is published so people can **read it and learn from it**. It is licensed under the [PolyForm Strict License 1.0.0](https://polyformproject.org/licenses/strict/1.0.0): you may use it for **non-commercial** purposes only, and you may **not** redistribute it or publish modified versions.

The game's name, story, characters, 3D models, textures, sounds and other assets are **not** open source and may not be reused.

*Le code est visible pour apprendre, mais pas pour être copié, redistribué ou vendu. Le nom, l'histoire, les personnages et les assets du jeu sont protégés.*



Copyright (c) 2026 MATHYAS AMOROS VAUCLAIRE [RetroGamer85] (Eclypse Interactive). All rights reserved.

SOURCE CODE The source code in this repository is licensed under the PolyForm Strict License 1.0.0. Required Notice: Copyright (c) 2026 MATHYAS AMOROS VAUCLAIRE [RetroGamer85]

# Acceptance
In order to get any license under these terms, you must agree to them as both strict obligations and conditions to all your licenses.

# Copyright License
The licensor grants you a copyright license for the software to do everything you might do with the software that would otherwise infringe the licensor's copyright in it for any permitted purpose, other than distributing the software or making changes or new works based on the software.

# Patent License
The licensor grants you a patent license for the software that covers patent claims the licensor can license, or becomes able to license, that you would infringe by using the software.

# Noncommercial Purposes
Any noncommercial purpose is a permitted purpose.

# Personal Uses
Personal use for research, experiment, and testing for the benefit of public knowledge, personal study, private entertainment, hobby projects, amateur pursuits, or religious observance, without any anticipated commercial application, is use for a permitted purpose.

# Noncommercial Organizations
Use by any charitable organization, educational institution, public research organization, public safety or health organization, environmental protection organization, or government institution is use for a permitted purpose regardless of the source of funding or obligations resulting from the funding.

# Fair Use
You may have "fair use" rights for the software under the law. These terms do not limit them.

# No Other Rights
These terms do not allow you to sublicense or transfer any of your licenses to anyone else, or prevent the licensor from granting licenses to anyone else. These terms do not imply any other licenses.

# Patent Defense
If you make any written claim that the software infringes or contributes to infringement of any patent, your patent license for the software granted under these terms ends immediately. If your company makes such a claim, your patent license ends immediately for work on behalf of your company.

# Violations
The first time you are notified in writing that you have violated any of these terms, or done anything with the software not covered by your licenses, your licenses can nonetheless continue if you come into full compliance with these terms, and take practical steps to correct past violations, within 32 days of receiving notice. Otherwise, all your licenses end immediately.

# No Liability
As far as the law allows, the software comes as is, without any warranty or condition, and the licensor will not be liable to you for any damages arising out of these terms or the use or nature of the software, under any kind of legal claim.

# Definitions
The licensor is the individual or entity offering these terms, and the software is the software the licensor makes available under these terms.

You refers to the individual or entity agreeing to these terms.

Your company is any legal entity, sole proprietorship, or other kind of organization that you work for, plus all organizations that have control over, are under the control of, or are under common control with that organization. Control means ownership of substantially all the assets of an entity, or the power to direct its management and policies by vote, contract, or otherwise. Control can be direct or indirect.

Your licenses are all the licenses granted to you for the software under these terms.

Use means anything you do with the software requiring one of your licenses.

GAME ASSETS AND CONTENT The name "DAISY", the story, characters, 3D models, textures, images, sounds, music and all other non-code assets are NOT covered by the license above. All rights are reserved. They may not be copied, modified, redistributed or reused in any form without written permission from the author.
