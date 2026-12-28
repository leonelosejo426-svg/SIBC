using SIBC.Conexion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SIBC.SubFormularios
{
    public partial class SubImprimir_Colillas : Form
    {
        private DataTable dtEtiquetas = new DataTable();
        private int filaActualImpresion = 0;

    

        public SubImprimir_Colillas()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SubImprimir_Colillas_Load(object sender, EventArgs e)
        {
            rbSobrante.Checked = false; // Equivale a Me.Verificación4 = False
        }

        private void btnTikes_Click(object sender, EventArgs e)
        {
            string lotesTexto = txtLotes.Text.Trim();

            if (string.IsNullOrWhiteSpace(lotesTexto))
            {
                MessageBox.Show("Por favor, ingrese al menos un número de Lote Pergamino Mojado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLotes.Focus();
                return;
            }

            // Validar que los lotes ingresados sean números separados por coma (ej: 1, 2, 3, 23)
            string[] partes = lotesTexto.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            List<string> lotesValidos = new List<string>();

            foreach (string p in partes)
            {
                if (int.TryParse(p.Trim(), out int numeroLote))
                {
                    lotesValidos.Add(numeroLote.ToString());
                }
                else
                {
                    MessageBox.Show($"El valor '{p.Trim()}' no es un número de lote válido.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLotes.Focus();
                    return;
                }
            }

            if (lotesValidos.Count == 0) return;

            SqlConnection con = null;
            try
            {
                con = ConexionBD.ObtenerConexion();

                string listaIn = string.Join(",", lotesValidos);
                bool esSobrante = rbSobrante.Checked;

                string colSacos = esSobrante ? "ISNULL(d.[Sacos s], 0)" : "ISNULL(d.Sacos, 0)";
                string colPesoNeto = esSobrante ? "(ISNULL(d.[Bruto], 0) - ISNULL(d.[Tara], 0))" : "(ISNULL(d.Bruto, 0) - ISNULL(d.Tara, 0))";
                string filtroSobrante = esSobrante ? "AND ISNULL(d.[Sacos s], 0) > 0" : "";

                string query = $@"
SELECT 
    d.[Lote Pergamino Mojado] AS Lote,
    c.[No Recibo] AS NoRecibo,
    c.[Fecha Recepción] AS Fecha,
    ISNULL(c.Referencia, '') AS Referencia,
    ISNULL(d.Ubic, '') AS Ubicacion,
    
    -- Orden exacto de Access: Finca / Apellidos Nombres / Exportadora
    LTRIM(RTRIM(
        CASE WHEN ISNULL(f.Finca, '') <> '' THEN f.Finca + '/' ELSE '' END +
        ISNULL(ct.Apellidos, '') + ' ' + ISNULL(ct.Nombres, '') +
        CASE WHEN ISNULL(e.DESEXP, '') <> '' THEN '/' + e.DESEXP ELSE '' END
    )) AS ClienteTexto,
    
    CASE WHEN ISNULL(f.IdCertificacion, 0) > 0 THEN 1 ELSE 0 END AS Certificado,
    
    ISNULL(t.Tipo, '') AS TipoTexto,
    ISNULL(cp.[Clase Pergamino], '') AS Clase,
    ISNULL(cp.CR, 1) AS FactorCR,
    
    -- Orden exacto: Variedad / Clase Pergamino / Estado Físico / Humedad%
    ISNULL(v.[Variedad Café], '') + ' / ' + 
    ISNULL(cp.[Clase Pergamino], '') + ' / ' + 
    ISNULL(ef.[Estado físico], '') + ' / ' + 
    CAST(ISNULL(d.[Humedad código], 0) AS VARCHAR(10)) + '%' AS DetalleCafe,
    
    {colSacos} AS Sacos,
    ISNULL(d.[Sacos Pendientes], {colSacos}) AS Sacos2,
    {colPesoNeto} AS PesoNeto,
    ISNULL(d.Peso_Ref, 0) AS PesoRem,
    
    -- Formato exacto: Patio / 28
    ISNULL(ps.Punto, '') + ' / ' + CAST(ISNULL(d.NoPtoSecado, '') AS VARCHAR(10)) AS Pila,
    
    ISNULL(r.Receptor, '') AS Receptor,
    ISNULL(d.NoTelones, '') AS NoTelones,
    ISNULL(p.Autorizador, '') AS Puntero,
    ISNULL(d.Puntero, 0) AS CodPuntero,
    ISNULL(d.[Humedad código], 0) AS HumedadVal,
    ISNULL(d.Imperf, 0) AS Imperf

FROM dbo.[Lotes Pergamino Mojado Detalle] d
INNER JOIN dbo.[Lotes Pergamino Mojado Cabecera] c 
    ON d.[No Recibo] = c.[No Recibo] 
    AND d.CDPERIODO = c.CDPERIODO
LEFT JOIN dbo.Contactos ct ON c.Cliente = ct.Tercero
LEFT JOIN dbo.Fincas f ON c.Procedencia = f.[Finca código]
LEFT JOIN dbo.Exportadoras e ON c.Cod_Exp = e.Cod_Exp
LEFT JOIN dbo.[Clase Pergamino] cp ON d.[Clase Pergamino código] = cp.[Clase Pergamino código]
LEFT JOIN dbo.[Variedades de Café] v ON d.Variedad = v.[Variedad Café código]
LEFT JOIN dbo.[Estado Físico] ef ON d.[Estado Físico código] = ef.[Estado Físico código]
LEFT JOIN dbo.[Puntos de Secado] ps ON d.PtoSecado = ps.[Punto código]
LEFT JOIN dbo.Receptores r ON c.Receptor = r.[Receptor código]
LEFT JOIN dbo.Punteros p ON d.Puntero = p.[Autorizador código]
LEFT JOIN dbo.Tipificacion t ON d.Tipo = t.[Tipo código]
WHERE d.[Lote Pergamino Mojado] IN ({listaIn}) 
  AND d.CDPERIODO = @Periodo {filtroSobrante}
ORDER BY d.[Lote Pergamino Mojado], d.Línea";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Periodo", Sesion.PeriodoActual);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    dtEtiquetas.Clear();
                    da.Fill(dtEtiquetas);
                }

                if (dtEtiquetas.Rows.Count == 0)
                {
                    MessageBox.Show($"No se encontraron registros para los lotes indicados en la cosecha actual.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 1. Preparar documento en HORIZONTAL (Landscape = true)
                filaActualImpresion = 0;
                PrintDocument pd = new PrintDocument();
                pd.DocumentName = "Etiquetad";
                pd.DefaultPageSettings.PaperSize = new PaperSize("Letter", 850, 1100);
                pd.DefaultPageSettings.Landscape = true;
                pd.DefaultPageSettings.Margins = new Margins(25, 25, 25, 25);
                pd.PrintPage += Pd_PrintPage_PrintPage;

                // Reiniciar el contador cada vez que se vuelva a dibujar (al cambiar de página o mandar a imprimir)
                pd.BeginPrint += (s, args) => { filaActualImpresion = 0; };

                // 2. Abrir directamente la Vista Previa en Horizontal
                PrintPreviewDialog vistaPrevia = new PrintPreviewDialog();
                vistaPrevia.Document = pd;
                vistaPrevia.WindowState = FormWindowState.Maximized;

                // Reemplazar el comportamiento del botón Imprimir de la barra superior para que deje elegir/agregar impresora
                ToolStrip barra = vistaPrevia.Controls.OfType<ToolStrip>().FirstOrDefault();
                if (barra != null && barra.Items.Count > 0)
                {
                    ToolStripButton btnImprimirOriginal = barra.Items[0] as ToolStripButton;
                    if (btnImprimirOriginal != null)
                    {
                        btnImprimirOriginal.Visible = false; // Ocultamos el botón que imprime directo sin preguntar
                    }

                    // Agregamos nuestro botón que abre el selector de impresoras
                    ToolStripButton btnElegirImpresora = new ToolStripButton("Elegir Impresora / Imprimir");
                    btnElegirImpresora.Image = btnImprimirOriginal?.Image;
                    btnElegirImpresora.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
                    btnElegirImpresora.Click += (s, args) =>
                    {
                        using (PrintDialog dialogoImpresora = new PrintDialog())
                        {
                            dialogoImpresora.Document = pd;
                            dialogoImpresora.UseEXDialog = true; // Incluye la opción nativa de "Agregar impresora"

                            if (dialogoImpresora.ShowDialog() == DialogResult.OK)
                            {
                                pd.DefaultPageSettings.Landscape = true; // Garantiza que salga horizontal
                                pd.Print();
                            }
                        }
                    };

                    barra.Items.Insert(0, btnElegirImpresora);
                }

                vistaPrevia.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar las colillas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionBD.CerrarConexion(con);
            }
        }

        private void Pd_PrintPage_PrintPage(object sender, PrintPageEventArgs e)
        {

            int anchoTicket = 505;
            int altoTicket = 280;
            int margenIzq = 30;
            int margenSup = 25;
            int espacioX = 25;
            int espacioY = 18;

            Font fEmpresa = new Font("Times New Roman", 11.5f, FontStyle.Bold | FontStyle.Italic);
            Font fSubtitulo = new Font("Times New Roman", 7f, FontStyle.Italic);
            Font fCosecha = new Font("Times New Roman", 9f, FontStyle.Bold);
            Font fLabel = new Font("Times New Roman", 8.5f, FontStyle.Bold);
            Font fDato = new Font("Times New Roman", 8.5f, FontStyle.Regular);
            Font fDatoPeq = new Font("Times New Roman", 8f, FontStyle.Regular);
            Font fCertIzq = new Font("Times New Roman", 6.5f, FontStyle.Bold);
            Font fCertDer = new Font("Times New Roman", 10f, FontStyle.Bold);
            Font fSobrante = new Font("Times New Roman  ", 16f, FontStyle.Bold);

            StringFormat formatoCentro = new StringFormat { Alignment = StringAlignment.Center };
            // Evita que un nombre muy largo invada la columna vecina
            StringFormat formatoRecorte = new StringFormat { Trimming = StringTrimming.Character, FormatFlags = StringFormatFlags.NoWrap };

            int ticketsEnEstaPagina = 0;

            while (filaActualImpresion < dtEtiquetas.Rows.Count && ticketsEnEstaPagina < 4)
            {
                DataRow row = dtEtiquetas.Rows[filaActualImpresion];

                int col = ticketsEnEstaPagina % 2;
                int fila = ticketsEnEstaPagina / 2;
                int x = margenIzq + col * (anchoTicket + espacioX);
                int y = margenSup + fila * (altoTicket + espacioY);

                // 1. Marco exterior
                e.Graphics.DrawRectangle(Pens.Gray, x, y, anchoTicket, altoTicket);

                // 2. Sellos laterales
                bool esCertificado = row["Certificado"] != DBNull.Value && Convert.ToBoolean(row["Certificado"]);
                if (esCertificado)
                {
                    e.Graphics.DrawString("Producto Certificado\nRainforest Alliance\nBENCAFE, S.A.", fCertIzq, Brushes.Black, x + 4, y + 8);
                    e.Graphics.DrawString("C.A.F.É\nPractices", fCertDer, Brushes.Black, x + anchoTicket - 72, y + 10);
                }

                // 3. Encabezado central
                float centroX = x + (anchoTicket / 2f);
                e.Graphics.DrawString("Beneficiadora Norteña de Café S.A", fEmpresa, Brushes.DarkBlue, centroX, y + 6, formatoCentro);
                e.Graphics.DrawString("Telf. 2775.4881/81/4963/leonel.flores@bencafe.com", fSubtitulo, Brushes.DarkBlue, centroX, y + 24, formatoCentro);
                e.Graphics.DrawString("Sistema de Informacion para Beneficios de Café", fEmpresa, Brushes.DarkBlue, centroX, y + 36, formatoCentro);
                e.Graphics.DrawString(Sesion.NombreCosechaActual.ToUpper(), fCosecha, Brushes.Black, centroX, y + 54, formatoCentro);

                // 4. Líneas divisorias horizontales
                int yF1 = y + 72;  // Fecha | Recibo | Lote | Rem + Ubicación
                int yF2 = y + 114; // Cliente + Imperf%
                int yF3 = y + 150; // Clase de Pergamino + Tipo + DetalleCafe
                int yF4 = y + 184; // Sacos | Kg Neto | Kg Rem | Patio
                int yF5 = y + 216; // Recibido por | Kg Seco (x2) | NoTel
                int yF6 = y + 248; // Puntero | Correlativo | Impreso

                e.Graphics.DrawLine(Pens.Gray, x, yF1, x + anchoTicket, yF1);
                e.Graphics.DrawLine(Pens.Gray, x, yF2, x + anchoTicket, yF2);
                e.Graphics.DrawLine(Pens.Gray, x, yF3, x + anchoTicket, yF3);
                e.Graphics.DrawLine(Pens.Gray, x, yF4, x + anchoTicket, yF4);
                e.Graphics.DrawLine(Pens.Gray, x, yF5, x + anchoTicket, yF5);
                e.Graphics.DrawLine(Pens.Gray, x, yF6, x + anchoTicket, yF6);

                // 5. Fila 1: Fecha | Recibo | Lote (óvalo) | Rem + Ubicación
                string fecha = row["Fecha"] != DBNull.Value ? Convert.ToDateTime(row["Fecha"]).ToString("dd-MMM-yy") : "";
                string lote = row["Lote"].ToString();
                e.Graphics.DrawString($"Fecha de Recepción   {fecha}", fLabel, Brushes.Black, x + 6, yF1 + 5);
                e.Graphics.DrawLine(Pens.Gray, x + 208, yF1, x + 208, yF1 + 24); // Separador vertical
                e.Graphics.DrawString($"Recibo:  {row["NoRecibo"]}", fLabel, Brushes.Black, x + 213, yF1 + 5);
                e.Graphics.DrawString($"Lote:   {lote}", fLabel, Brushes.Black, x + 305, yF1 + 5);
                e.Graphics.DrawEllipse(Pens.Black, x + 297, yF1 + 1, 88, 23);
                e.Graphics.DrawString($"Rem:   {row["Referencia"]}", fLabel, Brushes.Black, x + 392, yF1 + 5);
                e.Graphics.DrawString($"{row["Ubicacion"]}", fDatoPeq, Brushes.Black, x + 12, yF1 + 24);

                // 6. Fila 2: Cliente (con área limitada para no pisar el %) + Imperf%
                string clienteCompleto = row["ClienteTexto"].ToString().Trim();
                string imperf = row["Imperf"] != DBNull.Value ? $"{Convert.ToDecimal(row["Imperf"]):0.00}%" : "0.00%";
                e.Graphics.DrawString("Cliente", fLabel, Brushes.Black, x + 6, yF2 + 10);
                e.Graphics.DrawString(clienteCompleto, fDato, Brushes.Black, new RectangleF(x + 52, yF2 + 10, 395, 20), formatoRecorte);
                e.Graphics.DrawString(imperf, fDatoPeq, Brushes.Black, x + anchoTicket - 48, yF2 + 12);

                // 7. Fila 3: Clase de Pergamino + Tipo + Variedad/Clase/Estado/Humedad
                e.Graphics.DrawString("Clase de Pergamino:", fLabel, Brushes.Black, x + 6, yF3 + 12);
                e.Graphics.DrawString(row["TipoTexto"].ToString(), fDato, Brushes.Black, x + 132, yF3 + 4);
                e.Graphics.DrawString(row["DetalleCafe"].ToString(), fDato, Brushes.Black, x + 245, yF3 + 12);

                // 8. Fila 4: Sacos (2 columnas) | Kg Neto | Kg Rem | Patio (con separadores verticales)
                decimal pesoNeto = Convert.ToDecimal(row["PesoNeto"]);
                decimal pesoRem = Convert.ToDecimal(row["PesoRem"]);
                e.Graphics.DrawString($"Sacos:    {row["Sacos"]}       {row["Sacos2"]}", fLabel, Brushes.Black, x + 14, yF4 + 9);
                e.Graphics.DrawLine(Pens.Gray, x + 158, yF4, x + 158, yF5); // Separador vertical
                e.Graphics.DrawString($"Kg Neto     {pesoNeto:N2}", fLabel, Brushes.Black, x + 163, yF4 + 9);
                e.Graphics.DrawLine(Pens.Gray, x + 292, yF4, x + 292, yF5); // Separador vertical
                e.Graphics.DrawString($"Kg Rem     {pesoRem:N2}", fLabel, Brushes.Black, x + 297, yF4 + 9);
                e.Graphics.DrawString($"{row["Pila"]}", fDato, Brushes.Black, x + 426, yF4 + 9);

                // 9. Fila 5: Recibido por (recortado antes de la línea) | Kg Seco (Neto y Rem) | NoTel
                decimal humedad = Convert.ToDecimal(row["HumedadVal"]);
                decimal factorCR = Convert.ToDecimal(row["FactorCR"]);
                decimal kgSecoNeto = CalcularKgSeco(pesoNeto, humedad, factorCR);
                decimal kgSecoRem = CalcularKgSeco(pesoRem, humedad, factorCR);
                string noTel = row["NoTelones"].ToString().Trim();

                e.Graphics.DrawString($"Recibido por: {row["Receptor"]}", fDato, Brushes.Black, new RectangleF(x + 6, yF5 + 9, 192, 20), formatoRecorte);
                e.Graphics.DrawLine(Pens.Gray, x + 200, yF5, x + 200, yF6); // Separador vertical
                e.Graphics.DrawString($"Kg Seco  {kgSecoNeto:N2}", fDato, Brushes.Black, x + 204, yF5 + 9);
                e.Graphics.DrawString($"{kgSecoRem:N2}", fDato, Brushes.Black, x + 345, yF5 + 9);
                if (!string.IsNullOrEmpty(noTel))
                {
                    e.Graphics.DrawString($"NoTel: {noTel}", fDato, Brushes.Black, x + 412, yF5 + 9);
                }

                // 10. Fila 6: Puntero + Código | Correlativo (óvalo) | Impreso
                int numeroCorrelativo = filaActualImpresion + 1;
                string codPuntero = row["CodPuntero"].ToString() != "0" ? row["CodPuntero"].ToString() : "";
                e.Graphics.DrawString($"Puntero:  {row["Puntero"]}   {codPuntero}", fLabel, Brushes.Black, x + 6, yF6 + 9);
                e.Graphics.DrawString($"{numeroCorrelativo}", fDato, Brushes.Black, x + 205, yF6 + 9);
                e.Graphics.DrawEllipse(Pens.Black, x + 195, yF6 + 4, 32, 22);
                e.Graphics.DrawString($"Impreso:  {DateTime.Now:dd/MM/yyyy hh:mm:ss tt}", fLabel, Brushes.Black, x + 245, yF6 + 9);

                // 11. Marca de agua diagonal "SOBRANTE"
                if (rbSobrante.Checked)
                {
                    var estadoGrafico = e.Graphics.Save();
                    e.Graphics.TranslateTransform(x + 85, yF2 + 25);
                    e.Graphics.RotateTransform(-18);
                    e.Graphics.DrawString("SOBRANTE", fSobrante, Brushes.Black, 0, 0);
                    e.Graphics.Restore(estadoGrafico);
                }

                filaActualImpresion++;
                ticketsEnEstaPagina++;
            }

            e.HasMorePages = (filaActualImpresion < dtEtiquetas.Rows.Count);
        }

        private decimal CalcularKgSeco(decimal pesoNeto, decimal humedad, decimal factorCR)
        {
            if (pesoNeto <= 0) return 0;
            if (humedad > 12)
            {
                return pesoNeto * ((100m - humedad) / 88m);
            }
            return factorCR > 0 ? pesoNeto / factorCR : pesoNeto;
        }
    }

    }

