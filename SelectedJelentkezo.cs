using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FelvételiRendszer
{
    internal class SelectedJelentkezo
    {
        public int id { get; set; }
        public string nev { get; set; }
        public string email { get; set; }
        public string telefonszam { get; set; }
        public DateTime jelDatum { get; set; }
        public string etterem { get; set; }
        public string statusz { get; set; }
        public string munkakor { get; set; }
        public string beoszthatosag { get; set; }
        public DateTime? interjuIdopont { get; set; }
        public DateTime? orientacioIdopont { get; set; }
        public string orientaloSzemely { get; set; }
        public string interjuztatoSzemely { get; set; }
        public string munkaruha { get; set; }
        public string megfelelt { get; set; }
        public string egyeb { get; set; }
    }
}
