VERSIÓN V5 - CORRECCIÓN DE LOGIN EN PUBLICACIÓN HTTP
=====================================================

Problema corregido
------------------
El sitio se está abriendo mediante una dirección HTTP. En la V4, cuando la aplicación
se ejecutaba como Production, las cookies de autenticación, sesión y antifalsificación
se marcaban como Secure. Un navegador no devuelve cookies Secure por HTTP.

Consecuencia: al presionar Ingresar, la validación antifalsificación podía fallar antes
de ejecutar AccountController.Login y ASP.NET Core mostraba la pantalla genérica:
"An error occurred while processing your request".

Cambios V5
----------
1. Security:ForceHttps = false por defecto.
2. Cookies de autenticación, sesión y antifalsificación usan SameAsRequest mientras
   el servidor funcione por HTTP.
3. UseHttpsRedirection y HSTS solo se activan si Security:ForceHttps = true.
4. Se conserva BCrypt, bloqueo por intentos, roles y toda la funcionalidad V4.
5. No requiere un nuevo script SQL respecto de V4.

PARA PUBLICAR
-------------
No basta con copiar Program.cs al servidor si la aplicación está publicada/compilada.
En Visual Studio se debe:
1. Detener la aplicación o App Pool del sitio.
2. Build > Rebuild Solution.
3. Publish usando el mismo perfil/carpeta del IIS.
4. Reemplazar los archivos publicados en el servidor.
5. Reiniciar App Pool/sitio.
6. En el navegador, borrar las cookies del sitio o probar en ventana incógnita.

Cuando exista HTTPS real
------------------------
Cambiar en appsettings.json:
"Security": { "ForceHttps": true }

No active ForceHttps=true mientras la URL pública siga empezando por http://.
