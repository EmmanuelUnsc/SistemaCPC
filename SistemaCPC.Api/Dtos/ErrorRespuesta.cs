using System.Text.Json.Serialization;

namespace SistemaCPC.Api.Dtos;

// Campo: el dato de la solicitud al que se refiere el error; no se envía si el error no es de un dato en particular.
public record ErrorRespuesta(string Mensaje,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Campo = null);
