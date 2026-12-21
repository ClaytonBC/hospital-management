namespace HospitalManagement.Entidades;

public class Atendimento
{
    public int Id { get; set; }

    public int ConsultaId { get; set; }
    public Consulta Consulta { get; set; } = null!;

    public DateTime DataRealizacao { get; set; }
    public string Descricao { get; set; } = "";
    public string? Observacoes { get; set; }
}