using System;

namespace Repository.Modelos;

public class RegistroHabito
{
    public int id_registro { get; set; }
    public int id_habito { get; set; }
    public DateOnly fecha { get; set; }
    public int cumplido { get; set; }
}