namespace ControleDeCargas.Models
{
    public class Carga
    {
        public Guid Id { get; set; }
        public string NomeExercicio { get; set; } = string.Empty;
        public float Peso { get; set; }
        public int Repeticoes { get; set; }
    }
}
