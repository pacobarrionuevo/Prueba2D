---
```
local enemigo = script.Parent
local humanoide = enemigo:WaitForChild("Humanoid")
local raiz = enemigo:WaitForChild("HumanoidRootPart")

-- Daño al tocar a un jugador (puedes cambiar 25 por otro número o poner humanoideJugador.Health = 0)
for _, parte in ipairs(enemigo:GetDescendants()) do
	if parte:IsA("BasePart") then
		parte.Touched:Connect(function(hit)
			local personaje = hit.Parent
			if personaje and personaje ~= enemigo then
				local humanoideJugador = personaje:FindFirstChild("Humanoid")
				if humanoideJugador and humanoideJugador.Health > 0 then
					humanoideJugador.Health -= 25
					task.wait(0.5) -- Pequeña pausa para que no le quite vida 20 veces en un segundo
				end
			end
		end)
	end
end

-- Función para buscar al personaje más cercano
local function buscarObjetivo()
	local masCerca = nil
	local menorDistancia = math.huge

	for _, objeto in ipairs(workspace:GetChildren()) do
		local hum = objeto:FindFirstChild("Humanoid")
		local hrp = objeto:FindFirstChild("HumanoidRootPart")
		if objeto ~= enemigo and hum and hrp and hum.Health > 0 then
			local distancia = (hrp.Position - raiz.Position).Magnitude
			if distancia < menorDistancia then
				menorDistancia = distancia
				masCerca = hrp
			end
		end
	end

	return masCerca
end

-- Bucle principal: 1 minuto quieto, 1 minuto persiguiendo
while true do
	-- 1 minuto sin moverse
	humanoide:MoveTo(raiz.Position)
	task.wait(5)

	-- 1 minuto buscando y persiguiendo
	local tiempoFin = os.clock() + 60
	while os.clock() < tiempoFin do
		local objetivo = buscarObjetivo()
		if objetivo then
			humanoide:MoveTo(objetivo.Position)
		end
		task.wait(0.3)
	end
end
```


---
---
```
using UnityEngine;

public class Enemy : Character
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 3.5f;
    [SerializeField] private bool startFacingRight = true;
    [SerializeField] private Rigidbody2D rb;

    [Header("Daño al Player")]
    [SerializeField, Min(0f)] private float contactDamage = 20f;
    [SerializeField] private float damageCooldown = 1f;

    private bool isFacingRight;
    private float nextDamageTime;

    private new void Awake()
    {
        base.Awake();
        isFacingRight = startFacingRight;
        SyncScaleDirection();
    }

    private void FixedUpdate()
    {
        if (IsDead || rb == null) return;

        float direction = isFacingRight ? 1f : -1f;
        rb.velocity = new Vector2(direction * speed, rb.velocity.y);
    }

    public void SetDirection(bool faceRight)
    {
        isFacingRight = faceRight;
        SyncScaleDirection();
    }

    private void SyncScaleDirection()
    {
        Vector3 ls = transform.localScale;
        ls.x = Mathf.Abs(ls.x) * (isFacingRight ? 1f : -1f);
        transform.localScale = ls;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.collider);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        TryDamagePlayer(collision);
    }

    private void TryDamagePlayer(Collider2D targetCollider)
    {
        if (IsDead || Time.time < nextDamageTime) return;

        if (targetCollider.CompareTag("Player"))
        {
            Character playerCharacter = targetCollider.GetComponentInParent<Character>();
            if (playerCharacter != null && !playerCharacter.IsDead)
            {
                playerCharacter.TakeDamage(contactDamage);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }

    protected override void Die()
    {
        rb.velocity = Vector2.zero;
        gameObject.SetActive(false);
    }
}
```

---
# Clase 3/12/2026 LEVEL MANAGEMENT
<img width="1895" height="941" alt="image" src="https://github.com/user-attachments/assets/07f655a5-8770-43f2-a5c2-3a48af884fe5" />
<img width="1910" height="911" alt="image" src="https://github.com/user-attachments/assets/5a5048cf-c004-4ff0-8e9f-0017aba6531b" />

