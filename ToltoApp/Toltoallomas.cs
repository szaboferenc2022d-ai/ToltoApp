using System;
using System.Collections.Generic;
using System.Text;

namespace ToltoApp
{
    internal class Toltoallomas
    {
        public string Azonosito { get; set; }
        public string Varos { get; set; }
        public string Tipus { get; set; }
        public int TeljesitmenyKW { get; set; }
        public int NapiToltesDb { get; set; }
        public int ArFtKWh { get; set; }
        public bool Uzemel { get; set; }
    
    
        public Toltoallomas(string azonosito, string varos, string tipus, int teljesitmenyKW, int napiToltesDb, int arFtKWh, bool uzemel )
        {
            Azonosito = azonosito;
            Varos = varos;
            Tipus = tipus;
            TeljesitmenyKW = teljesitmenyKW;
            NapiToltesDb = napiToltesDb;
            ArFtKWh = arFtKWh;
            Uzemel = uzemel;
        }

        public override string ToString()
        {
            return $"{Azonosito} - {Varos} ({Tipus}, {TeljesitmenyKW} kW) | Napi töltés: {NapiToltesDb} db | Ár: {ArFtKWh} Ft/kWh";
        }


    }
}
