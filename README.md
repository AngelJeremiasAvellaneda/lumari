<div align="center">

<img src="Assets/Images/Portada.png" alt="Lúmari Banner" width="100%"/>

# ✨ LÚMARI
### *Aventura Narrativa de Exploración, Puzzles Ambientales y Conciencia Ecológica*

> **«Salvar el mundo no significa vencer a un enemigo, sino recuperar el equilibrio entre civilización y naturaleza»**

<br/>

![Unity](https://img.shields.io/badge/Motor-Unity%206%20URP-black?style=for-the-badge&logo=unity&logoColor=white)
![CSharp](https://img.shields.io/badge/Lenguaje-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Platform](https://img.shields.io/badge/Plataforma-PC%20Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![Status](https://img.shields.io/badge/Estado-En%20Desarrollo-A78BFA?style=for-the-badge)
![License](https://img.shields.io/badge/Institución-Universidad%20Continental-F8C978?style=for-the-badge)

</div>

---

## 🌿 ¿Qué es Lúmari?

**Lúmari** es una aventura narrativa de exploración y puzzles ambientales ambientada en un mundo bioluminiscente. El jugador encarna a **Nilo**, un joven Lumari que descubre que la oscuridad que marchita los bosques, mares y cielos no es un enemigo externo: es consecuencia directa del consumo desmedido de energía de su propia civilización.

Para salvar su hogar, Nilo no destruye enemigos. **Restaura el equilibrio.**

<br/>

<div align="center">
<img src="Assets/Images/Escenarios.png" alt="Escenarios de Lúmari" width="90%"/>
</div>

---

## 🎮 Jugabilidad

<div align="center">
<img src="Assets/Images/Jugabilidad.png" alt="Jugabilidad" width="90%"/>
</div>

<br/>

### Pilares de Diseño

| 💜 Empatía antes que Combate | 🌍 Narrativa Ambiental | ✨ Estética Pastel-Bioluminiscente | 🔮 Puzzles Reflexivos |
|:---:|:---:|:---:|:---:|
| Sin armas. El poder de Nilo es observar, iluminar y asistir a las criaturas de cada bioma. | El mundo reacciona y recuerda tus decisiones. Restaurar un santuario transforma visualmente el paisaje. | Paleta pastel (lavanda, crema, menta) con acentos bioluminiscentes que guían al jugador. | Luz, reflejos, cristales cromáticos y cooperación con criaturas elementales. |

### Controles (PC)

```
  W / A / S / D   →  Mover         SHIFT  →  Correr
  ESPACIO         →  Saltar        CTRL   →  Agacharse / Sigilo
  E               →  Interactuar   ESC    →  Pausa
  Clic Izquierdo  →  Habilidad Lumínica
```

---

## 🌱 Alineación con los ODS

<div align="center">
<img src="Assets/Images/ODS.png" alt="Objetivos de Desarrollo Sostenible" width="85%"/>
</div>

<br/>

Lúmari traduce los dilemas ecológicos contemporáneos en mecánicas tangibles y consecuencias visuales inmediatas:

| ODS | Enfoque | Traducción en el juego |
|:---:|:---|:---|
| **15** *(Principal)* Vida de Ecosistemas | Conservación y restauración de biodiversidad | Nilo purifica biomas afectados por sobreexplotación lumínica |
| **6** Agua Limpia | Protección de recursos hídricos | Aguas turbias en el Mar de los Océanos afectan a Nyla y Eirian |
| **7** Energía No Contaminante | Uso responsable de fuentes energéticas | La energía «limpia» colapsa si se extrae más rápido de lo que se regenera |
| **12** Consumo Responsable | Reducción del desperdicio | La Noche de Luces simboliza el hiperconsumo; cambiar la costumbre es la solución |
| **13** Acción por el Clima | Mitigación del impacto civilizatorio | La expansión de la oscuridad muestra cómo las acciones locales alteran el equilibrio global |

---

## 🎬 Videos del Proyecto

<div align="center">

[![Playlist YouTube](https://img.shields.io/badge/YouTube-Demo%20y%20Trailer-FF0000?style=for-the-badge&logo=youtube&logoColor=white)](https://youtube.com/playlist?list=PLdOuFjFzZK1A&si=R6PnWBLEMANlMTsd)

</div>

La playlist oficial incluye el **video de demostración** y el **trailer** del juego.

---

## 🏗️ Estado Actual del Proyecto

El juego cuenta actualmente con **2 mapas jugables** (más el Menú Principal):

| Escena | Descripción |
|:---|:---|
| 🏠 **Menú Principal** (`MainMenu`) | Pantalla de inicio con música ambiental, acceso a nueva partida y ajustes |
| 🌿 **Campo Verde** (`Scene1`) | Mapa luminoso y colorido donde Nilo explora libremente, interactúa con las criaturas de su mundo (Nyla, Mossu, Nébura, Aya) y descubre un **Portal** que lo teletransporta al segundo mapa |
| 🌑 **Bosque Oscuro** (`Scene1_Forest`) | Territorio corrompido por Umbra. Nilo debe localizar y activar los **4 cristales cromáticos** distribuidos por el bosque para derrotar a Umbra y restaurar el equilibrio |

```
  🌿 Campo Verde  ──[ Portal ]──▶  🌑 Bosque Oscuro
  Exploración y                    Sigilo, cristales
  criaturas amigables              y enfrentamiento con Umbra
```

> Las escenas de `Tester/` fueron usadas para validar los modelos 3D de las criaturas y mecánicas de NPCs antes de integrarlas a los mapas principales.

---

## 🗺️ Los 6 Biomas *(diseñados, 1 implementado)*

| Bioma | Elemento | Estado Corrupto | Criaturas | Estado |
|:---|:---:|:---|:---|:---:|
| 🌲 Bosque Luminoso | Luz | Plantas sin brillo, senderos oscuros | Lunari, Aya, Sira | ✅ Implementado |
| 🌋 Tierras de Magma | Tierra | Grietas, erupciones y ceniza densa | Corel, Thalo | 📌 Planificado |
| 🌊 Mar de los Océanos | Agua | Agua turbia, manchas oscuras | Nyla, Eirian | 📌 Planificado |
| ☁️ Cielos Errantes | Viento | Tormentas persistentes, vientos erráticos | Nébura, Orli | 📌 Planificado |
| 🌳 Bosque Ancestral | Vida | Flora mutante que bloquea caminos | Bruma, Mossu, Elaris | 📌 Planificado |
| 🌑 El Abismo | Oscuridad | Condensación de Umbra | Umbra | 📌 Planificado |

---

## 🛠️ Stack Técnico

| Área | Herramienta |
|:---|:---|
| Motor | Unity 6 (Universal Render Pipeline) |
| Programación | C# (.NET) |
| Modelado 3D | Blender (.fbx / .glb) |
| Arte y UI | Adobe Photoshop / Figma |
| Control de Versiones | GitHub — Git Flow por ramas |
| Gestión de Proyecto | Trello (Kanban) + Figma (GDD) |

---

## 👥 Equipo de Desarrollo

| Integrante | Rama | Responsabilidad |
|:---|:---:|:---|
| **Angel Addair Jeremias Avellaneda** | `feature/angel` | Arquitectura Unity, shaders de cristales, integración de biomas, coordinación técnica |
| **Luis Rojas Lopez** | `feature/luis` | Diseño de niveles, segundo mapa con NPCs, lógica de escenas |
| **Eduardo Rojas Rivas** | `feature/eduardo` | Modelado 3D en Blender, diseño de personajes y criaturas |
| **Jeremy Perez Valenzuela** | `feature/jeremy` | Integración de assets, mecánicas de criaturas y documentación |

---

## 📋 Gestión del Proyecto

<div align="center">
<img src="Assets/Images/Trello.jpeg" alt="Tablero Trello" width="47%" style="margin-right:4px"/>
<img src="Assets/Images/GddFigma.png" alt="GDD en Figma" width="47%"/>
</div>

<br/>

### 🗓️ Hoja de Ruta

```
✅  Fase 1 — Preproducción y GDD           [Completado]
🔄  Fase 2 — Prototipo Jugable (MVP)       [En Progreso]
⏳  Fase 3 — Vertical Slice (Demo 15 min)  [Próximo Hito]
📌  Fase 4 — Producción 6 Biomas + Beta   [Planificado]
```

---

## 🔗 Enlaces Oficiales

<div align="center">

[![GitHub](https://img.shields.io/badge/GitHub-Repositorio-181717?style=for-the-badge&logo=github)](https://github.com/AngelJeremiasAvellaneda/lumari)
[![Figma](https://img.shields.io/badge/Figma-GDD%20Interactivo-F24E1E?style=for-the-badge&logo=figma&logoColor=white)](https://www.figma.com/board/cEuqGbSI7RTjUKDgoWyYe3/L%C3%9AMARI--GAME-DESIGN-DOCUMENT)
[![Trello](https://img.shields.io/badge/Trello-Tablero%20Kanban-0052CC?style=for-the-badge&logo=trello&logoColor=white)](https://trello.com/b/mRDyB8W2)
[![Canva](https://img.shields.io/badge/Canva-Pitch%20Deck-00C4CC?style=for-the-badge&logo=canva&logoColor=white)](https://canva.link/rj2jkcytdfOybwb)

</div>

---

<div align="center">

**Universidad Continental** — Proyecto Integrador de Desarrollo de Videojuegos  
*Versión 2.0 · Unity 6 URP · Diciembre 2026*

<br/>

*«La luz no se posee, pequeño Lumari... se comparte.»*  
— **Nébura**

</div>
