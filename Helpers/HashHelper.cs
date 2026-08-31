using BCrypt.Net;

namespace Control_Almuerzos.Helpers
{
    public static class HashHelper
    {
        public static string GenerarHash(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave))
            {
                throw new ArgumentException("La clave no puede estar vacía.", nameof(clave));
            }

            return BCrypt.Net.BCrypt.HashPassword(clave, workFactor: 12);
        }

        public static bool VerificarClave(string claveIngresada, string claveGuardada)
        {
            if (string.IsNullOrWhiteSpace(claveIngresada) || string.IsNullOrWhiteSpace(claveGuardada))
            {
                return false;
            }

            if (claveGuardada.StartsWith("$2a$") || claveGuardada.StartsWith("$2b$") || claveGuardada.StartsWith("$2y$"))
            {
                return BCrypt.Net.BCrypt.Verify(claveIngresada, claveGuardada);
            }

            // Compatibilidad temporal para bases antiguas que tenían la clave en texto plano.
            // Cuando el usuario ingresa correctamente, el controlador la migra a hash BCrypt.
            return claveIngresada == claveGuardada;
        }

        public static bool EsHashBCrypt(string valor)
        {
            return !string.IsNullOrWhiteSpace(valor) &&
                   (valor.StartsWith("$2a$") || valor.StartsWith("$2b$") || valor.StartsWith("$2y$"));
        }

        public static bool CumplePolitica(string clave, out string mensaje)
        {
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 8)
            {
                mensaje = "La clave debe tener mínimo 8 caracteres.";
                return false;
            }

            if (!clave.Any(char.IsUpper))
            {
                mensaje = "La clave debe incluir al menos una letra mayúscula.";
                return false;
            }

            if (!clave.Any(char.IsLower))
            {
                mensaje = "La clave debe incluir al menos una letra minúscula.";
                return false;
            }

            if (!clave.Any(char.IsDigit))
            {
                mensaje = "La clave debe incluir al menos un número.";
                return false;
            }

            if (!clave.Any(c => !char.IsLetterOrDigit(c)))
            {
                mensaje = "La clave debe incluir al menos un símbolo.";
                return false;
            }

            return true;
        }
    }
}
