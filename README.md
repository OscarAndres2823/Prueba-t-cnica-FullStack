# 🏪 Sistema de Inventario - Prueba Técnica FullStack

## 📖 ¿Qué es este proyecto?

Este es un **sistema completo de gestión de inventario** que desarrollé. Te permite manejar productos, categorías, proveedores, usuarios y órdenes de venta de manera sencilla y eficiente.

### ✨ ¿Qué hace exactamente?

- **🔐 Autenticación segura** con JWT y cookies HTTP-only
- **📊 Dashboard interactivo** con estadísticas en tiempo real
- **🛍️ Gestión completa** de productos, categorías y proveedores
- **📋 Órdenes de venta** con múltiples items y cálculos automáticos
- **👥 Administración de usuarios** del sistema
- **📱 Interfaz responsive** que funciona en móvil y desktop

---

## 🏗️ Estructura del Proyecto

### 📁 Vista General
```
Prueba-t-cnica-FullStack/
├── 📁 Domain/                    # Entidades y lógica de negocio
│   ├── 📁 Entities/             # Modelos de datos
│   │   ├── User.cs              # Usuario del sistema
│   │   ├── Product.cs           # Producto del inventario
│   │   ├── Category.cs          # Categoría de productos
│   │   ├── Supplier.cs          # Proveedor
│   │   └── Order.cs             # Orden de venta
│   └── 📁 Interfaces/           # Contratos de servicios
├── 📁 Application/               # Capa de aplicación
│   ├── 📁 DTOs/                 # Objetos de transferencia de datos
│   ├── 📁 Services/             # Lógica de negocio
│   ├── 📁 Validators/           # Validaciones con FluentValidation
│   └── 📁 Interfaces/           # Contratos de repositorios
├── 📁 Infrastructure/            # Capa de infraestructura
│   ├── 📁 Data/                 # Conexión a base de datos
│   ├── 📁 Repositories/         # Acceso a datos con Dapper
│   └── 📁 Auth/                 # Servicios de autenticación JWT
├── 📁 StoreApi/                  # API REST principal
│   ├── 📁 Middleware/           # Manejo de errores y CORS
│   ├── 📁 frontend/             # Aplicación React
│   │   ├── 📁 src/
│   │   │   ├── 📁 components/   # Componentes de la interfaz
│   │   │   ├── 📁 services/     # Comunicación con la API
│   │   │   ├── 📁 contexts/     # Estado global (AuthContext)
│   │   │   └── 📁 types/        # Definiciones TypeScript
│   │   ├── package.json         # Dependencias del frontend
│   │   └── tsconfig.json        # Configuración TypeScript
│   ├── Program.cs                # Configuración principal de la API
│   ├── appsettings.json         # Configuración de BD y JWT
│   └── StoreApi.csproj          # Proyecto .NET
├── 📁 storedb.sql               # Script de creación de base de datos
├── 📁 fullstackproject.sln      # Solución de Visual Studio
└── 📁 README.md                  # Este archivo
```

### 🔧 Backend (.NET 8)
```
StoreApi/
├── 📁 Domain/          # Entidades y lógica de negocio
├── 📁 Application/     # Servicios, DTOs y validaciones
├── 📁 Infrastructure/  # Base de datos y autenticación
└── 📁 StoreApi/        # API REST con endpoints protegidos
```

### 🎨 Frontend (React + TypeScript)
```
frontend/
├── 📁 src/
│   ├── 📁 components/  # Componentes de la interfaz
│   │   ├── Login.tsx           # Pantalla de inicio de sesión
│   │   ├── Dashboard.tsx       # Panel principal con estadísticas
│   │   ├── Layout.tsx          # Navegación y estructura
│   │   ├── Products.tsx        # Gestión de productos
│   │   ├── Categories.tsx      # Gestión de categorías
│   │   ├── Suppliers.tsx       # Gestión de proveedores
│   │   ├── Orders.tsx          # Gestión de órdenes
│   │   └── Users.tsx           # Gestión de usuarios
│   ├── 📁 services/    # Comunicación con la API
│   │   └── api.ts              # Cliente Axios configurado
│   ├── 📁 contexts/    # Estado global (autenticación)
│   │   └── AuthContext.tsx     # Manejo de sesión de usuario
│   └── 📁 types/       # Definiciones TypeScript
│       └── index.ts            # Interfaces de datos
├── package.json         # Dependencias y scripts
└── tsconfig.json        # Configuración TypeScript
```

---

## 🛠️ Tecnologías que usé

### Backend
- **.NET 8** - Framework moderno y rápido
- **PostgreSQL** - Base de datos robusta y confiable
- **Dapper** - Micro ORM para acceso a datos eficiente
- **JWT** - Autenticación segura con tokens
- **FluentValidation** - Validaciones robustas de datos
- **Swagger** - Documentación automática de la API

