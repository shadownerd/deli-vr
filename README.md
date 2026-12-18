# Deli VR

A VR tower-defence game I made in seven days for [VR Jam 2023](https://itch.io/jam/vr-jam-2023/rate/2141484), where the theme was "Special Delivery". Waves of enemy planes attack your turrets. The planes you shoot down drop upgrades, and you deliver those upgrades to the turrets you want to build up.

**[Download and play on itch.io](https://sahanr.itch.io/deli-vr)** (a PC VR build and an APK for Quest 2) · [More about it on my site](https://sahanrandula.com/deli_vr/)

## What is in this repository

This is the **gameplay code I wrote for the jam**, published for reading. It is not a complete Unity project: the game uses asset-store art, effects and audio packs, and a public jam starter template, none of which are mine to redistribute, so they are left out.

| Folder | What it holds |
|---|---|
| [`Scripts/Enemies`](Scripts/Enemies) | Enemy planes, the wave spawner with boss waves, and the rewards planes drop |
| [`Scripts/Towers`](Scripts/Towers) | Gun towers, bullets and rockets, damage and repairs |
| [`Scripts/Turrets`](Scripts/Turrets) | Spawning turrets and tracking their stats |
| [`Scripts/Buildings`](Scripts/Buildings) | The grid, the packages you deliver, and the drop system |
| [`Scripts/UI`](Scripts/UI) | Main menu, tutorial, and the win and lose states |

20 C# files, about 1,800 lines, written by hand in June 2023.

## Notes for the reader

This is jam code. It was written against a seven-day deadline, so it leans on singletons and inspector references, and it has no tests. I have left it as it shipped.

Built with Unity 2021.3, the XR Interaction Toolkit 2.3 and OpenXR. The scripts also use [DOTween](https://dotween.demigiant.com/) for animation.

## Licence

© 2023 Sahan Randula. All rights reserved. The code is published for reading and review; it is not open source.

More of my work: [sahanrandula.com](https://sahanrandula.com/)
