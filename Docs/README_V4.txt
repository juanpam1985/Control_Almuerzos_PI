PASOS PARA ACTUALIZAR

1. Realizar respaldo de la base ControlAlmuerzos.
2. Abrir SQL Server Management Studio.
3. Ejecutar Database/ALTER_v4_Feriados_Reporte_Login.sql sobre ControlAlmuerzos.
4. Abrir Control_Almuerzos.sln en Visual Studio.
5. Build > Rebuild Solution.
6. Ejecutar utilizando el perfil HTTPS preferentemente.
7. Probar:
   - Login.
   - Administración > Configuración y feriados.
   - Agregar un feriado.
   - Reportes y verificar el Resumen mensual por tipo de día.
   - Registros > Registro manual.

IMPORTANTE
- No ejecutar nuevamente Base_Original_ControlAlmuerzos.sql sobre una base que ya contiene datos.
- Las contraseñas nuevas y restablecidas se guardan con BCrypt.
