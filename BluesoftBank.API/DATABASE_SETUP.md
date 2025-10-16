# Configuración de Base de Datos - BluesoftBank API

## 🗄️ **Opciones de Base de Datos Disponibles**

### **1. SQLite (Recomendado para Desarrollo)**
- ✅ **No requiere instalación** de servidor de base de datos
- ✅ **Archivo local** (`BluesoftBank.db`)
- ✅ **Funciona en cualquier sistema operativo**
- ✅ **Perfecto para desarrollo y testing**

**Configuración:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=BluesoftBank.db"
  }
}
```

### **2. SQL Server LocalDB**
- ✅ **Incluido con Visual Studio**
- ✅ **Base de datos local de SQL Server**
- ❌ **Requiere LocalDB instalado**

**Configuración:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\\\MSSQLLocalDB;Database=BluesoftBankDB;Trusted_Connection=True;"
  }
}
```

### **3. SQL Server Completo**
- ✅ **Base de datos completa de SQL Server**
- ❌ **Requiere SQL Server instalado**
- ❌ **Configuración más compleja**

**Configuración:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BluesoftBankDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## 🚀 **Configuración Automática**

El proyecto está configurado para:

1. **Desarrollo**: Usar SQLite automáticamente
2. **Producción**: Usar SQL Server si está disponible
3. **Fallback**: Intentar LocalDB si SQLite no está disponible

## 📋 **Archivos de Configuración**

- `appsettings.json` - Configuración base
- `appsettings.Development.json` - Configuración para desarrollo (SQLite)
- `appsettings.Production.json` - Configuración para producción (SQL Server)

## 🔧 **Comandos Útiles**

### **Crear/Migrar Base de Datos:**
```bash
dotnet ef database update
```

### **Generar Migraciones:**
```bash
dotnet ef migrations add InitialCreate
```

### **Eliminar Base de Datos:**
```bash
dotnet ef database drop
```

## 🎯 **Recomendación**

**Para desarrollo local**: Usa SQLite (ya configurado por defecto)
**Para producción**: Usa SQL Server con la cadena de conexión apropiada

## ⚠️ **Solución de Problemas**

### **Error: "LocalDB no está instalado"**
- Cambia a SQLite en `appsettings.Development.json`
- O instala SQL Server LocalDB

### **Error: "No se puede conectar a SQL Server"**
- Verifica que SQL Server esté ejecutándose
- Revisa la cadena de conexión
- Usa SQLite como alternativa

### **Error: "Base de datos no existe"**
- Ejecuta `dotnet ef database update`
- O elimina el archivo `BluesoftBank.db` para recrearlo
