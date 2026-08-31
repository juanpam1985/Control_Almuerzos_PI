PROYECTO INTEGRADOR - CONTROL DE ALMUERZOS

Mejoras incorporadas:
1. Login seguro con BCrypt, política mínima de contraseña, cookie HttpOnly/Secure y bloqueo temporal tras 5 intentos fallidos.
2. Módulo de registro manual para ingresar almuerzos por autorización administrativa, con validación de duplicados y auditoría.
3. Módulo de Analítica IA para predecir demanda diaria usando promedio histórico, patrón del día de la semana y distribución por tipo de almuerzo.
4. Scripts SQL de actualización en la carpeta Database.
5. Informe y presentación para defensa del proyecto en archivos separados.

Usuario inicial:
- admin
- Admin123*

Nota: si la base antigua guardaba la clave en texto plano, el sistema la migra automáticamente a hash BCrypt cuando el usuario inicia sesión correctamente por primera vez.
