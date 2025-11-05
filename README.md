# PresenceApp 👥

**PresenceApp** es una aplicación de ejemplo construida con **ASP.NET Core** y **SignalR**, que permite rastrear en tiempo real qué usuarios están conectados o desconectados.  
Incluye un pequeño **frontend en HTML, CSS y JavaScript** que se conecta al hub y muestra la presencia de los usuarios dinámicamente.

---

## 🚀 Características

- 🔄 Conexión en tiempo real mediante **SignalR**  
- 🟢 Registro y notificación de usuarios conectados  
- 🔴 Detección automática de desconexión  
- 🧩 Implementación sencilla con `PresenceHub` y `PresenceTracker`  
- 🌐 Frontend ligero en HTML/JS que muestra los usuarios activos  
- 🧱 Arquitectura limpia y extensible

---

## 🛠️ Tecnologías utilizadas

- [.NET 8 / ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [SignalR](https://learn.microsoft.com/aspnet/core/signalr/introduction)
- C#
- HTML / CSS / JavaScript

---

## ⚙️ Estructura del proyecto

PresenceApp/
│
├── OnlinePresenceApp/
│ ├── Hubs/
│ │ └── PresenceHub.cs
│ ├── Services/
│ │ ├── IPresenceTracker.cs
│ │ ├── PresenceTracker.cs
│ │ └── ServiceCollection.cs
│ ├── Extensions/
│ │ └── SignalRExtensions.cs
│ ├── Program.cs
│ └── ...
│
└── wwwroot/
└── index.html

---

## 💡 Cómo funciona

1. Cuando un usuario se conecta desde el frontend (`index.html`), se abre una conexión a `/hubs/presence`.
2. El `PresenceHub` llama a `PresenceTracker.UserConnected()` y notifica a todos los clientes que un usuario está en línea.
3. Cuando un usuario se desconecta, se llama a `UserDisconnected()`, y el hub envía la notificación de que el usuario salió.
4. El frontend escucha los eventos:
   - `UserIsOnline`
   - `UserIsOffline`
   - `GetOnlineUsers`

---

## 🧩 Configuración

### 1️⃣ Clonar el repositorio

git clone https://github.com/Reniato00/PresenceApp.git
cd PresenceApp/OnlinePresenceApp
2️⃣ Restaurar dependencias

dotnet restore
3️⃣ Ejecutar la aplicación

dotnet run
Por defecto corre en http://localhost:5289

🌐 Ejecutar el frontend
Abre el archivo index.html directamente desde tu explorador o con Live Server (en VS Code).
Asegúrate de que la URL del hub en tu JavaScript apunte correctamente:

const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5289/hubs/presence")
    .build();
🧠 Mejoras futuras
Autenticación real de usuarios (Identity o JWT)

Base de datos para historial de conexiones

Frontend moderno (React / Blazor)

Visualización de tiempo de conexión por usuario

📜 Licencia
Este proyecto está bajo la licencia MIT — puedes usarlo y modificarlo libremente.

✨ Autor
Desarrollado por Reniato00
💬 “Experimentando con SignalR para aprender presencia en tiempo real.”

---