namespace uwu
{
    public static class MatriculaContext
    {
        public static string Nombre { get; set; } = "";
        public static string Codigo { get; set; } = "";
        public static string Carrera { get; set; } = "";
        public static string Ciclo { get; set; } = "";

        public static int CursosSeleccionados { get; set; } = 0;
        public static int TotalCreditos { get; set; } = 0;

        public static bool DatosValidos { get; set; } = true;
        public static string CodigoSeguimiento { get; set; } = "";
    }
}