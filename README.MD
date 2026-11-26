# EV09 – Interfaces y Manejo de Excepciones en C#

**Actividad de Aprendizaje:** `220501097-04-AA1 – EV09`  
**Programa:** Análisis y Desarrollo de Software (ADSO) – SENA  
**Ficha:** 3412768  
**Aprendiz:** Daniel Alejandro González Ortiz  
---



## Descripción del Proyecto

Repositorio con la resolución práctica de dos retos de consola en **C# (.NET)** orientados a construir software desacoplado y tolerante a fallos:

1. **`RetoInterfaces`:** Implementación del contrato `IMediaPlayer` en la clase `MusicPlayer` para gestionar estados de reproducción de audio (`LoadTrack`, `Play`, `Pause`, `Stop` y `GetCurrentTrack`).
2. **`RetoExcepciones`:** Creación de la excepción personalizada `EdadInvalidaException` y validación controlada mediante bloques `try-catch-finally`, capturando errores de formato (`FormatException`) y rangos permitidos (`0` a `120` años).

---
evidencia de salida
![alt text](salida-Excepciones.png)

![alt text](salida-Interfaces.png)




## Estructura del Repositorio

```text
interfaces-excepciones-csharp-Daniel-Gonzalez/
├── evidencias/                  # Capturas de ejecución en consola
├── RetoInterfaces/              # Proyecto 1: Contrato IMediaPlayer y MusicPlayer
│   ├── IMediaPlayer.cs
│   ├── MusicPlayer.cs
│   ├── Program.cs
│   └── RetoInterfaces.csproj
├── RetoExcepciones/             # Proyecto 2: Excepción personalizada EdadInvalidaException
│   ├── EdadInvalidaException.cs
│   ├── Program.cs
│   └── RetoExcepciones.csproj
└── EV09_InterfacesExcepciones.sln