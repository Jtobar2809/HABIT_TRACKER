using System;

namespace Repository.Modelos;


public class Habito
{
    public int id_habito { get; set; }
    public int id_usuario { get; set; }
    public string? nombre { get; set; }
    public string? descripcion { get; set; }
    public DateOnly fecha_creacion { get; set; }
    public int activo { get; set; }
}