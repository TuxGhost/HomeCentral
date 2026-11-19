using System;
using System.Collections.Generic;
using System.Text;

namespace HomeCentral.Core.Entities;

public class WoningVerbruik
{
    public int Id { get; set; }
    public DateTime datum { get; set; }
    public int GasStand { get; set; }
    public int DagTeller { get; set; }
    public int NachtTeller { get; set; }
    public int Zon { get; set; }
}
