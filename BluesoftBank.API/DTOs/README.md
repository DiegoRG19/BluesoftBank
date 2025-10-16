# DTOs y Validaciones - BluesoftBank API

## 📋 DTOs de Entrada (Requests)

### ConsignarRequest
```json
{
  "cuentaId": 1,
  "valor": 100000
}
```
**Validaciones:**
- `cuentaId`: Debe ser un número positivo
- `valor`: Debe ser mayor a 0 y no exceder $10,000,000

### RetirarRequest
```json
{
  "cuentaId": 1,
  "valor": 50000,
  "ciudad": "Medellín"
}
```
**Validaciones:**
- `cuentaId`: Debe ser un número positivo
- `valor`: Debe ser mayor a 0 y no exceder $5,000,000
- `ciudad`: Debe tener entre 2-100 caracteres, solo letras y espacios

### ReporteClientesActivosRequest
```
GET /api/reportes/clientes-mas-activos?mes=12&anio=2024
```
**Validaciones:**
- `mes`: Entre 1 y 12
- `anio`: Entre 2020 y 2030

### ReporteRetirosFueraCiudadRequest
```
GET /api/reportes/retiros-fuera-ciudad?montoMinimo=1000000
```
**Validaciones:**
- `montoMinimo`: Mayor a 0 y no exceder $100,000,000

## 📤 DTOs de Respuesta

### ApiResponse<T>
```json
{
  "success": true,
  "message": "Operación exitosa",
  "data": { ... },
  "errors": []
}
```

### Ejemplos de Respuestas

**Éxito:**
```json
{
  "success": true,
  "message": "Consignación realizada exitosamente",
  "data": null,
  "errors": []
}
```

**Error de Validación:**
```json
{
  "success": false,
  "message": "Datos de entrada inválidos",
  "data": null,
  "errors": [
    "El valor debe ser mayor a 0",
    "El valor no puede exceder $10,000,000 por transacción"
  ]
}
```

## 🔧 Tecnologías de Validación

- **Data Annotations**: Validaciones básicas en los DTOs
- **FluentValidation**: Validaciones complejas y personalizadas
- **Validación automática**: Los controladores validan automáticamente los DTOs

## 🚀 Endpoints Actualizados

| Método | Endpoint | Request DTO | Response DTO |
|--------|----------|-------------|--------------|
| GET | `/api/cuentas/saldo/{id}` | - | `ApiResponse<decimal>` |
| GET | `/api/cuentas/movimientos/{id}` | - | `ApiResponse<IEnumerable<MovimientoResponse>>` |
| POST | `/api/cuentas/consignar` | `ConsignarRequest` | `ApiResponse` |
| POST | `/api/cuentas/retirar` | `RetirarRequest` | `ApiResponse` |
| GET | `/api/reportes/clientes-mas-activos` | `ReporteClientesActivosRequest` | `ApiResponse<IEnumerable<ClienteActivoResponse>>` |
| GET | `/api/reportes/retiros-fuera-ciudad` | `ReporteRetirosFueraCiudadRequest` | `ApiResponse<IEnumerable<RetiroFueraCiudadResponse>>` |
