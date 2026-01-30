# Sistema de Reclamos de Productos

## Descripción
Aplicación de escritorio desarrollada en C# con WinForms, orientada a la gestión de reclamos entre clientes y vendedores, con control de accesos por roles y persistencia de datos en base de datos relacional.

El sistema permite a los usuarios registrar reclamos, realizar el seguimiento de los mismos y mantener una comunicación directa entre las partes involucradas.


## Funcionalidades
- Registro e inicio de sesión de usuarios con contraseñas encriptadas.
- Gestión de usuarios con roles diferenciados (cliente, vendedor y administrador).
- Creación, revisión y respuesta de reclamos.
- Intercambio de mensajes persistidos entre cliente y vendedor.
- Sistema de notificación de cambios y registro de eventos (logging).
- CRUD completo de usuarios y reclamos.
- Importación y exportación de datos en formato XML.
- Interfaz gráfica modular utilizando UserControls y formularios MDI.


## Tecnologías Utilizadas
- Lenguaje: C#
- Framework: .NET / WinForms
- Base de datos: Microsoft SQL Server
- IDE: Visual Studio
- Control de versiones: Git / GitHub


## Arquitectura y diseño
- Programación Orientada a Objetos (POO).
- Separación entre interfaz gráfica, lógica de negocio y acceso a datos.
- Uso de interfaces para desacoplar componentes.
- Aplicación del patrón Observer para la notificación de cambios y el sistema de logging.


## Instalación y uso
1. Cloná este repositorio:
   ```bash
   git clone https://github.com/WladekDev/NOMBRE_DEL_REPOSITORIO.git
2. Abrí el proyecto con Visual Studio.
3. Configurá la base de datos en SQL Server utilizando una de las siguientes opciones:
    - Restaurar el backup de la base de datos incluido en la carpeta correspondiente.
    - Ejecutar el script SQL provisto en el repositorio.
4. Ejecutá el archivo de solución (.sln).
5. Accedé al sistema utilizando el usuario administrador incluido por defecto (usuario: admin / contraseña: admin).


## Capturas de pantalla
*Formulario de inicio de sesión*

![Formulario Login](WindowsFormsApp1/Capturas/Captura1.png)


*Formulario de registro de usuarios*

![Formulario registro](WindowsFormsApp1/Capturas/Captura2.png)


*Formulario para recuperar contraseñas (no implementado)*

![Formulario Recuperar Contraseña](WindowsFormsApp1/Capturas/Captura3.png)


*Pantalla principal del sistema MDI con UserControl para ver los productos sobre los que se reclamó*

![Pantalla principal](WindowsFormsApp1/Capturas/Captura4.png)


*Formulario para realizar el reclamo con todos los detalles*

![Formulario Reclamo](WindowsFormsApp1/Capturas/Captura5.png)


*Lista de los clientes registrados en el sistema, solo visible por el administrador*

![Lista Clientes](WindowsFormsApp1/Capturas/Captura6.png)


*Bitácora de acciones del sistema, incluyendo la fecha, el usuario, la acción y el detalle de la acción*

![Log de acciones](WindowsFormsApp1/Capturas/Captura7.png)


*Pantalla donde tanto clientes como vendedores pueden revisar sus reclamos pendientes, reclamos solucionados y acceder al chat*

![Pantalla Revisar Reclamos](WindowsFormsApp1/Capturas/Captura8.png)


*Pantalla para el intercambio de mensajes entre un cliente sobre un reclamo específico y su vendedor asignado, con fecha y usuario*

![Pantalla Mensajes](WindowsFormsApp1/Capturas/Captura9.png)


## Estado del proyecto
- Funcionalidad principal completa.
- En desarrollo/mejoras pendientes:
    - Mejoras en validaciones y experiencia de usuario.
    - Mejoras de diseño de interfaz.
    - Implementación de cambio de idioma.
    - Implementación de recupearción de contraseña por correo electrónico.
    - Estas mejoras se encuentran planificadas para futuras versiones del sistema.


## Autor
Derek Iván "WladekDev" Metz 

[GitHub - Portfolio en desarrollo](https://github.com/WladekDev)