---
## Estructura de escenas y carpetas

En el proyecto se organizan las escenas dentro de `Assets/Scenes` y los scripts en `Assets/Scripts` (por ejemplo, en una subcarpeta `LevelManagement`)[cite: 1, 2].

* **Escenas en `Assets/Scenes`:**
  * `MainMenu`: pantalla inicial con el botón **EMPEZAR** para pasar a la selección de niveles[cite: 1].
  * `LevelSelection`: pantalla intermedia con los botones **LEVEL 1**, **LEVEL 2** y **LEVEL 3**[cite: 2].
  * `Level1` (renombrada desde `SampleScene`): escena de juego principal[cite: 1, 2].
* **Objetos típicos en las escenas de menú (`MainMenu` y `LevelSelection`):**
  * `Main Camera`
  * `Canvas` (con los `Button` correspondientes y su texto `TextMeshPro` hijo)
  * `EventSystem` (necesario para que los botones detecten clics)[cite: 1, 2]

> **Nota sobre `PlayerController`:** Si el jugador tiene `DontDestroyOnLoad(gameObject)`, evita colocarlo en las escenas de menú (`MainMenu` y `LevelSelection`) para no arrastrar un `Player` activo antes de entrar a un nivel.

---

## Scripts de gestión de escenas (`SceneManager`)

Para cambiar de escena por código se importa `UnityEngine.SceneManagement` y se llama a `SceneManager.LoadScene(...)`[cite: 3, 4].

### 1. `MainMenuUI.cs` (Escena `MainMenu`)
Gestiona el salto desde el menú principal hacia `LevelSelection`[cite: 1, 3].

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    private string levelSelectionStringName = "LevelSelection";

    public void GoToLevelSelection()
    {
        SceneManager.LoadScene(levelSelectionStringName);
    }
}
```

### 2. `LevelSelectionUI.cs` (Escena `LevelSelection`)
Gestiona la carga de cada nivel desde los tres botones de selección[cite: 2, 4].

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectionUI : MonoBehaviour
{
    private string level1 = "Level1";
    private string level2 = "Level2";
    private string level3 = "Level3";

    public void GoToLevel1()
    {
        SceneManager.LoadScene(level1);
    }

    public void GoToLevel2()
    {
        SceneManager.LoadScene(level2);
    }

    public void GoToLevel3()
    {
        SceneManager.LoadScene(level3);
    }
}
```

*(Consejo: si quieres cambiar el nombre de la escena directamente desde el Inspector de Unity sin tocar el código, puedes marcar los campos `string` con `[SerializeField]`.)*

---

## Paso clave 1: Añadir las escenas en Build Settings

Si una escena no está incluida en la lista de escenas de compilación, `SceneManager.LoadScene(...)` no podrá cargarla correctamente.

1. Abre **File > Build Settings...** (o **Build Profiles** en versiones recientes de Unity).
2. Asegúrate de tener guardadas las escenas (`MainMenu`, `LevelSelection` y `Level1`)[cite: 1, 2].
3. Arrastra las escenas desde la carpeta `Assets/Scenes` (en la ventana **Project**) hasta la lista **Scenes In Build** dentro de **Build Settings**[cite: 1, 2].
4. Verifica que los nombres escritos en los scripts (`"LevelSelection"`, `"Level1"`, `"Level2"`, `"Level3"`) coincidan exactamente (mayúsculas y minúsculas) con los nombres de los archivos de escena[cite: 2, 3, 4].

---

## Paso clave 2: Configurar el evento `On Click ()` en los botones

Para que al pulsar un botón en pantalla se ejecute el método del script:

### En la escena `MainMenu` (botón **EMPEZAR**)
1. Crea un objeto vacío en la jerarquía (por ejemplo `MenuUI` o `LevelManager`) y asígnale el componente `MainMenuUI`[cite: 1, 3].
2. Selecciona el botón **EMPEZAR** dentro de `Canvas` y ve al componente **Button (Script)** en el **Inspector**[cite: 1].
3. En la sección **On Click ()**, haz clic en el botón **`+`** para añadir una entrada.
4. Arrastra el objeto que tiene `MainMenuUI` al campo **Object** (donde pone *None (Object)*).
5. En el desplegable de funciones (a la derecha), selecciona **`MainMenuUI > GoToLevelSelection ()`**[cite: 3].

