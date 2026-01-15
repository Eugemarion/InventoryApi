# Sistema de Gestión de Inventario

Aplicación **full-stack** para la gestión de inventario desarrollada con **ASP.NET Core (.NET)** y **React**.  
El sistema implementa autenticación mediante JWT, control de acceso por roles y rutas protegidas en frontend y backend.

---

## Descripción

Este proyecto demuestra una integración completa entre una API REST en .NET y un frontend en React, abordando aspectos reales como autenticación, autorización, roles de usuario, protección de endpoints y manejo de errores.

---

## Funcionalidades

- Autenticación con JWT utilizando ASP.NET Identity
- Control de acceso basado en roles (Admin / User)
- Endpoints protegidos en la API
- Rutas protegidas en el frontend
- Gestión de productos
- Reportes:
  - Stock bajo (umbral configurable)
  - Stock agrupado por categoría
  - Valor total del inventario
- Base de datos SQLite con Entity Framework Core

---

## Arquitectura

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- ASP.NET Identity
- Autenticación JWT
- SQLite

### Frontend
- React
- React Router
- Axios con interceptor de autenticación
- Guards de rutas según autenticación y rol

---

## Seguridad

- Envío de tokens JWT mediante `Authorization: Bearer`
- Endpoints protegidos con `[Authorize]` y control por roles
- Protección de rutas en React:
  - RequireAuth
  - RequireAdmin
  - RequireGuest
- Validación de permisos tanto en frontend como en backend

---

## Roles y Permisos

| Rol   | Acceso a Productos | Acceso a Reportes |
|------|--------------------|-------------------|
| User | Sí                 | No                |
| Admin| Sí                 | Sí                |

---

