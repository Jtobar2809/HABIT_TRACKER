using System;

namespace Repository.Modelos;



public class EstadisticaHabito
{
    public int id_estadistica { get; set; }
    public int id_habito { get; set; }
    public int dias_cumplidos { get; set; }
    public int racha_actual { get; set; }
    public double porcentaje_c { get; set; }
}