using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Acosta_J.Clase
{
    [Table("Negocios")]
    public class Negocios
    {
         // Constructor con máximo 7 parámetros
            public Negocios(
                string nombre,
                string direccion,
                string telefono,
                DateTime fechaFundacion,
                decimal ingresosMensuales,
                int numeroEmpleados,
                string propietario)
            {
                Nombre = nombre;
                Direccion = direccion;
                Telefono = telefono;
                FechaFundacion = fechaFundacion;
                IngresosMensuales = ingresosMensuales;
                NumeroEmpleados = numeroEmpleados;
                Propietario = propietario;

                // Atributos calculados automáticamente
                AntiguedadAnios = DateTime.Now.Year - fechaFundacion.Year;
                EsFranquicia = ingresosMensuales > 100000;
                UltimaInspeccion = DateTime.Now.AddMonths(-6);
                ValorInventario = ingresosMensuales * 2;
                EstaActiva = true;
            }

            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            [Column("Id")]
            public int Id { get; set; }

            [Required]
            [Column("Nombre")]
            [MaxLength(100)]
            public string Nombre { get; set; }

            [Required]
            [Column("Direccion")]
            [MaxLength(200)]
            public string Direccion { get; set; }

            [Required]
            [Column("Telefono")]
            [MaxLength(15)]
            public string Telefono { get; set; }

            [Required]
            [Column("FechaFundacion")]
            public DateTime FechaFundacion { get; set; }

            [Required]
            [Column("IngresosMensuales")]
            [DataType("decimal(10,2)")]
            public decimal IngresosMensuales { get; set; }

            [Required]
            [Column("NumeroEmpleados")]
            public int NumeroEmpleados { get; set; }

            [Required]
            [Column("Propietario")]
            [MaxLength(100)]
            public string Propietario { get; set; }

            [Column("AntiguedadAnios")]
            public int AntiguedadAnios { get; set; } // calculado

            [Column("EsFranquicia")]
            public bool EsFranquicia { get; set; } // calculado

            [Column("UltimaInspeccion")]
            public DateTime UltimaInspeccion { get; set; } // calculado

            [Column("ValorInventario")]
            [DataType("decimal(12,2)")]
            public decimal ValorInventario { get; set; } // calculado

            [Column("EstaActiva")]
            public bool EstaActiva { get; set; }

            public void MostrarInfo()
            {
                Console.WriteLine($"ID: {Id}");
                Console.WriteLine($"Nombre: {Nombre}");
                Console.WriteLine($"Dirección: {Direccion}");
                Console.WriteLine($"Teléfono: {Telefono}");
                Console.WriteLine($"Fecha de Fundación: {FechaFundacion.ToShortDateString()}");
                Console.WriteLine($"Ingresos Mensuales: {IngresosMensuales:C}");
                Console.WriteLine($"Número de Empleados: {NumeroEmpleados}");
                Console.WriteLine($"Propietario: {Propietario}");
                Console.WriteLine($"Antigüedad (años): {AntiguedadAnios}");
                Console.WriteLine($"¿Es Franquicia?: {(EsFranquicia ? "Sí" : "No")}");
                Console.WriteLine($"Última Inspección: {UltimaInspeccion.ToShortDateString()}");
                Console.WriteLine($"Valor Inventario: {ValorInventario:C}");
                Console.WriteLine($"¿Está Activa?: {(EstaActiva ? "Sí" : "No")}");
            }
        }
    }
