namespace TareaOnpe.Models
{
    public class DepartamentoModel
    {
        public int idDepartamento { get; set; }
        public string Detalle { get; set; }
    }

    public class ProvinciaModel
    {
        public int idProvincia { get; set; }
        public int idDepartamento { get; set; }
        public string Detalle { get; set; }
    }

    public class DistritoModel
    {
        public int idDistrito { get; set; }
        public int idProvincia { get; set; }
        public string Detalle { get; set; }
    }

    public class LocalVotacionModel
    {
        public int idLocalVotacion { get; set; }
        public int idDistrito { get; set; }
        public string RazonSocial { get; set; }
        public string Direccion { get; set; }
    }

    public class GrupoVotacionModel
    {
        public string idGrupoVotacion { get; set; }
        public int idLocalVotacion { get; set; }
        public string nCopia { get; set; }
        public int idEstadoActa { get; set; }
        public int ElectoresHabiles { get; set; }
        public int TotalVotantes { get; set; }
        public int P1 { get; set; }
        public int P2 { get; set; }
        public int VotosBlancos { get; set; }
        public int VotosNulos { get; set; }
        public int VotosImpugnados { get; set; }
    }
}