### Frontend
- **React 18** - Biblioteca moderna para interfaces
- **TypeScript** - JavaScript con tipos para mayor seguridad
- **Material-UI** - Componentes hermosos y profesionales
- **React Router** - Navegación entre páginas
- **Axios** - Cliente HTTP para comunicarse con la API

---

## 🚀 Configuración Rápida

### 📋 Requisitos
- **.NET 8 SDK** - Para ejecutar el backend
- **PostgreSQL 12+** - Base de datos
- **Node.js 16+** - Para ejecutar el frontend

### ⚡ Comandos de Instalación

1. **Crear base de datos:**
   ```bash
   "C:\Program Files\PostgreSQL\17\bin\psql.exe" -h localhost -U postgres -c "CREATE DATABASE storedb;"
   ```

2. **Cargar esquema:**
   ```bash
   "C:\Program Files\PostgreSQL\17\bin\psql.exe" -h localhost -U postgres -d storedb -f "C:\Users\oscar\prueba\Prueba-t-cnica-FullStack\storedb.sql"
   ```

3. **Configurar backend** en `StoreApi/appsettings.json` con tu contraseña de PostgreSQL

4. **Ejecutar backend:**
   ```bash
   cd StoreApi
   dotnet run
   ```

5. **Ejecutar frontend:**
   ```bash
   cd StoreApi/frontend
   npm install
   npm start
   ```

---

## 🔑 Acceso al Sistema

### 👤 Credenciales
- **Usuario:** `admin`
- **Contraseña:** `admin123`

### 🌐 URLs
- **Frontend:** http://localhost:3000
- **Backend:** http://localhost:5000
- **Swagger:** http://localhost:5000/swagger

---

## 📱 Funcionalidades Principales

### 🏠 Dashboard
- **Vista general** de todo el sistema
- **Estadísticas en tiempo real** de productos, categorías, etc.
- **Alertas** de productos con stock bajo

### 📦 Gestión de Productos
- **Crear productos** nuevos con nombre, descripción, precio y stock
- **Editar** información existente
- **Eliminar** productos que ya no necesites
- **Ver stock** en tiempo real

### 🏷️ Categorías
- **Organizar productos** por categorías (Electrónicos, Ropa, Hogar, etc.)
- **Crear nuevas categorías** según tus necesidades
- **Mantener orden** en tu inventario

### 🚚 Proveedores
- **Gestionar contactos** de tus proveedores
- **Información de contacto** (email, teléfono)
- **Relacionar productos** con sus proveedores

### 📋 Órdenes de Venta
- **Crear órdenes** con múltiples productos
- **Calcular totales** automáticamente
- **Asignar usuarios** a cada orden
- **Ver historial** completo de ventas

### 👥 Usuarios del Sistema
- **Crear cuentas** para tu equipo
- **Gestionar permisos** y estados
- **Cambiar contraseñas** cuando sea necesario

---

## 🔒 Seguridad Implementada

### 🛡️ Autenticación JWT
- **Tokens seguros** que expiran automáticamente
- **Cookies HTTP-only** para mayor seguridad
- **Protección de rutas** - solo usuarios autenticados pueden acceder

### ✅ Validaciones
- **Datos de entrada** validados antes de procesar
- **Prevención de errores** comunes
- **Mensajes claros** cuando algo no está bien

### 🌐 CORS configurado
- **Solo origenes permitidos** pueden acceder
- **Credenciales seguras** para cookies

---

## 🐛 Solución de Problemas

### ❌ Errores Comunes
- **Base de datos:** Verifica que PostgreSQL esté corriendo y la contraseña sea correcta
- **CORS:** Confirma que backend esté en puerto 5000 y frontend en 3000
- **JWT:** Verifica la clave secreta en `appsettings.json`
- **Frontend:** Ejecuta `npm install` si hay errores de dependencias

---

## 🤝 ¿Quieres contribuir?

¡Me encantaría que participes! Aquí te explico cómo:

1. **Haz un fork** del proyecto
2. **Crea una rama** para tu nueva funcionalidad
3. **Desarrolla** tu idea
4. **Haz commit** de tus cambios
5. **Crea un Pull Request** para que revise tu código

---

## 🎯 Resumen Rápido

**¿Qué es?** Un sistema completo de inventario con interfaz web moderna
**¿Para qué sirve?** Gestionar productos, categorías, proveedores y ventas
**¿Qué tecnologías usa?** .NET 8 + React + PostgreSQL
**¿Es fácil de usar?** ¡Sí! Interfaz intuitiva y documentación completa

**¡Espero que te guste el proyecto! 🚀**
