V6 - Corrección visual del menú

Se corrigió el menú principal para que en escritorio se muestre completamente horizontal y en una sola línea.
La causa era que Bootstrap aplica flex-direction: column a .navbar-nav por defecto; la versión anterior no lo anulaba explícitamente.

Cambios:
- Menú horizontal forzado en escritorio.
- Marca a la izquierda, navegación al centro y usuario/salir a la derecha.
- Altura del encabezado compacta.
- Menú responsive en móvil.
- Se conservan Registros > Consulta / Manual.
- Se conserva Administración > Áreas / Empleados / Configuración y feriados / Usuarios.
- No hay cambios de base de datos en esta versión.
