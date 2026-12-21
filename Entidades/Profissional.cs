namespace HospitalManagement.Entidades;

public class Profissional
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string RegistroProfissional { get; set; } = "";

    public int EspecialidadeId { get; set; }
    public Especialidade Especialidade { get; set; } = null!;
}