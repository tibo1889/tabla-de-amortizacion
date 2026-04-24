using System;
using System.Collections.Generic;
using Spectre.Console;

class Program
{
    static void Main()
    {
        AnsiConsole.MarkupLine("[bold cyan]TABLA DE AMORTIZACIÓN DE DEUDA[/]\n");

        var datos = CapturarDatos();
        var tabla = CalcularAmortizacion(datos.monto, datos.tasa, datos.cuotas);
        MostrarTabla(tabla);
    }

    static (decimal monto, decimal tasa, int cuotas) CapturarDatos()
    {
        decimal monto = AnsiConsole.Ask<decimal>("Ingrese el [green]monto del préstamo[/]:");
        decimal tasa = AnsiConsole.Ask<decimal>("Ingrese la [green]tasa de interés mensual (%) [/]:") / 100;
        int cuotas = AnsiConsole.Ask<int>("Ingrese la [green]cantidad de cuotas[/]:");

        return (monto, tasa, cuotas);
    }

    static List<(int cuota, decimal pago, decimal interes, decimal capital, decimal saldo)>
        CalcularAmortizacion(decimal monto, decimal tasa, int cuotas)
    {
        var tabla = new List<(int, decimal, decimal, decimal, decimal)>();
        decimal saldo = monto;

        decimal pago = monto * (tasa * (decimal)Math.Pow(1 + (double)tasa, cuotas)) /
                       ((decimal)Math.Pow(1 + (double)tasa, cuotas) - 1);

        for (int i = 1; i <= cuotas; i++)
        {
            decimal interes = saldo * tasa;
            decimal capital = pago - interes;
            saldo -= capital;

            if (saldo < 0) saldo = 0;

            tabla.Add((i, pago, interes, capital, saldo));
        }

        return tabla;
    }

    static void MostrarTabla(List<(int cuota, decimal pago, decimal interes, decimal capital, decimal saldo)> tabla)
    {
        var table = new Table();
        table.Border(TableBorder.Rounded);
        table.Title("[yellow]Tabla de Amortización[/]");

        table.AddColumn("Cuota");
        table.AddColumn("Pago");
        table.AddColumn("Interés");
        table.AddColumn("Capital");
        table.AddColumn("Saldo");

        foreach (var fila in tabla)
        {
            table.AddRow(
                fila.cuota.ToString(),
                fila.pago.ToString("C"),
                fila.interes.ToString("C"),
                fila.capital.ToString("C"),
                fila.saldo.ToString("C")
            );
        }

        AnsiConsole.Write(table);
    }
}