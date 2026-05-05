# 🚀 Arquitectura Serverless – Unity + Firebase

**Desarrollado por: Nicolás Quintero Cardona**

## 📋 Descripción del Proyecto

Aplicación de minijuego 2D desarrollada en **Unity 6** que implementa una arquitectura **Serverless** utilizando **Firebase** como backend. El proyecto demuestra cómo construir una aplicación completa sin necesidad de un servidor propio, delegando la autenticación y la persistencia de datos a servicios en la nube.

## 🏗️ Arquitectura Serverless

```
┌──────────────────┐         ┌──────────────────────────┐
│   Unity Client   │ ◄─────► │     Firebase (Nube)      │
│                  │  HTTPS  │                          │
│  • UI / Juego    │         │  • Authentication        │
│  • Scripts C#    │         │  • Realtime Database     │
│  • Firebase SDK  │         │  • Reglas de Seguridad   │
└──────────────────┘         └──────────────────────────┘
```

**¿Por qué es Serverless?**
- No existe un servidor intermedio gestionado por nosotros.
- Firebase provee la infraestructura de autenticación y base de datos.
- El cliente (Unity) se comunica directamente con los servicios de Firebase.
- Escalabilidad automática gestionada por Google Cloud.

## 🔥 Servicios de Firebase Utilizados

### 1. Firebase Authentication
- Registro de usuarios con correo y contraseña
- Inicio de sesión (Login)
- Recuperación de contraseña vía email
- Gestión de sesiones automática

### 2. Firebase Realtime Database
- Almacenamiento de datos de usuario (nombre, correo, puntaje)
- Tabla de clasificación (Leaderboard) en tiempo real – Top 5
- Actualización automática del mejor puntaje (high score)
- Sincronización instantánea entre clientes

## 🎮 Características del Juego

- **Minijuego "Dodge"**: Esquiva obstáculos espaciales con tu nave
- **Sistema de vidas**: 3 vidas con 2 segundos de inmunidad tras cada impacto
- **Dificultad progresiva**: Cada 10 segundos aumenta la velocidad y frecuencia de enemigos
- **Puntaje en tiempo real**: Se guarda automáticamente en Firebase
- **Tabla de clasificación**: Muestra los 5 mejores puntajes de todos los jugadores

## 📁 Estructura del Código Fuente

```
Assets/
├── Scripts/
│   ├── AuthManager.cs          # Autenticación Firebase (registro, login, recovery)
│   ├── LeaderboardManager.cs   # Consultas a Realtime Database (Top 5)
│   ├── GameManager.cs          # Lógica del juego y dificultad progresiva
│   ├── UIManager.cs            # Gestión de pantallas e interfaz
│   ├── PlayerController.cs     # Control del jugador y sistema de vidas
│   └── Obstacle.cs             # Comportamiento de obstáculos
├── Editor/
│   ├── AutoBuilder.cs          # Generador automático de la interfaz
│   └── VisualEnhancer.cs       # Mejoras visuales automáticas (sprites, UI)
├── Sprites/                    # Assets gráficos generados con IA
├── Scenes/
│   └── MainScene.unity         # Escena principal del juego
└── google-services.json        # Configuración de Firebase
```

## 🔑 Código Fuente – Llamados a Firebase

### Autenticación (`AuthManager.cs`)

**Registro de usuario:**
```csharp
var registerTask = auth.CreateUserWithEmailAndPasswordAsync(email, password);
```

**Inicio de sesión:**
```csharp
var loginTask = auth.SignInWithEmailAndPasswordAsync(email, password);
```

**Recuperación de contraseña:**
```csharp
var recoverTask = auth.SendPasswordResetEmailAsync(email);
```

**Guardar datos del usuario en la base de datos:**
```csharp
DBreference.Child("users").Child(userId).Child("username").SetValueAsync(username);
DBreference.Child("users").Child(userId).Child("email").SetValueAsync(email);
DBreference.Child("users").Child(userId).Child("score").SetValueAsync(0);
```

### Base de Datos en Tiempo Real (`LeaderboardManager.cs`)

**Consulta Top 5 puntajes (con listener en tiempo real):**
```csharp
FirebaseDatabase.DefaultInstance
    .GetReference("users").OrderByChild("score").LimitToLast(5)
    .ValueChanged += HandleValueChanged;
```

**Guardar mejor puntaje:**
```csharp
dbRef.SetValueAsync(finalScore);
```

## 🛠️ Tecnologías

| Tecnología | Versión | Uso |
|---|---|---|
| Unity | 6000.3.10f1 LTS | Motor del juego |
| Firebase Auth SDK | Latest | Autenticación |
| Firebase Database SDK | Latest | Base de datos en tiempo real |
| C# | .NET Standard 2.1 | Lenguaje de programación |
| TextMeshPro | Built-in | Interfaz de usuario |

## ▶️ Cómo Ejecutar

1. Abrir el proyecto `ServerlessApp` en Unity 6000.3.10f1
2. Cargar la escena `Assets/Scenes/MainScene.unity`
3. Presionar **Play** en el Editor
4. Registrarse con un correo y contraseña
5. ¡Jugar y ver los puntajes en tiempo real!

## 📊 Verificación en Firebase Console

Para verificar que los datos se están guardando correctamente:
1. Ir a [Firebase Console](https://console.firebase.google.com/)
2. **Authentication** → Ver usuarios registrados
3. **Realtime Database** → Ver estructura de datos con puntajes
