# 🪰 The last fly


> Una mosca, una trampa dulce y una casa de la que hay que huir.

<img width="702" height="436" alt="Captura de pantalla 2026-12-03 014925" src="https://github.com/user-attachments/assets/3834204e-dc17-4126-9445-8909c0760624" />

## 📖 Historia

Una mosca es atraída hacia un hogar por el dulce aroma de una trampa. Al ver a su familia y amigos caer en ella, recapacita e intenta escapar a marchas forzadas de la casa, pero no lo tendrá nada fácil.

## 🎮 Sobre el juego

Juego de habilidad en **2.5D** (entornos en 3D vistos de lado) en el que controlas a una mosca que vuela a impulsos, esquiva peligros domésticos y se abre paso a saliva y a teletransportes hasta alcanzar la salida de cada nivel.

### Mecánicas

- **Vuelo a impulsos**: cada aleteo empuja a la mosca hacia arriba, con animación, partículas y sonido. La gravedad hace el resto.
- **Movimiento lateral** para esquivar y colocarse.
- **Disparo de saliva** con munición limitada y cadencia de disparo. Las balas se reutilizan con un *object pool*.
- **Blink**: un teletransporte corto hacia delante, con fundido a negro en pantalla y tiempo de recarga.
- **Vida e invulnerabilidad**: tras recibir daño, la mosca parpadea en rojizo y es invulnerable unos segundos.
- **Objetos recogibles** de munición y de curación.
- **Peligros**:
  - Enemigos que mueren a balazos.
  - Obstáculos que se desplazan, giran, crecen y se encogen.
  - Arañas colgantes que se balancean de lado a lado.
- **Cámara dinámica** (Cinemachine): se acerca cuando el jugador se queda quieto unos segundos.
- **Audio**: música de fondo que continúa entre escenas, mezclador con volumen general, de música y de efectos (se guarda entre partidas) y menú de pausa.

### Objetivo

Llegar a la plataforma de salida de cada nivel con vida suficiente. Si la vida llega a cero, pierdes el control de la mosca.

## 🕹️ Controles

| Acción | Tecla |
|---|---|
| Aletear / impulso | `Espacio` |
| Moverse | `A D` |
| Disparar saliva | `Click Izquierdo` |
| Blink | `Q` |
| Pausa | `Esc` |

Los controles se definen con el **Input System** y se pueden cambiar en el Inspector del jugador.

## 🛠️ Tecnologías

- **Unity** (versión: _completar_) y **C#**
- **Input System** para los controles
- **Cinemachine** para la cámara
- **DOTween** para obstáculos y efectos
- **Audio Mixer** de Unity para los volúmenes
- **Unity UI** para los menús

## ▶️ Cómo ejecutarlo

1. Clona el repositorio:
   ```bash
   git clone https://github.com/[usuario]/[repositorio].git
   ```
2. Abre la carpeta con **Unity Hub**, usando la versión de Unity indicada arriba.
3. Comprueba que **DOTween** está importado y configurado (*Tools → Demigiant → DOTween Utility Panel → Setup DOTween*). Si falla, se descarga gratis desde la Asset Store.
4. Abre la escena del menú principal (_completar nombre_) y pulsa **Play**.

## 🧩 Scripts principales

| Script | Qué hace |
|---|---|
| `PlayerMovement` | Impulso, movimiento lateral, disparo, blink y animación de aleteo |
| `PlayerShooting` | Munición, cadencia y lanzamiento de las balas |
| `PlayerHealthManager` | Vida, daño, curación e invulnerabilidad temporal |
| `CollisionManager` | Reacciones del jugador a bombas, explosiones, pickups y aterrizaje |
| `BulletController` | Vida de la bala, impactos y partículas |
| `BombController` | Explosión de las bombas |
| `EnemyHeathManager` | Vida y muerte de los enemigos |
| `ObjectPool` | Reutilización de balas |
| `MovingObstacle`, `FacingMovingObstacle` | Obstáculos que van y vuelven, el segundo orientándose hacia donde va |
| `RotatingObstacle` | Obstáculos que giran, configurables por eje |
| `IncrementalObject` | Obstáculos que crecen y se encogen |
| `IdleCameraZoom` | Acerca la cámara cuando el jugador está quieto |
| `MusicManager` | Música de fondo persistente entre escenas |
| `VolumeSettings` | Sliders de volumen conectados al Audio Mixer |
| `PauseMenu` | Menú de pausa de los niveles |

## 👤 Autoría

Creado por **Daniel Cuenca Calderón**.

## 🙏 Créditos

- Modelos 3D: Daniel Cuenca, Unity Asset Store, Dival_830
- Música y efectos de sonido: Free Sounds
