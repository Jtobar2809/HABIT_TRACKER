using System;

namespace Repository.Modelos;



/// <summary>
/// Represents the mapping between an Arabic number and its Roman numeral.
/// Maps to the 'Numero' table in SQLite.
/// </summary>
public class Usuario
{
    public int id_usuario { get; set; }
    public string? nombre { get; set; }
    public string? email { get; set; }
    public string? password { get; set; }
    public DateTime fecha_registro { get; set; }
}







