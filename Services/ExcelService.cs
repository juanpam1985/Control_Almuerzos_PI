using ClosedXML.Excel;
using Control_Almuerzos.ViewModels;

namespace Control_Almuerzos.Services
{
    public class ExcelService : IExcelService
    {
        public byte[] GenerarReporteMatriz(ReporteViewModel reporte)
        {
            using var workbook = new XLWorkbook();

            CrearHojaResumenMensual(workbook, reporte);
            CrearHojaResumenPorEmpleado(workbook, reporte);
            CrearHojaDetalleDiario(workbook, reporte);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private static void CrearHojaResumenMensual(XLWorkbook workbook, ReporteViewModel reporte)
        {
            var ws = workbook.Worksheets.Add("Resumen mensual");
            const int totalColumnas = 13;

            Titulo(ws, "RESUMEN MENSUAL DE ALMUERZOS", totalColumnas);
            DatosFiltro(ws, reporte);

            ws.Cell(4, 1).Value = "MES";
            ws.Range(4, 1, 5, 1).Merge();
            CrearGrupo(ws, 4, 2, "DÍAS NORMALES");
            CrearGrupo(ws, 4, 5, "FINES DE SEMANA");
            CrearGrupo(ws, 4, 8, "FERIADOS");
            CrearGrupo(ws, 4, 11, "TOTAL DEL MES");

            for (var c = 2; c <= 11; c += 3)
            {
                ws.Cell(5, c).Value = "Total agregado";
                ws.Cell(5, c + 1).Value = "Completo";
                ws.Cell(5, c + 2).Value = "Segundo";
            }
            FormatearEncabezadoDoble(ws, totalColumnas);

            var fila = 6;
            foreach (var mes in reporte.ResumenMensual)
            {
                ws.Cell(fila, 1).Value = mes.MesTexto;
                PonerGrupo(ws, fila, 2, mes.NormalTotal, mes.NormalCompleto, mes.NormalSoloSegundo);
                PonerGrupo(ws, fila, 5, mes.FinSemanaTotal, mes.FinSemanaCompleto, mes.FinSemanaSoloSegundo);
                PonerGrupo(ws, fila, 8, mes.FeriadoTotal, mes.FeriadoCompleto, mes.FeriadoSoloSegundo);
                PonerGrupo(ws, fila, 11, mes.TotalGeneral, mes.TotalCompleto, mes.TotalSoloSegundo);
                fila++;
            }

            if (fila > 6)
            {
                FormatearDatosAgrupados(ws, 6, fila - 1, totalColumnas);
            }

            ws.SheetView.FreezeRows(5);
            ws.Columns().AdjustToContents();
            ws.Column(1).Width = 22;
        }

        private static void CrearHojaResumenPorEmpleado(XLWorkbook workbook, ReporteViewModel reporte)
        {
            var ws = workbook.Worksheets.Add("Resumen por empleado");
            const int totalColumnas = 15;

            Titulo(ws, "RESUMEN DE ALMUERZOS POR EMPLEADO", totalColumnas);
            DatosFiltro(ws, reporte);

            ws.Cell(4, 1).Value = "CÉDULA";
            ws.Range(4, 1, 5, 1).Merge();
            ws.Cell(4, 2).Value = "APELLIDOS";
            ws.Range(4, 2, 5, 2).Merge();
            ws.Cell(4, 3).Value = "NOMBRES";
            ws.Range(4, 3, 5, 3).Merge();

            CrearGrupo(ws, 4, 4, "DÍAS NORMALES");
            CrearGrupo(ws, 4, 7, "FINES DE SEMANA");
            CrearGrupo(ws, 4, 10, "FERIADOS");
            CrearGrupo(ws, 4, 13, "TOTAL GENERAL");

            for (var c = 4; c <= 13; c += 3)
            {
                ws.Cell(5, c).Value = "Total agregado";
                ws.Cell(5, c + 1).Value = "Completo";
                ws.Cell(5, c + 2).Value = "Segundo";
            }
            FormatearEncabezadoDoble(ws, totalColumnas);

            var fila = 6;
            foreach (var item in reporte.Filas)
            {
                ws.Cell(fila, 1).Value = item.Cedula;
                ws.Cell(fila, 2).Value = item.Apellidos;
                ws.Cell(fila, 3).Value = item.Nombres;
                PonerGrupo(ws, fila, 4, item.NormalTotal, item.NormalCompleto, item.NormalSoloSegundo);
                PonerGrupo(ws, fila, 7, item.FinSemanaTotal, item.FinSemanaCompleto, item.FinSemanaSoloSegundo);
                PonerGrupo(ws, fila, 10, item.FeriadoTotal, item.FeriadoCompleto, item.FeriadoSoloSegundo);
                PonerGrupo(ws, fila, 13, item.TotalGeneral, item.TotalCompleto, item.TotalSoloSegundo);
                fila++;
            }

            var totalNormal = reporte.Filas.Sum(x => x.NormalTotal);
            var totalNormalCompleto = reporte.Filas.Sum(x => x.NormalCompleto);
            var totalNormalSegundo = reporte.Filas.Sum(x => x.NormalSoloSegundo);
            var totalFin = reporte.Filas.Sum(x => x.FinSemanaTotal);
            var totalFinCompleto = reporte.Filas.Sum(x => x.FinSemanaCompleto);
            var totalFinSegundo = reporte.Filas.Sum(x => x.FinSemanaSoloSegundo);
            var totalFeriado = reporte.Filas.Sum(x => x.FeriadoTotal);
            var totalFeriadoCompleto = reporte.Filas.Sum(x => x.FeriadoCompleto);
            var totalFeriadoSegundo = reporte.Filas.Sum(x => x.FeriadoSoloSegundo);

            ws.Cell(fila, 1).Value = "TOTAL GENERAL";
            ws.Range(fila, 1, fila, 3).Merge();
            ws.Cell(fila, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            PonerGrupo(ws, fila, 4, totalNormal, totalNormalCompleto, totalNormalSegundo);
            PonerGrupo(ws, fila, 7, totalFin, totalFinCompleto, totalFinSegundo);
            PonerGrupo(ws, fila, 10, totalFeriado, totalFeriadoCompleto, totalFeriadoSegundo);
            PonerGrupo(ws, fila, 13, reporte.TotalGeneral, reporte.TotalCompleto, reporte.TotalSoloSegundo);

            if (fila > 6)
            {
                FormatearDatosAgrupados(ws, 6, fila - 1, totalColumnas);
            }
            var totals = ws.Range(fila, 1, fila, totalColumnas);
            totals.Style.Font.Bold = true;
            totals.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            totals.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            totals.Style.Border.TopBorder = XLBorderStyleValues.Medium;
            ws.Row(fila).Height = 24;

            // Totales finales por grupo, conservando la separación visual del reporte.
            var totalLabel = ws.Range(fila, 1, fila, 3);
            totalLabel.Style.Fill.BackgroundColor = XLColor.FromHtml("#111827");
            totalLabel.Style.Font.FontColor = XLColor.White;

            var totalNormalRango = ws.Range(fila, 4, fila, 6);
            totalNormalRango.Style.Fill.BackgroundColor = XLColor.FromHtml("#DBEAFE");
            totalNormalRango.Style.Font.FontColor = XLColor.FromHtml("#1E3A8A");

            var totalFinRango = ws.Range(fila, 7, fila, 9);
            totalFinRango.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFEDD5");
            totalFinRango.Style.Font.FontColor = XLColor.FromHtml("#9A3412");

            var totalFeriadoRango = ws.Range(fila, 10, fila, 12);
            totalFeriadoRango.Style.Fill.BackgroundColor = XLColor.FromHtml("#FEE2E2");
            totalFeriadoRango.Style.Font.FontColor = XLColor.FromHtml("#991B1B");

            var totalGeneralRango = ws.Range(fila, 13, fila, 15);
            totalGeneralRango.Style.Fill.BackgroundColor = XLColor.FromHtml("#F4B400");
            totalGeneralRango.Style.Font.FontColor = XLColor.FromHtml("#111827");

            ws.SheetView.FreezeRows(5);
            ws.SheetView.FreezeColumns(3);
            ws.Columns().AdjustToContents();
            ws.Column(1).Width = 16;
            ws.Column(2).Width = 26;
            ws.Column(3).Width = 26;
        }

        private static void CrearHojaDetalleDiario(XLWorkbook workbook, ReporteViewModel reporte)
        {
            var ws = workbook.Worksheets.Add("Detalle diario");

            // 3 columnas de identificación + una por cada día + 3 columnas de totales.
            // Los totales quedan al final de cada empleado, tal como se maneja en el reporte operativo.
            var columnaTotalCompleto = 4 + reporte.DiasReporte.Count;
            var columnaTotalSegundo = columnaTotalCompleto + 1;
            var columnaTotalGeneral = columnaTotalCompleto + 2;
            var totalColumnas = columnaTotalGeneral;

            Titulo(ws, "DETALLE DIARIO DE ALMUERZOS", totalColumnas);
            DatosFiltro(ws, reporte);

            var filaEncabezado = 4;
            var columna = 1;
            ws.Cell(filaEncabezado, columna++).Value = "CÉDULA";
            ws.Cell(filaEncabezado, columna++).Value = "APELLIDOS";
            ws.Cell(filaEncabezado, columna++).Value = "NOMBRES";

            // Fechas del período.
            for (var i = 0; i < reporte.DiasReporte.Count; i++)
            {
                var dia = reporte.DiasReporte[i];
                var celdaFecha = ws.Cell(filaEncabezado, columna++);
                celdaFecha.Value = dia.ToString("dd/MM/yyyy");

                // Conservamos la lectura de días normales, fines de semana y feriados
                // mediante el color del encabezado de cada fecha.
                var clasificacion = reporte.Filas
                    .SelectMany(f => f.Dias)
                    .FirstOrDefault(d => d.Fecha.Date == dia.Date)?.ClasificacionDia;

                if (clasificacion == "Feriado")
                {
                    celdaFecha.Style.Fill.BackgroundColor = XLColor.FromHtml("#F4CCCC");
                    celdaFecha.Style.Font.FontColor = XLColor.FromHtml("#991B1B");
                }
                else if (clasificacion == "Sábado/Domingo" || dia.DayOfWeek == DayOfWeek.Saturday || dia.DayOfWeek == DayOfWeek.Sunday)
                {
                    celdaFecha.Style.Fill.BackgroundColor = XLColor.FromHtml("#FCE4D6");
                    celdaFecha.Style.Font.FontColor = XLColor.FromHtml("#9A3412");
                }
                else
                {
                    celdaFecha.Style.Fill.BackgroundColor = XLColor.FromHtml("#D9EAF7");
                    celdaFecha.Style.Font.FontColor = XLColor.FromHtml("#1E3A8A");
                }
            }

            // Totales al final de la fila de cada empleado.
            ws.Cell(filaEncabezado, columnaTotalCompleto).Value = "TOTAL COMPLETO";
            ws.Cell(filaEncabezado, columnaTotalSegundo).Value = "TOTAL SEGUNDO";
            ws.Cell(filaEncabezado, columnaTotalGeneral).Value = "TOTAL";

            var encabezadoIdentidad = ws.Range(filaEncabezado, 1, filaEncabezado, 3);
            encabezadoIdentidad.Style.Fill.BackgroundColor = XLColor.FromHtml("#F4B400");
            encabezadoIdentidad.Style.Font.FontColor = XLColor.FromHtml("#111827");

            var encabezadoTotales = ws.Range(filaEncabezado, columnaTotalCompleto, filaEncabezado, columnaTotalGeneral);
            encabezadoTotales.Style.Fill.BackgroundColor = XLColor.FromHtml("#F4B400");
            encabezadoTotales.Style.Font.FontColor = XLColor.FromHtml("#111827");

            var encabezado = ws.Range(filaEncabezado, 1, filaEncabezado, totalColumnas);
            encabezado.Style.Font.Bold = true;
            encabezado.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            encabezado.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            encabezado.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            encabezado.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            ws.Row(filaEncabezado).Height = 24;

            var fila = 5;
            foreach (var item in reporte.Filas)
            {
                columna = 1;
                ws.Cell(fila, columna++).Value = item.Cedula;
                ws.Cell(fila, columna++).Value = item.Apellidos;
                ws.Cell(fila, columna++).Value = item.Nombres;

                foreach (var dia in item.Dias)
                {
                    var celda = ws.Cell(fila, columna++);
                    celda.Value = string.IsNullOrWhiteSpace(dia.Texto) ? "-" : dia.Texto;
                    celda.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    celda.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    // Color por tipo de almuerzo, siguiendo el formato del reporte de referencia.
                    if (dia.Completo > 0 && dia.SoloSegundo == 0)
                    {
                        celda.Style.Fill.BackgroundColor = XLColor.FromHtml("#E2F0D9");
                        celda.Style.Font.FontColor = XLColor.FromHtml("#006100");
                    }
                    else if (dia.SoloSegundo > 0 && dia.Completo == 0)
                    {
                        celda.Style.Fill.BackgroundColor = XLColor.FromHtml("#FCE4D6");
                        celda.Style.Font.FontColor = XLColor.FromHtml("#C65911");
                    }
                    else if (dia.Completo > 0 && dia.SoloSegundo > 0)
                    {
                        // Caso excepcional: más de un registro de distinto tipo el mismo día.
                        celda.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF2CC");
                        celda.Style.Font.FontColor = XLColor.FromHtml("#7F6000");
                    }
                    else
                    {
                        celda.Style.Fill.BackgroundColor = XLColor.FromHtml("#F3F4F6");
                        celda.Style.Font.FontColor = XLColor.FromHtml("#6B7280");
                    }
                }

                ws.Cell(fila, columnaTotalCompleto).Value = item.TotalCompleto;
                ws.Cell(fila, columnaTotalSegundo).Value = item.TotalSoloSegundo;
                ws.Cell(fila, columnaTotalGeneral).Value = item.TotalGeneral;

                var totalCompleto = ws.Cell(fila, columnaTotalCompleto);
                totalCompleto.Style.Fill.BackgroundColor = XLColor.FromHtml("#E2F0D9");
                totalCompleto.Style.Font.FontColor = XLColor.FromHtml("#006100");
                totalCompleto.Style.Font.Bold = true;
                totalCompleto.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                var totalSegundo = ws.Cell(fila, columnaTotalSegundo);
                totalSegundo.Style.Fill.BackgroundColor = XLColor.FromHtml("#FCE4D6");
                totalSegundo.Style.Font.FontColor = XLColor.FromHtml("#C65911");
                totalSegundo.Style.Font.Bold = true;
                totalSegundo.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                var totalGeneral = ws.Cell(fila, columnaTotalGeneral);
                totalGeneral.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF2CC");
                totalGeneral.Style.Font.FontColor = XLColor.FromHtml("#111827");
                totalGeneral.Style.Font.Bold = true;
                totalGeneral.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                fila++;
            }

            if (fila > 5)
            {
                var datos = ws.Range(5, 1, fila - 1, totalColumnas);
                datos.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                datos.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                datos.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }

            // Fila final de control para que el total del detalle diario pueda validarse rápidamente.
            ws.Cell(fila, 1).Value = "TOTALES";
            ws.Range(fila, 1, fila, 3).Merge();
            ws.Cell(fila, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            ws.Cell(fila, 1).Style.Font.Bold = true;
            ws.Cell(fila, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#111827");
            ws.Cell(fila, 1).Style.Font.FontColor = XLColor.White;

            // Total de registros por fecha.
            for (var i = 0; i < reporte.DiasReporte.Count; i++)
            {
                var totalDia = reporte.Filas.Sum(f =>
                {
                    var detalle = f.Dias.ElementAtOrDefault(i);
                    return detalle == null ? 0 : detalle.Completo + detalle.SoloSegundo;
                });

                var celdaTotalDia = ws.Cell(fila, 4 + i);
                celdaTotalDia.Value = totalDia;
                celdaTotalDia.Style.Font.Bold = true;
                celdaTotalDia.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                celdaTotalDia.Style.Fill.BackgroundColor = XLColor.FromHtml("#E5E7EB");
            }

            ws.Cell(fila, columnaTotalCompleto).Value = reporte.TotalCompleto;
            ws.Cell(fila, columnaTotalSegundo).Value = reporte.TotalSoloSegundo;
            ws.Cell(fila, columnaTotalGeneral).Value = reporte.TotalGeneral;

            ws.Cell(fila, columnaTotalCompleto).Style.Fill.BackgroundColor = XLColor.FromHtml("#C6E0B4");
            ws.Cell(fila, columnaTotalCompleto).Style.Font.FontColor = XLColor.FromHtml("#006100");
            ws.Cell(fila, columnaTotalSegundo).Style.Fill.BackgroundColor = XLColor.FromHtml("#F8CBAD");
            ws.Cell(fila, columnaTotalSegundo).Style.Font.FontColor = XLColor.FromHtml("#C65911");
            ws.Cell(fila, columnaTotalGeneral).Style.Fill.BackgroundColor = XLColor.FromHtml("#F4B400");
            ws.Cell(fila, columnaTotalGeneral).Style.Font.FontColor = XLColor.FromHtml("#111827");

            var filaTotales = ws.Range(fila, 1, fila, totalColumnas);
            filaTotales.Style.Font.Bold = true;
            filaTotales.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            filaTotales.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            filaTotales.Style.Border.TopBorder = XLBorderStyleValues.Medium;
            ws.Row(fila).Height = 24;

            ws.SheetView.FreezeRows(4);
            ws.SheetView.FreezeColumns(3);
            ws.Columns().AdjustToContents();
            ws.Column(1).Width = 16;
            ws.Column(2).Width = 26;
            ws.Column(3).Width = 26;

            // Evita que las columnas de fechas y totales queden demasiado estrechas.
            for (var c = 4; c <= totalColumnas; c++)
            {
                if (ws.Column(c).Width < 13)
                {
                    ws.Column(c).Width = 13;
                }
            }
        }

        private static void Titulo(IXLWorksheet ws, string texto, int totalColumnas)
        {
            ws.Cell(1, 1).Value = texto;
            ws.Range(1, 1, 1, totalColumnas).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 16;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#111827");
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;
        }

        private static void DatosFiltro(IXLWorksheet ws, ReporteViewModel reporte)
        {
            ws.Cell(2, 1).Value = "Desde";
            ws.Cell(2, 2).Value = reporte.FechaDesde?.ToString("dd/MM/yyyy") ?? "";
            ws.Cell(2, 3).Value = "Hasta";
            ws.Cell(2, 4).Value = reporte.FechaHasta?.ToString("dd/MM/yyyy") ?? "";
            ws.Cell(2, 5).Value = "Total";
            ws.Cell(2, 6).Value = reporte.TotalGeneral;
            ws.Cell(2, 7).Value = "Completos";
            ws.Cell(2, 8).Value = reporte.TotalCompleto;
            ws.Cell(2, 9).Value = "Solo segundo";
            ws.Cell(2, 10).Value = reporte.TotalSoloSegundo;
        }

        private static void CrearGrupo(IXLWorksheet ws, int fila, int columnaInicio, string titulo)
        {
            ws.Cell(fila, columnaInicio).Value = titulo;
            ws.Range(fila, columnaInicio, fila, columnaInicio + 2).Merge();
        }

        private static void PonerGrupo(IXLWorksheet ws, int fila, int columnaInicio, int total, int completo, int segundo)
        {
            ws.Cell(fila, columnaInicio).Value = total;
            ws.Cell(fila, columnaInicio + 1).Value = completo;
            ws.Cell(fila, columnaInicio + 2).Value = segundo;
        }

        private static void FormatearEncabezadoDoble(IXLWorksheet ws, int totalColumnas)
        {
            var rango = ws.Range(4, 1, 5, totalColumnas);
            rango.Style.Font.Bold = true;
            rango.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            rango.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            rango.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            rango.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            ws.Range(4, 1, 4, totalColumnas).Style.Fill.BackgroundColor = XLColor.FromHtml("#111827");
            ws.Range(4, 1, 4, totalColumnas).Style.Font.FontColor = XLColor.White;
            ws.Range(5, 1, 5, totalColumnas).Style.Fill.BackgroundColor = XLColor.FromHtml("#F4B400");
        }

        private static void FormatearDatosAgrupados(IXLWorksheet ws, int filaInicio, int filaFin, int totalColumnas)
        {
            var rango = ws.Range(filaInicio, 1, filaFin, totalColumnas);
            rango.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            rango.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            rango.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            var baseCol = totalColumnas == 13 ? 2 : 4;
            ws.Range(filaInicio, baseCol, filaFin, baseCol + 2).Style.Fill.BackgroundColor = XLColor.FromHtml("#EFF6FF");
            ws.Range(filaInicio, baseCol + 3, filaFin, baseCol + 5).Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF7ED");
            ws.Range(filaInicio, baseCol + 6, filaFin, baseCol + 8).Style.Fill.BackgroundColor = XLColor.FromHtml("#FEF2F2");
            ws.Range(filaInicio, baseCol + 9, filaFin, baseCol + 11).Style.Fill.BackgroundColor = XLColor.FromHtml("#F3F4F6");

            for (var col = baseCol; col <= baseCol + 9; col += 3)
            {
                ws.Range(filaInicio, col, filaFin, col).Style.Font.Bold = true;
            }
        }
    }
}
