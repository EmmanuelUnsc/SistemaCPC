namespace SistemaCPC.Api.Dtos;

public record DefensaGuardadaRespuesta : DefensaRespuesta
{
    public DefensaGuardadaRespuesta(DefensaRespuesta defensa, List<string> advertencias) : base(defensa)
    {
        Advertencias = advertencias;
    }

    public List<string> Advertencias { get; }
}
