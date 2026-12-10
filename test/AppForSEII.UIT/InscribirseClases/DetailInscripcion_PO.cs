using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.InscribirseClases {
    public class DetailInscripcion_PO : PageObject {
        public DetailInscripcion_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
        }

        public bool CheckInscripcionDetail(string nombre, string apellidos, string dni, string correo,
            string telefono, string metodoPago, DateTime fechaInscripcion, string precioTotal) {
            //we wait for an element that only exists in the detail page
            WaitForBeingVisible(By.Id("NombreApellidos"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains(nombre);
            result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains(apellidos);
            result = result && _driver.FindElement(By.Id("Dni")).Text.Contains(dni);
            result = result && _driver.FindElement(By.Id("Correo")).Text.Contains(correo);
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
            result = result && _driver.FindElement(By.Id("TotalPrice")).Text.Contains(precioTotal);

            //the page shows the date of the inscripcion (dd/MM/yyyy HH:mm), we check the day
            result = result && _driver.FindElement(By.Id("FechaInscripcion"))
                .Text.Contains(fechaInscripcion.ToString("dd/MM/yyyy"));

            return result;

        }

        public bool CheckListOfClases(List<string[]> expectedInscripcionItems) {
            return CheckBodyTable(expectedInscripcionItems, By.Id("ClasesInscritas"));
        }
    }
}