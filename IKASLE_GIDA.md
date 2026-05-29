# Unity ariketa gidatua

Data: 2026-05-29
Proiektua: D:/Unity-Projects/MCP-3D-Test

Dokumentu hau ikasle batek irakurri eta hemen egin den guztia pausoz pauso errepikatzeko pentsatuta dago.

## 1. Eszenaren oinarrizko egitura

Eszena txukunago egoteko, hiru talde nagusi erabili dira:
- `--Environment--`
- `--Player--`
- `--Collectibles--`

Barruko objektuak honela antolatu dira:
- `--Environment--` barruan: `Ground`
- `--Player--` barruan: `PlayerCharacter`
- `--Collectibles--` barruan: `Coin_01`, `Coin_02`, `Coin_03`, `Coin_04`, `Coin_05`, `Coin_06`

## 2. Ground eta Player

### Zer egin behar da
- Ground sortu `Cube` batekin.
- Eskala ezarri: `(20, 0.5, 20)`.
- Posizioa ezarri: `(0, 0, 0)`.
- `GroundMaterial` izeneko material berde iluna sortu eta Ground-i esleitu.
- Player sortu `Capsule` batekin.
- Posizioa ezarri: `(0, 1.5, 0)`.
- `PlayerMaterial` izeneko material urdina sortu eta Player-ri esleitu.
- Player-i `Player` etiketa jarri.
- Player-i `Rigidbody` gehitu eta biraketa guztia blokeatu.

### Erabilitako prompt-a
"Create a ground plane for our game. Use a Cube scaled to (20, 0.5, 20) positioned at the origin. Create a dark green material called \"GroundMaterial\" and apply it to the ground. Name the GameObject \"Ground\". Next, create a player character using a Capsule. Position it at (0, 1.5, 0) so it sits on top of the ground. Create a blue material called \"PlayerMaterial\" and apply it. Name the GameObject \"Player\" and tag it as \"Player\". Add a Rigidbody component with constraints: freeze rotation on all axes."

### Screenshot-a

![Ground eta Player emaitza](Docs/ground-player-result.png)

## 3. Collectible txanponak

### Zer egin behar da
- 6 `Sphere` sortu.
- Eskala ezarri guztiei: `(0.5, 0.5, 0.5)`.
- `CoinMaterial` izeneko material horixka/urre kolorekoa sortu eta guztiei esleitu.
- Izenak jarri: `Coin_01` → `Coin_06`.
- `Collectible` etiketa eman guztiei.
- `SphereCollider` gehitu eta `isTrigger = true` jarri.

### Gutxi gorabeherako posizioak
- `Coin_01`: `(-6, 0.5, -6)`
- `Coin_02`: `(-3, 0.5, 4)`
- `Coin_03`: `(0, 0.5, -2)`
- `Coin_04`: `(3, 0.5, 5)`
- `Coin_05`: `(6, 0.5, -4)`
- `Coin_06`: `(0, 0.5, 7)`

### Erabilitako prompt-a
"Create 6 collectible objects using Spheres scaled to (0.5, 0.5, 0.5). Scatter them around the ground plane at these approximate positions. Create a gold/yellow material called \"CoinMaterial\" and apply it to all of them. Name them \"Coin_01\" through \"Coin_06\". Tag each one as \"Collectible\". Add a SphereCollider to each and set isTrigger to true."

### Screenshot-a

![Collectible txanponen emaitza](Docs/collectibles-result.png)

## 4. Kamera isometrikoa

### Zer egin behar da
- Main Camera `orthographic` modura aldatu.
- Kamera isometriko baten antzera jarri:
  - Rotazioa: `X=35.264`, `Y=45`, `Z=0`
- Kamera Ground-planoa enkoadratuta gera dadin doitu.

### Erabilitako prompt-a
"Change the camera framing so that it's isometric with the ground plane framed"

### Screenshot-a

![Kamera isometrikoaren emaitza](Docs/isometric-camera-result.png)

## 5. PlayerMovement scripta

### Zer egin behar da
- `PlayerMovement.cs` izeneko script-a sortu.
- `Rigidbody` duen objektuari lotu.
- `Input System` berria erabili.
- `Rigidbody.MovePosition` erabili mugimendurako.
- `moveSpeed` eremu serializatua gehitu, balio lehenetsia `5f` izanik.

### Onartutako kontrolak
- Teklatua: WASD
- Teklatua: Arrow Keys
- Gamepad: Left Stick
- Gamepad: D-Pad

### Erabilitako prompt-a
"Create a C# script called PlayerMovement that handles basic player movement. Make it work with the new Unity Input System. Move the player using Rigidbody.MovePosition in FixedUpdate. Include a serialized field for move speed with a default of 5f. Attach the script to the Player GameObject."

### Screenshot-a

![PlayerMovement emaitza](Docs/player-movement-result.png)

## 6. Collectible scripta

### Zer egin behar da
- `Collectible.cs` script-a sortu.
- 6 coin objektuei lotu.
- Jokalaria trigger barrura sartzen denean:
  - coin-a suntsitu
  - scorea handitu
  - scorea kontsolan erakutsi
- `CompareTag("Player")` erabili jokalaria dela egiaztatzeko.
- `static int score` erabili, coin guztiek puntuazioa partekatzeko.

### Erabilitako prompt-a
"Create a C# script called Collectible that handles coin pickup. When the player enters the trigger collider, destroy the collectible and increment a score. Use a static int for the score so all collectibles share it. Log the current score to the console with Debug.Log when a coin is collected. Use CompareTag(\"Player\") to verify it's the player. Attach this script to all six Coin objects."

### Screenshot-a

![Collectible script emaitza](Docs/collectible-script-result.png)

## 7. Screenshot-ak

Atal honetan ere irudi nagusi guztiak txertatuta geratu dira. Input System konfigurazioaren irudia behean dago:

![Input System konfigurazioaren emaitza](Docs/input-system-config-result.png)

Karpeta honetan daude gainera irudi guztiak:
- `Docs/ground-player-result.png`
- `Docs/collectibles-result.png`
- `Docs/isometric-camera-result.png`
- `Docs/player-movement-result.png`
- `Docs/collectible-script-result.png`
- `Docs/input-system-config-result.png`

## 8. Oinarrizko scriptak

### PlayerMovement
- Mugimendua `FixedUpdate` barruan irakurtzen da.
- Input-ak binding anitzekin bateratzen dira.
- Gamepad-a hobeto funtzionatzeko `leftStick`, `dpad` eta joystick gehigarri bat erabili dira.

### Collectible
- Trigger bidez coin pickup kudeatzen du.
- Jokalaria balidatzen du `CompareTag("Player")` erabiliz.
- Coin bat biltzean `Debug.Log` bidez scorea erakusten du.

## 9. Amaierako egitura

Hau da azken antolaketa logikoa:
- `--Environment--`
  - `Ground`
- `--Player--`
  - `PlayerCharacter`
- `--Collectibles--`
  - `Coin_01` ... `Coin_06`

## 10. Oharrak

- Zenbait objektu berrizendatu dira eszena argiago geratzeko.
- Dokumentazio honetan lehenago zeuden test-zerrenda luzeak kendu dira, eta ordez, ikasle batek zuzenean errepika dezakeen gida bakarra utzi da.