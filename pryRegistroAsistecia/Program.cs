namespace pryRegistroAsistecia
{
    internal class Program
    {
        /*
          Un maestro registra la asistencia de 10 alumnos para el examen extraordinario:

        Por cada alumno se registra:

        1.- Asistencia puntual
        2.- Llego tarde
        3.- No asistio

        Al finalizar el pase de lista debera generar el siguiente reporte:

        1.- Cantidad de asistentes puntuales
        2.- Cantidad de retardo
        3.- Cantidad de ausencias
        4.- Lista de alumnos para baja
        5.- Hubo mas asistencias o faltas
         */
        static void Main(string[] args)
        {
            string nombreAlumno;
            int opc;
            string AsistenciasOBajas;
            //Contadores
            int contAsistenciasPuntuales = 0;
            int contRetardo = 0;
            int contAusencias = 0;
            //Acumuladores
            string acumAlumnosBaja = "";

            for (int i = 0; i <10; i++)
            {
                Console.WriteLine("Ingresa el nombre del alumno: ");
                nombreAlumno = Console.ReadLine();
                Console.WriteLine("1.- Asistencia puntual");
                Console.WriteLine("2.- Llego tarde");
                Console.WriteLine("3.- No asistio");
                Console.WriteLine("INGRESA UNA OPCION");
                opc=int.Parse(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        contAsistenciasPuntuales++;
                        break;
                    case 2:
                        contRetardo++;
                        break;
                    case 3:
                        contAusencias++;
                        acumAlumnosBaja += nombreAlumno + "\n";
                        break;
                }
            }

            if (contAsistenciasPuntuales>contAusencias)
                AsistenciasOBajas = "Hubo mas asistencias";
            else
                AsistenciasOBajas = "Hubo mas faltas";

            Console.WriteLine($"Cantidad de asistencias puntuales: {contAsistenciasPuntuales}");
            Console.WriteLine($"Cantidad de retardos: {contRetardo}");
            Console.WriteLine($"Cantidad de ausencias: {contAusencias}");
            Console.WriteLine("Lista de alumnos para baja:");
            Console.WriteLine(acumAlumnosBaja);
            Console.WriteLine(AsistenciasOBajas);
        }
    }
}
