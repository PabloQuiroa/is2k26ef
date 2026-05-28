using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Capa_Vista_Logista;
using System.Windows.Forms;

namespace EjecucionFinal
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Capa_Vista_Logista.Frm_Facultad());
        }
    }
}
