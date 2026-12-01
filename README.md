# 💣 Desafío Explosivo

**Desafío Explosivo** es una versión personalizada del clásico **Buscaminas**, desarrollada en **C# (Windows Forms)** y **SQL Server** como proyecto final universitario durante mi etapa de aprendizaje de programación orientada a objetos y acceso a datos.

## 📖 Acerca del proyecto

El objetivo principal de este desarrollo fue construir desde cero la lógica completa del tablero de Buscaminas —incluyendo la generación aleatoria de minas, el cálculo de adyacencias y el despeje en cascada de casillas vacías—, integrándola con una interfaz de escritorio interactiva y persistencia en base de datos para gestionar usuarios, cuentas y estadísticas de partidas.

### ✨ Características principales
* **Lógica completa de Buscaminas:** Control de estado por casilla, detección de minas cercanas y expansión recursiva/iterativa de zonas seguras.
* **Gestión de jugadores:** Registro de cuentas e inicio de sesión conectados a **SQL Server**.
* **Historial y estadísticas:** Almacenamiento de partidas y métricas de rendimiento por usuario.

### 🛠️ Tecnologías utilizadas
* **Lenguaje y Framework:** C# (.NET Framework / Windows Forms)
* **Base de datos:** Microsoft SQL Server (`System.Data.SqlClient`)
* **IDE:** Visual Studio 2022

## Configuración de la base de datos

1. Ejecute el script `database/Desafio_ExplosivoDB.sql` en SQL Server para crear la base de datos `Desafio_ExplosivoDB` y sus tablas.
2. La conexión está configurada en `Desafío_Explosivo/App.config` con la instancia local `.`\`SQLEXPRESS`.
3. Si utiliza otra instancia de SQL Server, actualice el valor `Data Source` de la cadena `DesafioExplosivoCon` en `App.config`.