### En la escena `LevelSelection` (botones **LEVEL 1**, **LEVEL 2** y **LEVEL 3**)
1. Crea un objeto vacío en la jerarquía (por ejemplo `LevelSelectionUI`) y asígnale el script `LevelSelectionUI`[cite: 2, 4].
2. Selecciona el botón **Level1** y, en su componente **Button > On Click ()**, pulsa **`+`**, arrastra el objeto con `LevelSelectionUI` y elige **`LevelSelectionUI > GoToLevel1 ()`**[cite: 2, 4].
3. Repite el mismo proceso en el botón **Level2** seleccionando **`GoToLevel2 ()`**[cite: 2, 4].
4. Repite el mismo proceso en el botón **Level3** seleccionando **`GoToLevel3 ()`**[cite: 2, 4].

---

## Comprobación rápida antes de dar Play

* Existe un **EventSystem** activo en la escena del menú (`MainMenu` y `LevelSelection`)[cite: 1, 2].
* Ningún elemento UI bloquea el raycast del botón encima de él.
* Todas las escenas están añadidas en **Build Settings** y los nombres coinciden con los de los scripts[cite: 2, 3, 4].
* Los métodos enlazados en **On Click ()** son `public void` y no tienen parámetros extra que impidan verlos en el desplegable[cite: 3, 4].
---
---
---
---
---
---
---
# Cómo clonar un repositorio de GitHub usando GitHub Desktop

Clonar un repositorio significa descargar una copia completa de ese proyecto desde GitHub a tu ordenador para poder trabajar en él localmente. 

Usar **GitHub Desktop** hace que este proceso sea visual y muy sencillo, sin necesidad de usar la línea de comandos o la terminal.

---

## Prerrequisitos

Antes de empezar, asegúrate de tener lo siguiente:
1. Tener instalado [**GitHub Desktop**](https://github.com/apps/desktop?ref_product=desktop&ref_type=engagement&ref_style=button) en tu ordenador (Windows o macOS).
2. Haber iniciado sesión con tu cuenta de **GitHub** dentro de la aplicación.
3. El enlace o la URL del repositorio que deseas clonar.
<img width="416" height="417" alt="image" src="https://github.com/user-attachments/assets/17e2d8c6-b8d5-4697-8913-9bb35aa5b2fc" />
---

## Pasos para clonar el repositorio

Sigue estos pasos para descargar el proyecto en tu equipo:

### 1. Obtener el enlace del repositorio en GitHub
1. Abre tu navegador web y entra en [GitHub](https://github.com).
2. Ve al repositorio que quieres clonar.
3. Haz clic en el botón verde **Code**.
4. En la pestaña **Local**, selecciona la opción **Open with GitHub Desktop** (también puedes copiar la URL HTTPS si lo prefieres).

---

### 2. Abrir GitHub Desktop y clonar
* Si hiciste clic en *Open with GitHub Desktop* en el paso anterior, la aplicación se abrirá automáticamente con una ventana emergente para clonar.
* Si abriste GitHub Desktop manualmente:
  1. Ve al menú superior y haz clic en **File** > **Clone repository...** (o pulsa `Ctrl + Shift + O` en Windows / `Cmd + Shift + O` en Mac).
  2. Selecciona la pestaña **URL**.
  3. Pega la URL del repositorio en el campo **Repository URL**.
  4. En **Local path**, elige la carpeta de tu ordenador donde se guardará el proyecto.

---

### 3. Finalizar la clonación
1. Haz clic en el botón azul **Clone**.
2. GitHub Desktop descargará todos los archivos del repositorio en la carpeta que seleccionaste. 

¡Y ya estaría! Una vez finalizada la descarga, el repositorio aparecerá en la interfaz de GitHub Desktop y podrás empezar a trabajar, crear ramas y hacer cambios de forma local.
