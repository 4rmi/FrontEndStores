namespace FrontEndStore.Models
{
    public class EquipoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int MarcaId { get; set; }
        public string Marca { get; set; }
        public int PlazaId { get; set; }
        public string Plaza { get; set; }
        public int IngenieroId { get; set; }
        public string Ingeniero { get; set; }
        public decimal Precio { get; set; }
        public string? Descripcion { get; set; }
        public string? Modelo { get; set; }

    }
}
