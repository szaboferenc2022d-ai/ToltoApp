using System;
using System.Collections.Generic;
using System.Text;

namespace ToltoApp
{
    internal class Toltoallomas
    {
        string Azonosito { get; set; }
        string Varos { get; set; }
        string Tipus { get; set; }
        int TeljesitmenyKW { get; set; }
        int NapiToltesDb { get; set; }
        int ArFtKWh { get; set; }
        bool Uzemel { get; set; }
    
    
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
