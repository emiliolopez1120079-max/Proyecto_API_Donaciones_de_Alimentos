using System.ComponentModel.DataAnnotations;

namespace API_DONACIONES.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter,
        AllowMultiple = false)]
    public class DNIAttribute : ValidationAttribute
    {
        private const int DNILength = 13;

        public DNIAttribute() : base("El {0} debe contener exactamente 13 dígitos numéricos")
        {
        }

        public override bool IsValid(object? value)
        {
            if (value is null)
                return true;

            if (value is not string dni)
                return false;

            if (dni.Length == 0)
                return true;

            if (dni.Length != DNILength)
                return false;

            foreach (var c in dni)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            return true;
        }
    }
}
