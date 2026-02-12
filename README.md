# TechCore

Aplicación de escritorio en C# (.NET Framework 4.7.2) para la gestión de una tienda ficticia de tecnología con presencia internacional sobre base de datos Oracle. Ofrece pantallas WinForms para administrar almacenes, productos, clientes, pedidos, inventarios, empleados, ítems de pedido y auditoría.

## Características principales
- **Navegación centralizada** desde `MainForm` con carga dinámica de formularios hijos.
- **Gestión de almacenes** con operaciones CRUD y fragmentación por país (`almacenes_usa`, `almacenes_uk`, `almacenes_jp`), búsqueda por nombre y filtrado por país.
- **Módulos de catálogo** para productos, categorías y clientes.
- **Pedidos e ítems de pedido** con vínculo a clientes y vendedores.
- **Inventarios y empleados** con mantenimiento básico.
- **Auditoría** visual desde la UI.

## Requisitos previos
- Windows con **.NET Framework 4.7.2** y **Visual Studio**.
- **Oracle Database** accesible y esquemas/tablas esperadas (ej. `almacenes_usa`, `almacenes_uk`, `almacenes_jp`).
- Paquete NuGet **Oracle.ManagedDataAccess**.

## Arquitectura de Base de Datos
El sistema se basa en un modelo relacional diseñado para soportar la distribución de datos entre nodos geográficos.
<img width="1013" height="800" alt="Modelo E-R pybdd final" src="https://github.com/user-attachments/assets/8e2b748e-16a8-402c-9fc3-89e46d2e2122" />

### Descripción de Entidades Principales
- **Almacenes:** Gestiona la ubicación física de los puntos de venta y distribución.  
- **Productos y Categorías:** Catálogo centralizado de hardware (CPU, GPU, RAM, etc.).  
- **Clientes y Pedidos:** Registro de transacciones comerciales y perfiles de usuarios.  
- **Inventarios:** Control de stock vinculado a productos y almacenes específicos.  
- **Empleados:** Información del personal asignado a cada almacén.  

### Estrategia de Distribución
Para optimizar el sistema, se implementaron las siguientes técnicas:  
- **Fragmentación Horizontal:** Las tablas de almacenes, empleados, pedidos, items_pedido e inventarios se dividieron mediante restricciones (CHECK) basadas en la ubicación: Estados Unidos, Reino Unido y Japón.  
- **Replicación Maestro-Remoto:** Uso de Vistas Materializadas con refresco automático (REFRESH FAST) para sincronizar el catálogo de productos y clientes desde el servidor Máster hacia los nodos remotos cada minuto.  
- **Integridad y Auditoría:** Se emplean Triggers PL/SQL que capturan automáticamente cualquier cambio (I, U, D) y lo registran en una tabla global de auditoría para asegurar la consistencia en toda la red.  

## Capturas del Proyecto
La aplicación cuenta con un panel centralizado que gestiona diferentes nodos y datos distribuidos.
<img width="1013" height="800" alt="image" src="https://github.com/user-attachments/assets/85fd8e67-0b0e-40bc-8bd2-4133279f1441" />
<img width="1013" height="800" alt="image" src="https://github.com/user-attachments/assets/dfbacd53-5195-4acc-a618-86162ef42298" />

Monitoreo integrado de operaciones DML (Insert, Update, Delete) en todo el sistema distribuido. Registro de actividad: usuario, tipo de operación, tabla afectada y fecha.
<img width="1013" height="800" alt="image" src="https://github.com/user-attachments/assets/0dfcb661-5184-4458-874c-8d28d5c6955e" />

## Configuración de la conexión a Oracle
Edita `hardwareStore/App.config` y reemplaza los marcadores:
```xml
<add name="OracleDb" providerName="Oracle.ManagedDataAccess.Client"
     connectionString="Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=YOUR_HOST)(PORT=YOUR_PORT)))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=YOUR_SERVICE_NAME)));User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;" />
```
Verifica que el host, puerto, `SERVICE_NAME`, usuario y contraseña correspondan a tu instancia. La clase `Datos/Conexion.cs` usa esta cadena para abrir la conexión.

## Cómo ejecutar
1. Clona el repositorio y abre `hardwareStore/hardwareStore.csproj` (o la solución si está disponible) en Visual Studio.
2. Restaura paquetes NuGet si es necesario.

3. Configura la cadena de conexión en `App.config` como se indica arriba.
4. Compila en modo Debug o Release.
5. Ejecuta la aplicación; se abrirá `Presentacion/MainForm` con acceso a todos los módulos.

## Estructura del proyecto
- `Presentacion/` Formularios WinForms para cada módulo de negocio.
- `Datos/` Acceso a datos y conexión Oracle (`Conexion.cs`).
- `Entidades/` Clases POCO que representan entidades de dominio (productos, pedidos, clientes, etc.).
- `Properties/` Recursos, configuración y metadatos de ensamblado.
- `App.config` Configuración de runtime y cadena de conexión.

## Notas de uso
- Asegúrate de que el usuario de la base de datos tenga permisos para CRUD sobre los fragmentos usados por cada módulo.
- Los datos mostrados en la UI provienen directamente de Oracle; valida que las tablas existan con el esquema correcto.
