using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen_votaciones
{
    internal class Acciones
    {
        public Dictionary<string, int> estados = new Dictionary<string, int>();

        public Acciones()
        {
         
            EstadosEU();
        }
        private void EstadosEU()
        {
            estados.Add("CA", 55); 
            estados.Add("TX", 38); 
            estados.Add("FL", 29); 
            estados.Add("NY", 29); 
            estados.Add("IL", 20); 
            estados.Add("PA", 20); 
            estados.Add("OH", 18); 
            estados.Add("GA", 16); 
            estados.Add("MI", 16); 
            estados.Add("NC", 15); 
            estados.Add("NJ", 14); 
            estados.Add("VA", 13); 
            estados.Add("WA", 12); 
            estados.Add("AZ", 11); 
            estados.Add("IN", 11); 
            estados.Add("TN", 11); 
            estados.Add("MA", 11); 
            estados.Add("MD", 10); 
            estados.Add("MN", 10); 
            estados.Add("WI", 10); 
            estados.Add("MO", 10); 
            estados.Add("CO", 9);  
            estados.Add("AL", 9); 
            estados.Add("SC", 9);  
            estados.Add("KY", 8);  
            estados.Add("OR", 7);  
            estados.Add("OK", 7);  
            estados.Add("CT", 7);  
            estados.Add("IA", 6);  
            estados.Add("MS", 6);  
            estados.Add("AR", 6);  
            estados.Add("UT", 6);
            estados.Add("NV", 6);  
            estados.Add("KS", 6);  
            estados.Add("NM", 5);  
            estados.Add("NE", 5);  
            estados.Add("WV", 5);  
            estados.Add("HI", 4);  
            estados.Add("ID", 4);  
            estados.Add("ME", 4);  
            estados.Add("NH", 4);  
            estados.Add("RI", 4);  
            estados.Add("MT", 3); 
            estados.Add("ND", 3);  
            estados.Add("SD", 3);  
            estados.Add("VT", 3);  
            estados.Add("WY", 3);  
            estados.Add("AK", 3);  
            estados.Add("DE", 3);   
        }
        

    }
}
