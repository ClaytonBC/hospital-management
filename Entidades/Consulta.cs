using HospitalManagement.Enums;

namespace HospitalManagement.Entidades;

public class Consulta
{
    public int Id { get; set; }

    public int PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;

    public int ProfissionalId { get; set; }
    public Profissional Profissional { get; set; } = null!;

    public DateTime DataHora { get; set; }

    public StatusConsulta Status { get; set; }
        = StatusConsulta.Agendada;

    public Atendimento? Atendimento { get; set; }
}