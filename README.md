# 🧾 Sistema de Procesamiento de Transacciones con Azure Service Bus

Proyecto desarrollado con **ASP.NET Core MVC**, **Azure Service Bus**, **Azure SQL Database** y **Entity Framework Core**, simulando un sistema real de pagos electrónicos con colas, temas, auditoría, notificaciones y manejo de errores mediante DLQ.

---

## 🛠️ Tecnologías Principales

- **ASP.NET Core MVC (.NET 8)** – Lógica web y controladores  
- **Entity Framework Core** – Acceso a datos  
- **Azure SQL Database** – Persistencia  
- **Azure Service Bus**  
  - **Queue**: `transaccionesqueue`  
  - **Topic**: `transaccionestopic`  
  - **Suscripciones**: `Auditoria`, `Notificaciones`  
  - **Dead Letter Queue (DLQ)**  
- **BackgroundService** – Procesamiento en segundo plano  
- **Bootstrap 5**, **Axios**, **Chart.js** – Interfaz y AJAX  

---

## 🏗️ Arquitectura Resumida

El sistema sigue una **arquitectura orientada a eventos**:

1. El usuario envía una transacción desde la web (AJAX).
2. El backend la guarda en SQL como *Pendiente*.
3. Se envía un mensaje a la **cola** de Azure Service Bus.
4. `TransaccionesService` procesa la cola:
   - Simula validación (éxito/fallo)
   - Actualiza la BD
   - Genera un evento
   - Publica el evento en el **Topic**
5. Suscripciones:
   - **AuditoriaService** → recibe todos los eventos  
   - **NotificacionesService** → recibe solo eventos exitosos  
6. Si ocurre un error → mensaje a **DLQ**, con opción de reintento desde la web.

---
## 📌 Controlador (TransaccionesController)

El controlador actúa como punto central entre la interfaz web, la base de datos y Azure Service Bus.  
Sus métodos principales son:

### **🔹 EnviarTransaccionAjax()**
- Recibe la transacción vía AJAX.
- La guarda en SQL como *Pendiente*.
- Envía un mensaje a la cola `transaccionesqueue` usando `ServiceBusMessage`.

### **🔹 ObtenerTransacciones()**
- Devuelve todas las transacciones con sus eventos y notificaciones.
- Se usa para pintar la tabla en la interfaz.

### **🔹 EstadisticasData()**
- Devuelve totales por estado (Pendientes, Exitosas, Fallidas).
- Alimenta la gráfica de Chart.js.

### **🔹 EventosAuditoria()**
- Devuelve los últimos eventos generados por el procesamiento.

### **🔹 ContarDLQ() / ReintentarDLQ()**
- Permiten consultar y reprocesar mensajes de la Dead Letter Queue.

---

## 🛠️ Servicios en Segundo Plano (Background Services)

El proyecto utiliza tres servicios basados en `BackgroundService` para procesar mensajes de Azure Service Bus de forma asíncrona.

### **🔹 TransaccionesService**
- Escucha la cola `transaccionesqueue`.
- Procesa cada transacción:
  - Simula validación (éxito/fallo).
  - Actualiza la base de datos.
  - Genera un `EventoTransaccion`.
  - Crea una notificación si es exitosa.
  - Publica el evento en el Topic `transaccionestopic`.
- Maneja errores enviando mensajes a la DLQ.

### **🔹 AuditoriaService**
- Escucha la suscripción `Auditoria` del Topic.
- Recibe todos los eventos generados.
- Registra la información en consola (o podría persistirse).

### **🔹 NotificacionesService**
- Escucha la suscripción `Notificaciones`.
- Recibe solo eventos exitosos.
- Simula el envío de un email al cliente.

---

## 🖥️ Interfaz de Usuario

La interfaz está construida con **Bootstrap 5**, **JavaScript ES6**, **Axios** y **Chart.js**.

### **🔹 Formulario de envío**
- Permite crear nuevas transacciones.
- Envío mediante AJAX con Axios.

### **🔹 Tabla de transacciones**
- Se actualiza automáticamente cada 5 segundos.
- Muestra:
  - Estado
  - Evento más reciente
  - Notificación
  - Fechas de creación y procesamiento

### **🔹 Panel de DLQ**
- Muestra cuántos mensajes hay en la Dead Letter Queue.
- Botón para reintentar el procesamiento.

### **🔹 Dashboard de estadísticas**
- Gráfica Doughnut con Chart.js.
- Totales por estado.
- Tabla de auditoría en tiempo real.

---
