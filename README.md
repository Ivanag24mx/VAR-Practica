# VAR-Practica

Casa básica en Unity, sin muebles: **cochera, sala, 2 cuartos y baño**, con **2 apagadores de luz**.

## Planta (metros)

```
z=10 +--------+--------+----+--------+
     |        |Cuarto 1|Baño|Cuarto 2|
z=6  +--------+        |    |        |
     |        +--------+----+--------+  z=5
     |Cochera |          Sala         |
z=0  +--====--+-------------[ ]-------+
     x=0      x=4    x=8  x=10       x=14
```

- Portón de cochera de 3 m en la fachada y puerta principal a la sala.
- Puertas: cochera → sala, sala → cuarto 1, sala → baño, sala → cuarto 2.
- Muros de 2.8 m de alto, con techo.
- Una luz por espacio. **Apagador Sala** (junto a la puerta principal) y **Apagador Cochera** (junto a la puerta hacia la sala).

## Cómo abrirlo

1. Abre la carpeta con Unity Hub (Unity 6, `6000.0.x`; si tienes otra versión de Unity 6, acepta cambiar de versión).
2. La primera vez se crea sola la escena `Assets/VAR-Practica/Scenes/Casa.unity`. También puedes usar el menú **VAR-Practica → Crear escena de la casa**.
3. Dale **Play**.

> Si al dar Play sale un error del Input System, ve a **Edit → Project Settings → Player → Active Input Handling** y elige **Input System Package (New)** o **Both**; Unity se reinicia.

## Controles

| Acción | Tecla |
|---|---|
| Caminar | WASD / flechas |
| Mirar | Mouse |
| Apagar la luz | Acércate al apagador y presiona **E** (la luz vuelve a prenderse al alejarte) |

## Scripts

- `Scripts/Clase/Script_Moves.cs` (de la clase): movimiento del jugador con `ControlesCasa.inputactions` (acciones *Move* y *Look*).
- `Scripts/Clase/lightSwitch.cs` (de la clase): zona trigger frente a cada apagador, muestra el letrero y apaga las luces con **E**.
- `Audio/pajaros.mp3`: sonido ambiente en loop (objeto "Ambiente Pajaros").
- `ConstructorCasa.cs`: genera muros, pisos, techo, luces, el canvas del letrero y los apagadores. Clic derecho en el componente → *Construir casa* (o menú **VAR-Practica → Reconstruir casa**).
