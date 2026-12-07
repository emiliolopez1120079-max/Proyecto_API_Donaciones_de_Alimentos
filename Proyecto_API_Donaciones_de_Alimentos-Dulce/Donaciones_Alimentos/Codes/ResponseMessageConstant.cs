namespace API_DONACIONES.Codes
{
    public static class ResponseMessageConstant
    {
        public const string DONOR_CREATED = "Donante creado exitosamente";
        public const string DONOR_FOUND = "Donante encontrado";
        public const string DONORS_FOUND = "Donantes encontrados";
        public const string DONOR_NOT_FOUND = "El donante no fue encontrado";
        public const string DONOR_UPDATED = "Donante actualizado correctamente";
        public const string DONOR_DELETED = "Donante eliminado correctamente";
        public const string DONOR_DNI_DUPLICATED = "Ya existe un donante registrado con ese DNI";
        public const string DONOR_HAS_DONATIONS = "No se puede eliminar un donante que tiene donaciones registradas";

        public const string DONATION_CREATED = "Donación registrada correctamente";
        public const string DONATION_FOUND = "Donación encontrada";
        public const string DONATIONS_FOUND = "Donaciones encontradas";
        public const string DONATION_NOT_FOUND = "La donación no fue encontrada";
        public const string DONATION_UPDATED = "Donación actualizada correctamente";
        public const string DONATION_DELETED = "Donación eliminada correctamente";
        public const string DONATION_INVALID_QUANTITY = "La cantidad debe ser mayor a 0";
        public const string DONATION_ALREADY_EXPIRED = "No se puede registrar una donación con alimentos ya vencidos";
        public const string DONATION_EXPIRATION_BEFORE_DATE = "La fecha de vencimiento no puede ser anterior a la fecha de la donación";
    }
}
