using System;

namespace SistemaNutricionista
{
    public class Paciente
    {
        // Atributos privados
        private int numeroDocumento;
        private string apellido;
        private string nombre;
        private double peso;
        private double altura;
        private int edad;
        private char sexo; // 'M' para masculino, 'F' para femenino

        // Constructor vacío
        public Paciente()
        {
        }

        // Constructor con parámetros
        public Paciente(int numeroDocumento, string apellido, string nombre, 
                       double peso, double altura, int edad, char sexo)
        {
            this.numeroDocumento = numeroDocumento;
            this.apellido = apellido;
            this.nombre = nombre;
            this.peso = peso;
            this.altura = altura;
            this.edad = edad;
            this.sexo = sexo;
        }

        // Métodos GET (Getters)
        public int GetNumeroDocumento()
        {
            return numeroDocumento;
        }

        public string GetApellido()
        {
            return apellido;
        }

        public string GetNombre()
        {
            return nombre;
        }

        public double GetPeso()
        {
            return peso;
        }

        public double GetAltura()
        {
            return altura;
        }

        public int GetEdad()
        {
            return edad;
        }

        public char GetSexo()
        {
            return sexo;
        }

        // Métodos SET (Setters)
        public void SetNumeroDocumento(int numeroDocumento)
        {
            this.numeroDocumento = numeroDocumento;
        }

        public void SetApellido(string apellido)
        {
            this.apellido = apellido;
        }

        public void SetNombre(string nombre)
        {
            this.nombre = nombre;
        }

        public void SetPeso(double peso)
        {
            this.peso = peso;
        }

        public void SetAltura(double altura)
        {
            this.altura = altura;
        }

        public void SetEdad(int edad)
        {
            this.edad = edad;
        }

        public void SetSexo(char sexo)
        {
            this.sexo = sexo;
        }

        // Método para calcular el Índice de Masa Corporal (IMC)
        public double CalcularIMC()
        {
            return peso / (altura * altura);
        }

        // Método para obtener el diagnóstico basado en el IMC
        public string ObtenerDiagnostico(double imc)
        {
            if (imc < 18.5)
            {
                return "Bajo Peso";
            }
            else if (imc >= 18.5 && imc <= 24.99)
            {
                return "Peso Normal";
            }
            else if (imc >= 25 && imc <= 29.99)
            {
                return "Sobrepeso";
            }
            else if (imc >= 30 && imc <= 34.99)
            {
                return "Obesidad Leve";
            }
            else if (imc >= 35 && imc <= 39.99)
            {
                return "Obesidad Media";
            }
            else // imc >= 40
            {
                return "Obesidad Mórbida";
            }
        }

        // Método para calcular la Tasa Metabólica Basal (TMB)
        public double CalcularTMB()
        {
            if (sexo == 'M' || sexo == 'm')
            {
                // Fórmula para hombres: TMB = 88.362 + (13.397 × peso) + (4.799 × altura en cm) - (5.677 × edad)
                return 88.362 + (13.397 * peso) + (4.799 * (altura * 100)) - (5.677 * edad);
            }
            else if (sexo == 'F' || sexo == 'f')
            {
                // Fórmula para mujeres: TMB = 447.593 + (9.247 × peso) + (3.098 × altura en cm) - (4.330 × edad)
                return 447.593 + (9.247 * peso) + (3.098 * (altura * 100)) - (4.330 * edad);
            }
            else
            {
                return 0; // Error en el sexo
            }
        }

        // Método para calcular calorías diarias según nivel de actividad
        public double CalcularCaloriasDiarias(int nivelActividad)
        {
            double tmb = CalcularTMB();
            double factor = 0;

            switch (nivelActividad)
            {
                case 1: // Sedentario
                    factor = 1.2;
                    break;
                case 2: // Ligera actividad
                    factor = 1.375;
                    break;
                case 3: // Moderada actividad
                    factor = 1.55;
                    break;
                case 4: // Intensa actividad
                    factor = 1.725;
                    break;
                case 5: // Muy intensa actividad
                    factor = 1.9;
                    break;
                default:
                    factor = 1.2; // Por defecto sedentario
                    break;
            }

            return tmb * factor;
        }

        // Método para obtener descripción del nivel de actividad
        public string ObtenerDescripcionActividad(int nivelActividad)
        {
            switch (nivelActividad)
            {
                case 1:
                    return "Sedentario (poco o ningún ejercicio)";
                case 2:
                    return "Ligera actividad (ejercicio ligero 1-3 días/semana)";
                case 3:
                    return "Moderada actividad (ejercicio moderado 3-5 días/semana)";
                case 4:
                    return "Intensa actividad (ejercicio fuerte 6-7 días/semana)";
                case 5:
                    return "Muy intensa actividad (ejercicio muy fuerte, trabajo físico)";
                default:
                    return "Nivel de actividad no válido";
            }
        }

        // Método para mostrar información completa del paciente
        public string MostrarInformacionCompleta(int nivelActividad)
        {
            double imc = CalcularIMC();
            string diagnostico = ObtenerDiagnostico(imc);
            double tmb = CalcularTMB();
            double caloriasDiarias = CalcularCaloriasDiarias(nivelActividad);
            string descripcionActividad = ObtenerDescripcionActividad(nivelActividad);

            string info = "=== INFORMACIÓN DEL PACIENTE ===\n";
            info += $"Documento: {numeroDocumento}\n";
            info += $"Nombre: {nombre} {apellido}\n";
            info += $"Edad: {edad} años\n";
            info += $"Sexo: {(sexo == 'M' || sexo == 'm' ? "Masculino" : "Femenino")}\n";
            info += $"Peso: {peso} kg\n";
            info += $"Altura: {altura} m\n\n";
            info += "=== DIAGNÓSTICO ===\n";
            info += $"IMC: {imc:F2}\n";
            info += $"Diagnóstico: {diagnostico}\n\n";
            info += "=== REQUERIMIENTOS CALÓRICOS ===\n";
            info += $"Tasa Metabólica Basal: {tmb:F2} Kcal/día\n";
            info += $"Nivel de actividad: {descripcionActividad}\n";
            info += $"Calorías diarias recomendadas: {caloriasDiarias:F2} Kcal/día";

            return info;
        }
    }
}