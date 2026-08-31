VERSIÓN V9 - DETALLE DIARIO CON TOTALES Y COLORES

Cambio solicitado:
- En la hoja Excel "Detalle diario" se mantienen las columnas de cada fecha.
- Al final de cada empleado se agregan:
  * TOTAL COMPLETO
  * TOTAL SEGUNDO
  * TOTAL
- Los registros COMPLETO se muestran en verde.
- Los registros SEGUNDO se muestran en naranja.
- Si excepcionalmente existen ambos tipos el mismo día, la celda se muestra en amarillo.
- Las fechas conservan identificación visual del tipo de día:
  * Normal: azul claro
  * Sábado/Domingo: naranja claro
  * Feriado: rojo claro
- Se agrega una fila TOTALES al final para control del reporte, incluyendo total por fecha y totales generales.
- Se conservan las hojas "Resumen mensual" y "Resumen por empleado" de la V8.

No requiere cambios de base de datos ni scripts SQL.
Archivo modificado: Services/ExcelService.cs
