

using AppBlazor.Entities;

namespace AppBlazor.Client.Services
{
    public class LibroService
    {
        private List<LibroListCLS> lista;
        public LibroService() { 
        lista= new List<LibroListCLS>();
            lista.Add(new LibroListCLS
            {
                NroEmpleado = 1,
                Nombre = "Juan Pérez",
                Edad = 30,
                Cargo = "Senior",
                FechaContrato = new DateTime(2021, 5, 12),
                Ventas = 15000.50
            });

            lista.Add(new LibroListCLS
            {
                NroEmpleado = 2,
                Nombre = "Ana Gómez",
                Edad = 25,
                Cargo = "Junior",
                FechaContrato = new DateTime(2022, 3, 8),
              
                Ventas = 8500.00
            });
        }
        public List<LibroListCLS> listarlibros() {
            return lista;
        }
        public void eliminarLibro(int idLibro)
        {
            var listaQueda = lista.Where( p => p.NroEmpleado != idLibro).ToList();
            lista = listaQueda;
        }
        public LibroFormCLS recuperarLibroPorId(int idLibro) {
            var obj = lista.Where( p => p.NroEmpleado == idLibro).FirstOrDefault();
            if (obj != null) {
                return new LibroFormCLS { NroEmpleado = obj.NroEmpleado, Nombre = obj.Nombre, Edad= obj.Edad, Cargo=obj.Cargo, FechaContrato= obj.FechaContrato, Ventas=obj.Ventas};
            }
            else
            {
                return new LibroFormCLS();
            }
        }
        public void guardarLibro(LibroFormCLS oLibroFormCLS)
        {
            var existente = lista.FirstOrDefault(l => l.NroEmpleado == oLibroFormCLS.NroEmpleado);
            if (existente != null)
            {
                // Actualiza los datos
                existente.Nombre = oLibroFormCLS.Nombre;
                existente.Edad = oLibroFormCLS.Edad;
                // si querés también resumen: existente.resumen = oLibroFormCLS.resumen;
            }
            else
            {
                // Agrega nuevo libro
                lista.Add(new LibroListCLS
                {
                    NroEmpleado = oLibroFormCLS.NroEmpleado ??0,
                    Nombre = oLibroFormCLS.Nombre,
                    Edad = oLibroFormCLS.Edad
                });
            }
        }

    }
}
